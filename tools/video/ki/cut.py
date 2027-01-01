# Makes the video from a recording of chat.ps1:  python cut.py <take folder> <ffmpeg> <result.mp4>
# Frame 1920x1080 in three sections: explanation on top (captions.txt), the recorded chat on the
# left, on the right the picture as it lies in the folder at that moment (<take>\pics, copied by
# 'chat.ps1 rec' at every change) or a picture the assistant showed ('chat.ps1 show').
# Kept from the recording: typing a line (a little faster), the finished answer, shown pictures and
# the scroll to the end. The wait for an answer is sped up; the file dialog and the rest are dropped.
import os
import subprocess
import sys
from PIL import Image, ImageDraw, ImageFont

WAIT = 6.0       # seconds a wait may take in the video
STILL = 11.0     # 'stable' is logged this long after the answer stopped changing
HEAD = 4.5       # how long the finished answer is shown
TYPING = 1.35    # speed of typing and attaching
FRESH = 3.0      # seconds a changed picture is marked as just saved
W, H, BAND = 1920, 1080, 214
CHAT_W, CHAT_H = 820, 866
PX, PW, PH = CHAT_W, W - CHAT_W, CHAT_H          # picture section
DARK, BLUE, LIGHT, GREEN = (32, 44, 58), (50, 146, 223), (222, 230, 238), (38, 150, 84)
LINE = (160, 172, 186)
REAL = "Der Chat ist die Bildschirmaufnahme einer echten Sitzung. Der Assistent lief im Inkognito-Modus, also ohne Vorwissen aus früheren Chats."
CREDIT = "Fotos: Knut A. Aaning / Fylkesarkivet i Sogn og Fjordane (gemeinfrei). Namen, E-Mail und Stammbaum sind erfunden."

take, ffmpeg, result = sys.argv[1:4]
here = os.path.dirname(os.path.abspath(__file__))
work = os.path.join(take, "cut")
os.makedirs(work, exist_ok=True)


def font(size, name="segoeui.ttf"):
    return ImageFont.truetype(os.path.join(os.environ["WINDIR"], "Fonts", name), size)


captions = {}
for line in open(os.path.join(here, "captions.txt"), encoding="utf-8"):
    if line.strip() and not line.startswith("#"):
        parts = [p.strip() for p in line.split("|")] + ["", ""]
        captions[parts[0]] = parts[1:4]
steps = sorted((k for k in captions if k[0] == "s" and k[1:].isdigit()), key=lambda k: int(k[1:]))

# ---------------------------------------------------------------- drawing


def wrap(draw, text, fnt, width):
    lines, line = [], ""
    for word in text.split():
        trial = (line + " " + word).strip()
        if draw.textlength(trial, font=fnt) <= width or not line:
            line = trial
        else:
            lines.append(line)
            line = word
    return lines + [line]


def frame(name):
    """Empty frame with the explanation of a step or intro card."""
    img = Image.new("RGB", (W, H), LIGHT)
    d = ImageDraw.Draw(img)
    d.line((0, BAND - 1, W, BAND - 1), fill=LINE, width=2)
    head, text, _ = captions[name]
    x = 48
    if name in steps:
        tag = f"SCHRITT {steps.index(name) + 1} VON {len(steps)}"
        d.text((x, 22), tag, font=font(22, "seguisb.ttf"), fill=BLUE)
        # progress: one bar per step
        for i in range(len(steps)):
            x0 = W - 48 - (len(steps) - i) * 46
            d.rounded_rectangle((x0, 28, x0 + 36, 38), 5, fill=BLUE if i <= steps.index(name) else (190, 200, 212))
    else:
        d.text((x, 22), "AUSGANGSLAGE", font=font(22, "seguisb.ttf"), fill=BLUE)
    d.text((x, 52), head, font=font(46, "seguisb.ttf"), fill=DARK)
    lines = wrap(d, text, font(28), W - 2 * x)
    if len(lines) > 2:
        raise SystemExit(f"caption of {name} needs more than two lines")
    for i, ln in enumerate(lines):
        d.text((x, 122 + i * 38), ln, font=font(28), fill=(60, 72, 86))
    return img, d


def fit(path, w, h):
    im = Image.open(path).convert("RGB")
    f = min(w / im.width, h / im.height)
    return im.resize((max(1, int(im.width * f)), max(1, int(im.height * f))), Image.LANCZOS)


