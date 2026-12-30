"""Builds the ground-truth files from the detector's candidates and a review by eye.

Workflow (see README.md):
  1. DetectionEval candidates <images> <work>      -> <work>/<name>.candidates.json + reduced photo
  2. look through the candidates, note below which ones are faces
  3. python build_groundtruth.py <work> groundtruth [<review folder>]

Per photo: every candidate of the first pass with score >= 0.7 counts as a face ("green"),
unless listed under remove. verified = the review picture was checked by a second person. add = further candidates that are faces, at = faces (x, y, size) that are no candidate at all. optional = candidates
(or positions x, y, size) where one can argue: destroyed, turned away, blurred. Optional
faces count neither as missed nor as false detections.
"""
import json, os, sys, glob

REVIEW = {
    "01_family_garden":            dict(remove=[24], verified=True),
    "02_wedding_flag":             dict(verified=True),
    "03_wedding_slope":            dict(verified=True),
    "04_wedding_large_damage":     dict(add=[140, 286], verified=True),
    "05_wedding_stains":           dict(add=[252],
                                        optional=[269, 255, 249, 144, 304, 141, 321, 350, 300, 145, 139],
                                        optional_at=[(4367, 2010, 60)], verified=True),
    "06_tennis_group_madeira":     dict(verified=True),
    "07_school_class_1910":        dict(remove=[39], add=[82], verified=True),
    "08_young_men_steps_damaged":  dict(add=[28], at=[(705, 511, 90), (504, 473, 90)], verified=True),   # three heads destroyed by damage
    "09_large_student_group":      dict(add=[100, 95, 96, 98], at=[(100, 1144, 30)], verified=True),   # at: leftmost man, face damaged
    "10_family_1880s":             dict(verified=True),
    "11_school_children":          dict(verified=True),
    "12_cary_school_group":        dict(verified=True),
    "13_six_women":                dict(verified=True),
    "INTERNAL_football_team_torn": dict(verified=True),
}
NOTE = "Draft: the detector's candidates, checked by eye by Claude on 2026-12-30. Not verified by a second person."
VERIFIED_NOTE = "The detector's candidates, checked by eye by Claude and then by Lutz on the review picture, 2026-12-30."

def same(a, b):
    ix = max(0, min(a['x'] + a['w'], b['x'] + b['w']) - max(a['x'], b['x']))
    iy = max(0, min(a['y'] + a['h'], b['y'] + b['h']) - max(a['y'], b['y']))
    return ix * iy > 0.5 * min(a['w'] * a['h'], b['w'] * b['h'])

def main(work, out, review=None):
    os.makedirs(out, exist_ok=True)
    for path in sorted(glob.glob(os.path.join(work, '*.candidates.json'))):
        name = os.path.basename(path).split('.')[0]
        if name not in REVIEW:
            print('no review for', name); continue
        r = REVIEW[name]
        d = json.load(open(path)); c = {k['index']: k for k in d['candidates']}
        green = [k for k in d['candidates'] if k['score'] >= 0.7 and k['divisor'] == 1]
        for k in sorted((k for k in d['candidates'] if k['score'] >= 0.7 and k['divisor'] > 1), key=lambda k: k['divisor']):
            if k['w'] / k['divisor'] >= 64 and not any(same(g, k) for g in green):
                green.append(k)
        optional = set(r.get('optional', []))
        faces = []
        for k in green + [c[i] for i in r.get('add', [])] + [c[i] for i in optional if c[i] not in green]:
            if k['index'] in r.get('remove', []):
                continue
            face = dict(x=round(k['x'] + k['w'] / 2, 1), y=round(k['y'] + k['h'] / 2, 1), size=round(k['w'], 1))
            if k['index'] in optional:
                face['optional'] = True
            faces.append(face)
        for x, y, size in r.get('at', []):
            faces.append(dict(x=x, y=y, size=size))
        for x, y, size in r.get('optional_at', []):
            faces.append(dict(x=x, y=y, size=size, optional=True))
        json.dump(dict(image=d['image'], width=d['width'], height=d['height'], kind='center', note=VERIFIED_NOTE if r.get('verified') else NOTE, faces=faces),
                  open(os.path.join(out, name + '.json'), 'w'), indent=2)
        real = sum(1 for f in faces if not f.get('optional'))
        print(f'{name}: {real} faces, {len(faces) - real} optional')

        if review:
            from PIL import Image, ImageDraw
            Image.MAX_IMAGE_PIXELS = None
            os.makedirs(review, exist_ok=True)
            im = Image.open(os.path.join(work, name + '.jpg')).convert('RGB')
            dr = ImageDraw.Draw(im)
            for f in faces:
                s = max(12, f['size'] * 0.6)
                col = (255, 150, 0) if f.get('optional') else (0, 230, 0)
                dr.ellipse([f['x'] - s, f['y'] - s, f['x'] + s, f['y'] + s], outline=col, width=max(3, int(s / 8)))
            im.save(os.path.join(review, name + '_review.jpg'), quality=85)

if __name__ == '__main__':
    main(*sys.argv[1:4])
