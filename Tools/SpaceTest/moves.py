#!/usr/bin/env python3
"""Draws what `sim3.dll fists poses <file>` wrote down: one row for every move, one body for every moment. Needs pillow.

    moves.py <file> <picture> [<part of a name> ...] [turn=<degrees>]
"""
import json, math, sys
from PIL import Image, ImageDraw
rows = json.load(open(sys.argv[1])); turn = 60; want = []
for a in sys.argv[3:]:
    if a.startswith('turn='): turn = float(a[5:])
    else: want.append(a)
rows = [r for r in rows if not want or any(w in r['m'] for w in want)]
CW, CH, K = 190, 250, 100
if all('two' in r['f'][0] for r in rows): CW = 250; K = 80
c, s = math.cos(math.radians(turn)), math.sin(math.radians(turn))
LEFT, RIGHT, MID = (80, 150, 255), (255, 120, 70), (200, 205, 215)
# from, to, width in metres at either end, colour
LIMBS = [(3, 4, .11, .09, LEFT), (4, 5, .09, .07, LEFT), (6, 7, .11, .09, RIGHT), (7, 8, .09, .07, RIGHT), (9, 10, .16, .12, LEFT), (10, 11, .12, .08, LEFT), (12, 13, .16, .12, RIGHT), (13, 14, .12, .08, RIGHT), (11, 15, .08, .07, LEFT), (14, 16, .08, .07, RIGHT)]
def draw(d, b, ox, oy):
    def P(p): x = p[0] * c + p[2] * s; z = -p[0] * s + p[2] * c; return ox + x * K, oy - p[1] * K, z
    b = [list(p) for p in b]
    todo = []
    def add(a, e, w1, w2, col): todo.append(((P(a)[2] + P(e)[2]) / 2, a, e, w1, w2, col))
    for i, j, w1, w2, col in LIMBS: add(b[i], b[j], w1, w2, col)
    hips, chest, head, across, looks, level = b[0], b[1], b[2], b[17], b[18], b[19]
    up = [head[i] - chest[i] for i in range(3)]; top = [chest[i] + up[i] * .8 for i in range(3)]
    off = lambda p, v, k: [p[i] + v[i] * k for i in range(3)]
    todo.append((P(chest)[2], 'body', [off(hips, level, -.14), off(chest, across, -.16), off(top, across, -.20), off(top, across, .20), off(chest, across, .16), off(hips, level, .14)], 0, 0, MID))
    crown = off(head, up, .32); todo.append((P(crown)[2], crown, crown, .22, .22, (235, 200, 170))); nose = off(crown, looks, .12); todo.append((P(nose)[2], nose, nose, .07, .07, (250, 90, 90)))
    for p, col in ((5, LEFT), (8, RIGHT)): todo.append((P(b[p])[2], b[p], b[p], .11, .11, tuple(int(x * .8) for x in col)))
    for z, a, e, w1, w2, col in sorted(todo, key=lambda t: -t[0]):
        f = max(.45, min(1.15, .85 - z * .5)); col = tuple(min(255, int(x * f)) for x in col); dark = tuple(int(x * .35) for x in col)
        if a == 'body':
            q = [P(p)[:2] for p in e]; d.polygon(q, fill=col); d.line(q + [q[0]], fill=dark, width=2); continue
        (x1, y1, _), (x2, y2, _) = P(a), P(e); r1, r2 = w1 * K / 2, w2 * K / 2; l = math.hypot(x2 - x1, y2 - y1)
        for grow, k in ((1.5, dark), (0, col)):
            for x, y, r in ((x1, y1, r1), (x2, y2, r2)): d.ellipse((x - r - grow, y - r - grow, x + r + grow, y + r + grow), fill=k)
            if l > 1: nx, ny = (y1 - y2) / l, (x2 - x1) / l; d.polygon([(x1 + nx * (r1 + grow), y1 + ny * (r1 + grow)), (x2 + nx * (r2 + grow), y2 + ny * (r2 + grow)), (x2 - nx * (r2 + grow), y2 - ny * (r2 + grow)), (x1 - nx * (r1 + grow), y1 - ny * (r1 + grow))], fill=k)
most = max(len(r['f']) for r in rows); im = Image.new('RGB', (CW * most, CH * len(rows)), (28, 31, 38)); d = ImageDraw.Draw(im)
for y, r in enumerate(rows):
    floor = y * CH + CH - 22; d.line((0, floor, CW * most, floor), fill=(90, 95, 105))
    for x, f in enumerate(r['f']):
        if 'b' in f: draw(d, f['b'], x * CW + CW * .45, floor)
        else:
            for b in f['two']: draw(d, b, x * CW + CW * .05, floor)
        d.text((x * CW + 4, floor + 4), str(f['u']), fill=(160, 165, 175))
    d.text((4, y * CH + 3), r['m'], fill=(255, 235, 120))
im.save(sys.argv[2]); print(im.size)
