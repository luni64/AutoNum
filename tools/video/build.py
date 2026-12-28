"""Cuts the recording and adds captions, click rings, stills, title and end card.
usage: build.py <take folder> <ffmpeg> <out.mp4>"""
import subprocess, sys

take, ffmpeg, out = sys.argv[1:4]
TITLE, END = 2.0, 3.0
events, offset = [], 0.0
for i, line in enumerate(open(take + '/log.txt', encoding='utf-8-sig')):
    t, kind, arg = line.rstrip('\n').split('|', 2)
    if kind == 'offset':
        offset = float(arg)
    events.append((i, float(t), kind, arg))
events = [(i, t + offset, k, a) for i, t, k, a in events]

# timeline: ('rec', from, to, speed) or ('still', png, seconds); captions and clicks in output time
parts, caps, clicks = [], [], []
now, start, speed = 0.0, events[0][1], 1.0


def close(t):
    global now, start
    if start is not None and t > start:
        parts.append(('rec', start, t, speed))
        now += (t - start) / speed
    start = None


for i, t, kind, arg in events:
    at = now + ((t - start) / speed if start is not None else 0)
    if kind == 'cap':
        caps.append([at, None, i])
    elif kind == 'click':
        clicks.append((at, *map(int, arg.split(','))))
    elif kind == 'speed':
        close(t); start, speed = t, float(arg)
    elif kind == 'cut':
        close(t)
    elif kind == 'on':
        start = t
    elif kind == 'still':
        png, sec, text = arg.split('|', 2)
        parts.append(('still', f'{take}/{png}.png', float(sec)))
        if text:
            caps.append([now, now + float(sec), i])
        now += float(sec)
    elif kind == 'end':
        close(t + .4)
for n, c in enumerate(caps):
    c[1] = c[1] or (caps[n + 1][0] if n + 1 < len(caps) else now)

inputs, graph, count = ['-i', take + '/raw.mkv'], [], 1


def image(png, sec):
    global count
    inputs.extend(['-loop', '1', '-framerate', '30', '-t', f'{sec:.3f}', '-i', png])
    count += 1
    return count - 1


for n, p in enumerate(parts):
    if p[0] == 'rec':
        graph.append(f'[0:v]trim={p[1]:.3f}:{p[2]:.3f},setpts=(PTS-STARTPTS)/{p[3]},fps=30,scale=1920:1080:flags=lanczos,format=yuv420p,setsar=1[p{n}]')
    else:
        graph.append(f'[{image(p[1], p[2])}:v]fps=30,format=yuv420p,setsar=1[p{n}]')
graph.append(''.join(f'[p{n}]' for n in range(len(parts))) + f'concat=n={len(parts)}:v=1,fps=30[v]')
cur = 'v'


def overlay(png, at, sec, x, y, fade):
    global cur
    n = image(png, sec)
    graph.append(f'[{n}:v]format=rgba,fade=in:st=0:d={fade}:alpha=1,fade=out:st={sec - fade:.3f}:d={fade}:alpha=1,setpts=PTS+{at:.3f}/TB[o{n}]')
    graph.append(f'[{cur}][o{n}]overlay={x}:{y}:eof_action=pass[v{n}]')
    cur = f'v{n}'


for a, b, i in caps:
    overlay(f'{take}/cap{i}.png', a + .1, b - a - .15, 0, 965, .25)
for t, x, y in clicks:
    overlay(take + '/ring.png', max(0, t - .1), .6, int(x * 1.5 - 60), int(y * 1.5 - 60), .15)
for name, sec in ('title', TITLE), ('end', END):
    graph.append(f'[{image(f"{take}/{name}.png", sec)}:v]fps=30,format=yuv420p,setsar=1,fade=in:st=0:d=0.4,fade=out:st={sec - .4}:d=0.4[{name}]')
graph.append(f'[{cur}]format=yuv420p,setsar=1[body]')
graph.append('[title][body][end]concat=n=3:v=1[out]')
subprocess.run([ffmpeg, '-y', '-loglevel', 'error', *inputs, '-filter_complex', ';'.join(graph), '-map', '[out]',
                '-c:v', 'libx264', '-preset', 'veryfast', '-crf', '18', '-movflags', '+faststart', out], check=True)
print(f'{out}: {now + TITLE + END:.0f} s, captions at', [round(c[0] + TITLE, 1) for c in caps])