def paste(img, d, pic, x, y, border=None):
    d.rectangle((x + 7, y + 7, x + pic.width + 7, y + pic.height + 7), fill=(178, 190, 202))
    img.paste(pic, (x, y))
    if border:
        d.rectangle((x - 4, y - 4, x + pic.width + 3, y + pic.height + 3), outline=border, width=4)


def label(d, x, y, text, colour=DARK, note=None, note_colour=GREEN):
    d.text((x, y), text, font=font(24, "seguisb.ttf"), fill=colour)
    if note:
        nx = x + d.textlength(text, font=font(24, "seguisb.ttf")) + 18
        nw = d.textlength(note, font=font(21, "seguisb.ttf"))
        d.rounded_rectangle((nx, y - 1, nx + nw + 24, y + 33), 16, fill=note_colour)
        d.text((nx + 12, y + 2), note, font=font(21, "seguisb.ttf"), fill="white")


def plain(name):
    return os.path.basename(name)[4:] if os.path.basename(name)[:3].isdigit() else os.path.basename(name)


def pair(img, d, left, right, x, y, w, h, notes):
    """Two pictures of the folder side by side, with their file names."""
    a, b = Image.open(left), Image.open(right)
    ph = min(h - 90, int((w - 40) / (a.width / a.height + b.width / b.height)))
    pa, pb = fit(left, w, ph), fit(right, w, ph)
    x0 = x + (w - pa.width - pb.width - 40) // 2
    y0 = y + (h - ph - 80) // 2 + 40
    for pic, path, px, note in ((pa, left, x0, notes[0]), (pb, right, x0 + pa.width + 40, notes[1])):
        paste(img, d, pic, px, y0)
        d.text((px, y0 - 40), plain(path), font=font(24, "seguisb.ttf"), fill=DARK)
        if note:
            d.text((px, y0 + ph + 14), note, font=font(23), fill=(70, 84, 100))


