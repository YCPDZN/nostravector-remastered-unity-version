#!/usr/bin/env python3
"""A model of plain coloured shapes, without textures or bones, as a small file that Shapes.cs draws.

    shapes.py <model.glb> <out.bytes> <metres high>
"""
import json, struct, sys
import numpy as np
from collections import OrderedDict

src, out, high = sys.argv[1], sys.argv[2], float(sys.argv[3])
b = open(src, 'rb').read(); n = struct.unpack('<I', b[12:16])[0]; j = json.loads(b[20:20 + n]); blob = b[28 + n:]
def read(i):
    a = j['accessors'][i]; v = j['bufferViews'][a['bufferView']]
    t = {5126: '<f4', 5123: '<u2', 5125: '<u4', 5121: 'u1'}[a['componentType']]; w = {'SCALAR': 1, 'VEC2': 2, 'VEC3': 3, 'VEC4': 4}[a['type']]
    return np.frombuffer(blob, t, a['count'] * w, v.get('byteOffset', 0) + a.get('byteOffset', 0)).reshape(-1, w)
def matrix(q):
    m = np.eye(4)
    if 'matrix' in q: return np.array(q['matrix']).reshape(4, 4).T
    x, y, z, w = q.get('rotation', [0, 0, 0, 1]); r = np.array([[1-2*(y*y+z*z), 2*(x*y-z*w), 2*(x*z+y*w)], [2*(x*y+z*w), 1-2*(x*x+z*z), 2*(y*z-x*w)], [2*(x*z-y*w), 2*(y*z+x*w), 1-2*(x*x+y*y)]])
    m[:3, :3] = r * np.array(q.get('scale', [1, 1, 1])); m[:3, 3] = q.get('translation', [0, 0, 0]); return m
groups = OrderedDict()
def walk(i, m):
    q = j['nodes'][i]; m = m @ matrix(q)
    if 'mesh' in q:
        for p in j['meshes'][q['mesh']]['primitives']:
            a = j['materials'][p['material']]; c = a.get('pbrMetallicRoughness', {}).get('baseColorFactor', [1, 1, 1, 1])[:3]; e = a.get('emissiveFactor', [0, 0, 0]); lit = max(e) * a.get('extensions', {}).get('KHR_materials_emissive_strength', {}).get('emissiveStrength', 1) > 0.25
            v = read(p['attributes']['POSITION']) @ m[:3, :3].T + m[:3, 3]; k = np.linalg.inv(m[:3, :3]).T; w = read(p['attributes']['NORMAL']) @ k.T; w /= np.maximum(np.linalg.norm(w, axis=1, keepdims=True), 1e-9)
            col = tuple(int(round(min(1, x) ** (1 / 2.2) * 255)) if not lit else int(round(min(1, y) ** (1 / 2.2) * 255)) for x, y in zip(c, e if lit else c))
            f = read(p['indices']).reshape(-1, 3)
            groups.setdefault(col if lit else None, []).append((v, w, col, f, a.get('doubleSided', False)))
    for c in q.get('children', []): walk(c, m)
for r in j['scenes'][j.get('scene', 0)]['nodes']: walk(r, np.eye(4))
every = np.concatenate([g[0] for l in groups.values() for g in l]); lo, hi = every.min(0), every.max(0); s = high / (hi[1] - lo[1]); mid = np.array([(lo[0] + hi[0]) / 2, lo[1], (lo[2] + hi[2]) / 2])
with open(out, 'wb') as o:
    o.write(struct.pack('<i', len(groups)))
    for key, parts in groups.items():
        V, N, C, F = [], [], [], []; at = 0
        for v, w, col, f, both in parts:
            # Unity looks along +z with x to the right, so one axis is mirrored
            v = (v - mid) * s * [-1, 1, 1]; w = w * [-1, 1, 1]
            V.append(v); N.append(w); C.append(np.tile(np.array(col, 'u1'), (len(v), 1))); F.append(f[:, [0, 2, 1]] + at); at += len(v)
        V, N, C, F = map(np.concatenate, (V, N, C, F))
        o.write(struct.pack('<Biii', 0 if key is None else 1, *( [0] if False else [len(V), len(F) * 3, 0])))
        o.write(V.astype('<f4').tobytes() + (N * 127).round().astype('i1').tobytes() + C.tobytes() + F.astype('<u4').tobytes())
print(len(every), 'points', len(groups), 'groups', (hi - lo) * s)
