#!/usr/bin/env python3
"""Draws space without Unity, to see roughly what it looks like.

    look.py <folder for the pictures> <scene> [<scene> ...]

Look3.cs stages the scenes with the game's own code and writes down what would be drawn; this turns the game's own shaders into WebGL and
look.js draws them in a browser, with the bloom, exposure and tone curve of the game. No shadows, no bodies. Needs dotnet 8, glslang-tools,
spirv-cross and node with playwright.
Scenes: earth, orbit-<sort>[-n], low-<sort>[-n], foot-<sort>[-n], dusk-..., night-..., mars, port-great, port-small, port-den, hall-great, hall-den, fight, jump,
town-<realm>[-turn[-metres]], cabins, chat, gang, drunk[-sip[-<turn>]], cave-<floor>[-<metres on>[-<turn>]], hermit[-<north>-<east>-<turn>],
deck-<nostra|jewel|number>-<deck>[-<place>[-<turn>[-<which way she looks out there>]]]
menu-<height|risen|orion|reigns|alone|zark>[-<seconds>]
Sorts: lush, ocean, arid, lava, toxic, frozen, barren, and gas (orbit only)
"""
import json, os, re, subprocess, sys
HERE = os.path.dirname(os.path.abspath(__file__)); HOME = os.path.normpath(HERE + '/../..'); SH = HOME + '/Assets/Nostravector/Shaders/'
WHICH = {'NVWorldGround': 'ground', 'NVWorldAir': 'air', 'NVWorldGrowth': 'growth', 'NVDeepSky': 'sky', 'NVStar': 'star', 'NVHullPlate': 'plate', 'NVSpark': 'fire', 'NVPicture': 'picture', 'NVEnergy': 'energy', 'NVCharacter': 'ship', 'NVCave': 'cave', 'NVSplitWorld': 'split', 'NVEarthInHand': 'held', 'NVNightmare': 'dread', 'NVQuietSky': 'hush'}
GEAR = '''#include "urp.hlsl"
struct A { float4 pos : POSITION; float3 n : NORMAL; float4 c : COLOR; }; struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; float4 c : COLOR; };
V vert(A i) { V o; o.ws = TransformObjectToWorld(i.pos.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n); o.c = float4(pow(max(i.c.rgb, 0.0), 2.2) * 1.3, 1.0); return o; }
float4 frag(V i) : SV_Target { SurfaceData d = NoSurface(); d.albedo = i.c.rgb; d.smoothness = 0.1; InputData x = NoInput(); x.positionWS = i.ws; x.normalWS = normalize(i.n); x.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.ws); x.bakedGI = SampleSH(x.normalWS); return UniversalFragmentPBR(x, d); }'''

def run(a, **k):
    r = subprocess.run(a, capture_output=True, text=True, **k)
    if r.returncode: sys.exit(' '.join(a) + '\n' + '\n'.join((r.stdout + r.stderr).splitlines()[:14]))
    return r.stdout

def forward(text):
    """The first pass of a shader, with what all its passes share."""
    text = re.sub(r'(?m)//.*$', '', text); shared = ''
    m = re.search(r'HLSLINCLUDE(.*?)ENDHLSL', text, re.S)
    if m: shared = m.group(1); text = text[:m.start()] + text[m.end():]
    s = shared + re.search(r'HLSLPROGRAM(.*?)ENDHLSL', text, re.S).group(1)
    s = re.sub(r'#include "Packages/[^"]+"', '#include "urp.hlsl"', s)
    s = '#define NV_EVERY\n' + s
    return re.sub(r'(?m)^\s*#pragma .*$', '', s).replace('(SurfaceData)0', 'NoSurface()').replace('(InputData)0', 'NoInput()')

def translate(work):
    out = {}
    for name, short in list(WHICH.items()) + [(None, 'gear')]:
        src = forward(open(SH + name + '.shader', encoding='utf-8-sig').read()) if name else GEAR
        f = f'{work}/{short}'; open(f + '.hlsl', 'w').write(src); out[short] = {}
        for stage in ('vert', 'frag'):
            run(['glslangValidator', '-D', '-V', '-S', stage, '-e', stage, '--source-entrypoint', stage, '--auto-map-bindings', '--auto-map-locations', '--hlsl-iomap', '-I' + HERE, '-I' + SH, '-o', f'{f}.{stage}.spv', f + '.hlsl'])
            g = run(['spirv-cross', f'{f}.{stage}.spv', '--version', '300', '--es'])
            g = re.sub(r'precision mediump float;', 'precision highp float;', g)
            # What goes from one to the other has to have the same name in both
            for n in re.findall(r'(?m)^\s*(?:flat )?' + ('out' if stage == 'vert' else 'in') + r' (?:highp |mediump )?\w+ (\w+);', g): g = re.sub(rf'\b{n}\b', 'via_' + n.split('_', 1)[1] if not n.startswith('_entry') else 'via_' + n.split('_')[-1], g)
            for n in re.findall(r'(?m)^\s*(?:layout\([^)]*\) )?in (?:highp |mediump )?\w+ (\w+);', g) if stage == 'vert' else []: g = re.sub(rf'\b{n}\b', 'in_' + n.split('_')[-1], g)
            out[short][stage] = g
    json.dump(out, open(work + '/shaders.json', 'w'))

if __name__ == '__main__':
    to = os.path.abspath(sys.argv[1]); work = to + '/work'; os.makedirs(work, exist_ok=True)
    translate(work)
    if len(sys.argv) < 3: sys.exit('shaders translated')
    run(['dotnet', 'build', HERE + '/sim3.csproj', '-v', 'q', '-o', work + '/sim', f'-p:BaseIntermediateOutputPath={work}/obj/'])
    # Three at a time; more of them and the browsers starve each other
    from concurrent.futures import ThreadPoolExecutor
    def one(scene): return run(['dotnet', work + '/sim/sim3.dll', 'look', work, scene]) + run(['node', HERE + '/look.js', HOME, work, to, scene])
    with ThreadPoolExecutor(int(os.environ.get('MANY', 3))) as crowd:
        for said in crowd.map(one, sys.argv[2:]): print(said, end='')
