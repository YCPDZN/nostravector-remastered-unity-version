#!/usr/bin/env python3
"""The Mascar Frame as one small file that Scripts/Combat/MascarFrame.cs draws and moves.

    frame.py <mascar_frame.glb> <mascar_frame_orbital_rampage.glb> <out.bytes>

Both models have the same shapes, joints and ten moves, and differ only in their paint, so every point carries two colours: the yellow of the
second phase and the titanium of the third. The file, all little endian:
    joints: count, then for each its parent (-1 for none) and its place, three floats
    parts:  count, then for each its joint, whether it shines, points, corners; places, directions (three signed bytes), both colours, corners
    moves:  count, then for each its name (length first), its seconds, and its keys; a turn per joint for every key. Where the whole of
            it goes is not in here, because the fight decides that itself
"""
import json, struct, sys
import numpy as np

def load(src):
    b = open(src, 'rb').read(); n = struct.unpack('<I', b[12:16])[0]
    return json.loads(b[20:20 + n]), b[28 + n:]
(j, blob), (k, other) = load(sys.argv[1]), load(sys.argv[2])
assert blob == other, 'the two models are not the same shapes any more'

def read(i):
    a = j['accessors'][i]; v = j['bufferViews'][a['bufferView']]
    t = {5126: '<f4', 5123: '<u2', 5125: '<u4', 5121: 'u1'}[a['componentType']]; w = {'SCALAR': 1, 'VEC2': 2, 'VEC3': 3, 'VEC4': 4}[a['type']]
    return np.frombuffer(blob, t, a['count'] * w, v.get('byteOffset', 0) + a.get('byteOffset', 0)).reshape(-1, w)
# The man inside is the Orion who came along with them (Art/Human/Head_Orion, Hair_Orion): his skin, and grey instead of nearly black
SKIN, GREY = [200, 152, 128], [124, 119, 112]
def paint(m, lit):
    if m['name'].endswith('pilot head'): return SKIN
    if m['name'].endswith('pilot beard'): return GREY
    # What shines keeps the colour it is painted with: its glow is only as strong as it was meant to be in a browser
    return [int(round(min(1, x) ** (1 / 2.2) * 255)) for x in m['pbrMetallicRoughness'].get('baseColorFactor', [1, 1, 1, 1])[:3]]

nodes = j['nodes']
joints = [i for i, q in enumerate(nodes) if 'mesh' not in q]
number = {n: i for i, n in enumerate(joints)}
parent = {c: i for i, q in enumerate(nodes) for c in q.get('children', [])}
mirror = np.array([-1, 1, 1])
def outward(v, n, f):
    """The browser draws both sides of everything, and many triangles are the wrong way round there. Here only the outside is drawn, and which side that is their directions say."""
    turned = (np.cross(v[f[:, 1]] - v[f[:, 0]], v[f[:, 2]] - v[f[:, 0]]) * n[f].sum(1)).sum(1) < 0
    f = f.copy(); f[turned] = f[turned][:, [0, 2, 1]]
    return f
def hair(v, n, f):
    """A pilot's head has none. The top and the back of it once more, a little further out."""
    low, high = v.min(0), v.max(0); up = (v[f].mean(1)[:, 1] - low[1]) / (high[1] - low[1]); fore = (v[f].mean(1)[:, 2] - low[2]) / (high[2] - low[2])
    f = f[(up > 0.73) | (up > 0.35) & (fore < 0.45)]; mid = (low + high) / 2
    return mid + (v - mid) * [1.07, 1.06, 1.07], n, f
parts = {}
for i, q in enumerate(nodes):
    if 'mesh' not in q: continue
    assert not any(x in q for x in ('translation', 'rotation', 'scale', 'matrix'))
    for p in j['meshes'][q['mesh']]['primitives']:
        a, b = j['materials'][p['material']], k['materials'][p['material']]
        lit = max(a.get('emissiveFactor', [0])) > 0.25
        parts.setdefault((number[parent[i]], lit), []).append((read(p['attributes']['POSITION']) * mirror, read(p['attributes']['NORMAL']) * mirror, paint(a, lit), paint(b, lit), outward(read(p['attributes']['POSITION']), read(p['attributes']['NORMAL']), read(p['indices']).reshape(-1, 3))[:, [0, 2, 1]]))
        if a['name'].endswith('pilot head'):
            v, n, f = hair(read(p['attributes']['POSITION']), read(p['attributes']['NORMAL']), read(p['indices']).reshape(-1, 3))
            parts[number[parent[i]], lit].append((v * mirror, n * mirror, GREY, GREY, outward(v, n, f)[:, [0, 2, 1]]))
with open(sys.argv[3], 'wb') as o:
    o.write(struct.pack('<i', len(joints)))
    for n in joints: o.write(struct.pack('<i3f', number.get(parent.get(n), -1), *(np.array(nodes[n].get('translation', [0, 0, 0])) * mirror)))
    o.write(struct.pack('<i', len(parts)))
    for (joint, lit), those in parts.items():
        V, N, A, B, F = [], [], [], [], []; at = 0
        for v, w, a, b, f in those:
            V.append(v); N.append(w); A.append(np.tile(np.array(a, 'u1'), (len(v), 1))); B.append(np.tile(np.array(b, 'u1'), (len(v), 1))); F.append(f + at); at += len(v)
        V, N, A, B, F = map(np.concatenate, (V, N, A, B, F))
        o.write(struct.pack('<4i', joint, lit, len(V), len(F) * 3))
        o.write(V.astype('<f4').tobytes() + (N * 127).round().astype('i1').tobytes() + A.tobytes() + B.tobytes() + F.astype('<u2').tobytes())
    o.write(struct.pack('<i', len(j['animations'])))
    for m in j['animations']:
        turns, times = {}, None
        for c in m['channels']:
            s = m['samplers'][c['sampler']]; times = read(s['input'])[:, 0]; v = read(s['output'])
            if c['target']['path'] == 'rotation': turns[number[c['target']['node']]] = v * [1, -1, -1, 1]
            else: assert c['target']['node'] == joints[0]
        assert np.allclose(np.diff(times), times[-1] / (len(times) - 1), atol=1e-3)
        name = m['name'].encode()
        o.write(struct.pack('<B', len(name)) + name + struct.pack('<fi', times[-1], len(times)))
        for t in range(len(times)):
            for n in range(len(joints)): o.write((turns[n][t] if n in turns else np.array([0, 0, 0, 1])).astype('<f4').tobytes())
        print(m['name'], times[-1])
every = np.concatenate([v[0] for l in parts.values() for v in l]); print(len(joints), 'joints', len(parts), 'parts', len(every), 'points')