def state_picture(step, state):
    """Frame of a step with the picture section in the given state; returns the file."""
    kind, a, b, fresh = state
    file = os.path.join(work, f"bg-{step}-{kind}-{os.path.splitext(a)[0]}-{os.path.splitext(b)[0] if b else ''}-{int(fresh)}.png")
    if os.path.exists(file):
        return file
    img, d = frame(step)
    d.line((PX, BAND, PX, H), fill=LINE, width=2)
    x, y, w, h = PX + 24, BAND + 16, PW - 48, PH - 32
    pics = os.path.join(take, "pics")
    if kind == "both":
        label(d, x, y, "Im Ordner C:\\AutoNumber-Demo")
        pair(img, d, os.path.join(pics, a), os.path.join(pics, b), x, y + 40, w, h - 40, ("", ""))
    else:
        pic = fit(os.path.join(pics, a), w, h - 56)
        if kind == "shown":
            label(d, x, y, "Vom Assistenten im Chat gezeigt", BLUE)
        else:
            label(d, x, y, "Im Ordner: " + plain(a), note="gerade gespeichert" if fresh else None)
        paste(img, d, pic, x + (w - pic.width) // 2, y + 56 + (h - 56 - pic.height) // 2, GREEN if fresh else None)
    img.save(file)
    return file


def text_card(lines, fnt, width, pad=34, gap=1.38):
    """A sheet of paper with text."""
    probe = ImageDraw.Draw(Image.new("RGB", (8, 8)))
    rows = []
    for ln in lines:
        rows += wrap(probe, ln, fnt, width - 2 * pad) if ln.strip() else [""]
    step = int(fnt.size * gap)
    card = Image.new("RGB", (width, 2 * pad + step * len(rows)), "white")
    d = ImageDraw.Draw(card)
    for i, ln in enumerate(rows):
        d.text((pad, pad + i * step), ln, font=fnt, fill=(30, 36, 44))
    return card


def intro_cards(first_garden, first_wedding):
    """(file, seconds) of the cards before the chat."""
    cards = []
    pics = os.path.join(take, "pics")

    def save(img, name, seconds):
        file = os.path.join(work, f"card-{name}.png")
        img.save(file)
        cards.append((file, seconds))

    # title and end card as in the other clips
    def blue(head, title, small=None):
        img = Image.new("RGB", (W, H), BLUE)
        d = ImageDraw.Draw(img)
        icon = Image.open(os.path.join(here, "..", "icon.png")).convert("RGBA")
        z = int(icon.width * 0.095)
        icon = icon.crop((z, z, icon.width - z, icon.height - z)).resize((200, 200), Image.LANCZOS)
        mask = Image.new("L", (200, 200), 0)
        ImageDraw.Draw(mask).rounded_rectangle((0, 0, 199, 199), 35, fill=255)
        img.paste(icon, (860, 250), mask)
        d.text((W // 2, 525), head, font=font(60), fill="white", anchor="mm")
        for i, ln in enumerate(wrap(d, title, font(78, "seguisb.ttf"), 1700)):
            d.text((W // 2, 640 + i * 100), ln, font=font(78, "seguisb.ttf"), fill="white", anchor="mm")
        for i, ln in enumerate(small or []):
            d.text((W // 2, 930 + i * 46), ln, font=font(27), fill="white", anchor="mm")
        return img

    save(blue(*captions["titel"][:2], [REAL, CREDIT]), "titel", 8)

    img, d = frame("ordner")
    pair(img, d, os.path.join(pics, first_garden), os.path.join(pics, first_wedding), 40, BAND, W - 80, H - BAND - 50,
         ("24 Nummern, noch keine Namen", "151 Nummern, 7 Namen"))
    d.text((W // 2, H - 34), CREDIT, font=font(22), fill=(70, 84, 100), anchor="mm")
    save(img, "ordner", 8)

    img, d = frame("mail")
    mail = text_card(open(os.path.join(here, "email.txt"), encoding="utf-8").read().splitlines(), font(21), 1000, gap=1.34)
    pic = fit(os.path.join(pics, first_garden), 760, 620)
    y = BAND + (H - BAND - mail.height) // 2
    paste(img, d, mail, 60, y)
    paste(img, d, pic, 1100, BAND + (H - BAND - pic.height) // 2)
    save(img, "mail", 10)

    img, d = frame("baum")
    ged = open(os.path.join(here, "Stammbaum_Haugen.ged"), encoding="utf-8-sig").read().splitlines()
    start = next(i for i, ln in enumerate(ged) if "INDI" in ln)
    cols = [text_card(ged[start + i * 22:start + (i + 1) * 22], font(23, "consola.ttf"), 520, gap=1.36) for i in range(3)]
    for i, col in enumerate(cols):
        paste(img, d, col, 120 + i * 580, BAND + (H - BAND - col.height) // 2)
    d.text((W // 2, H - 34), "Stammbaum_Haugen.ged · 17 Personen in fünf Familien, frei erfunden", font=font(22), fill=(70, 84, 100), anchor="mm")
    save(img, "baum", 8)

    return cards


# ---------------------------------------------------------------- timeline

events = []
for line in open(os.path.join(take, "log.txt"), encoding="utf-8-sig"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) >= 2:
        events.append((float(parts[0]), parts[1], parts[2] if len(parts) > 2 else ""))
rec = next(e for e in events if e[1] == "rec")
zero = rec[0] - int(rec[2]) / 1e6   # wall-clock time of the first frame
events = [(t - zero, kind, name) for t, kind, name in events]



def dialog_frames(a, b):
    """First and last moment between a and b at which the file dialog covers the title bar of the chat."""
    grey = subprocess.run([ffmpeg, "-loglevel", "error", "-ss", f"{a:.3f}", "-t", f"{b - a:.3f}", "-i", os.path.join(take, "raw.mkv"),
                           "-vf", "fps=20,crop=300:14:40:6,scale=1:1,format=gray", "-f", "rawvideo", "-"],
                          check=True, capture_output=True).stdout
    bright = [i for i, value in enumerate(grey) if value > 110]   # the title bar of the chat is black
    if not bright:
        raise SystemExit("file dialog not found in the recording")
    return a + bright[0] / 20, a + (bright[-1] + 1) / 20


segments = []   # (start, end, speed, step) in recording time
step = enter = start = None
for v, kind, name in events:
    if kind == "paste":
        step, start = name, v - 0.5
    elif kind == "dialog":                      # the file dialog shows private folders: out, by what the frames show
        shown = dialog_frames(v - 1.0, next(t for t, k, n in events if k == "enter" and n == step))
        segments.append((start, min(v - 0.1, shown[0] - 0.2), TYPING, step))
        start = shown[1] + 0.4
    elif kind == "attached":
        pass
    elif kind == "enter":
        segments.append((start, v + 0.8, TYPING, step))
        enter = v + 0.8
    elif kind == "stable":
        answered = max(enter + 0.5, v - STILL)
        segments.append((enter, answered, max(1.0, (answered - enter) / WAIT), step))
        segments.append((answered, answered + HEAD, 1.0, step))
    elif kind in ("show", "scroll"):
        start = v - 0.2
    elif kind in ("showend", "done"):
        segments.append((start, v + 0.2, 1.0, step))


def speed_at(v):
    return next((s for a, b, s, _ in segments if a <= v < b), 0)


# what the picture section shows, as a function of the recording time
first_paste = next(v for v, kind, _ in events if kind == "paste")
latest = {}          # 'Garten' / 'Hochzeit' -> file of the current state
changes = []         # (time, file or None, fresh until)
for v, kind, name in events:
    if kind == "pic":
        changes.append((v, name, v + FRESH * speed_at(v) if v > first_paste else v))
shows = []
for v, kind, name in events:
    if kind == "show":
        shows.append([v - 0.2, None, name])
    elif kind == "showend":
        shows[-1][1] = v + 0.2


def state(v, step):
    for a, b, name in shows:
        if a <= v < b:
            return ("shown", name, "", False)
    current = {}
    last = None
    for t, name, fresh in changes:
        if t <= v:
            current[plain(name)] = name
            if t > first_paste:
                last = (name, v < fresh)
    names = sorted(current)
    if last and last[1]:
        return ("one", last[0], "", True)
    if last is None or captions[step][2] == "beide":
        return ("both", current[names[0]], current[names[1]], False)
    return ("one", last[0], "", False)


points = sorted({p for t, _, fresh in changes for p in (t, fresh)} | {p for a, b, _ in shows for p in (a, b)})
pieces = []   # (start, end, speed, background)
for a, b, speed, step in segments:
    cuts = [a] + [p for p in points if a < p < b] + [b]
    for x, y in zip(cuts, cuts[1:]):
        if y - x >= 0.04:
            pieces.append((x, y, speed, state_picture(step, state((x + y) / 2, step))))

# ---------------------------------------------------------------- encoding

garden = [n for _, n, _ in changes if "Garten" in n]
wedding = [n for _, n, _ in changes if "Hochzeit" in n]
cards = intro_cards(garden[0], wedding[0])

end_img = Image.new("RGB", (W, H), BLUE)
d = ImageDraw.Draw(end_img)
a, b = fit(os.path.join(take, "pics", garden[-1]), 900, 560), fit(os.path.join(take, "pics", wedding[-1]), 900, 560)
x0 = (W - a.width - b.width - 50) // 2
end_img.paste(a, (x0, 70))
end_img.paste(b, (x0 + a.width + 50, 70))
d.text((W // 2, 740), captions["ende"][0], font=font(56), fill="white", anchor="mm")
d.text((W // 2, 830), captions["ende"][1], font=font(46, "seguisb.ttf"), fill="white", anchor="mm")
d.text((W // 2, 1000), CREDIT, font=font(26), fill="white", anchor="mm")
end_file = os.path.join(work, "card-ende.png")
end_img.save(end_file)

codec = ["-r", "30", "-c:v", "libx264", "-preset", "medium", "-crf", "19", "-pix_fmt", "yuv420p", "-video_track_timescale", "15360"]
parts = []


def run(args, out):
    subprocess.run([ffmpeg, "-y", "-loglevel", "error"] + args + codec + [out], check=True)
    parts.append(out)


for i, (file, seconds) in enumerate(cards):
    run(["-loop", "1", "-framerate", "30", "-t", str(seconds), "-i", file], os.path.join(work, f"a{i:02d}.mp4"))
raw = os.path.join(take, "raw.mkv")
for i, (a, b, speed, bg) in enumerate(pieces):
    length = (b - a) / speed
    graph = f"[0:v]setpts=(PTS-STARTPTS)/{speed:.4f},fps=30[c];[1:v][c]overlay=0:{BAND}:eof_action=repeat[o]"
    run(["-ss", f"{a:.3f}", "-t", f"{b - a:.3f}", "-i", raw, "-loop", "1", "-framerate", "30", "-i", bg,
         "-filter_complex", graph, "-map", "[o]", "-t", f"{length:.3f}"], os.path.join(work, f"b{i:03d}.mp4"))
run(["-loop", "1", "-framerate", "30", "-t", "6", "-i", end_file], os.path.join(work, "c.mp4"))

listing = os.path.join(work, "parts.txt")
with open(listing, "w", encoding="utf-8") as f:
    f.writelines(f"file '{os.path.abspath(p).replace(os.sep, '/')}'\n" for p in parts)
subprocess.run([ffmpeg, "-y", "-loglevel", "error", "-f", "concat", "-safe", "0", "-i", listing, "-c", "copy",
                "-movflags", "+faststart", result], check=True)
total = sum(s for _, s in cards) + sum((b - a) / s for a, b, s, _ in pieces) + 6
print(f"{len(parts)} parts, {total:.0f} s -> {result}")
