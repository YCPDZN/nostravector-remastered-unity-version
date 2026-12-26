#!/usr/bin/env python3
"""Compiles every pass of the game's shaders against the real URP shader library, with the compiler that comes with Unity.

    shaders.py <Unity's Editor/Data folder> [<shader> ...]      all the shaders of space, if none are named

On Linux it takes these from Unity.tar.xz: Editor/Data/Tools/libdxcompiler.so and Editor/Data/Resources/PackageManager/BuiltInPackages.
"""
import ctypes as C, os, re, sys, tempfile, uuid
SH = os.path.normpath(os.path.dirname(os.path.abspath(__file__)) + '/../../Assets/Nostravector/Shaders') + '/'
SPACE = ['NVWorldGround', 'NVWorldAir', 'NVWorldGrowth', 'NVDeepSky', 'NVStar', 'NVHullPlate', 'NVSpark', 'NVCharacter', 'NVPicture', 'NVEnergy']
LIT = ('_MAIN_LIGHT_SHADOWS_CASCADE=1', '_SHADOWS_SOFT=1', '_ADDITIONAL_LIGHTS=1', '_CLUSTER_LIGHT_LOOP=1', '_REFLECTION_PROBE_ATLAS=1', '_SCREEN_SPACE_OCCLUSION=1')
PHONE = ('SHADER_API_MOBILE=1',)     # what NVCommon.hlsl goes by

def passes(f):
    s = open(SH + f + '.shader', encoding='utf-8-sig').read(); shared = ''
    m = re.search(r'HLSLINCLUDE(.*?)ENDHLSL', s, re.S)
    if m: shared = m.group(1); s = s[:m.start()] + s[m.end():]
    for m in re.finditer(r'HLSLPROGRAM(.*?)ENDHLSL', s, re.S):
        names = re.findall(r'Name\s+"(\w+)"', s[:m.start()])
        yield names[-1] if names else 'Main', shared + m.group(1)

class Buffer(C.Structure): _fields_ = [('at', C.c_void_p), ('size', C.c_size_t), ('page', C.c_uint32)]
guid = lambda s: (C.c_char * 16).from_buffer_copy(uuid.UUID(s).bytes_le)
def call(o, slot, *a, result=C.c_int32):
    """A method of a COM object, by its place in the table."""
    table = C.cast(o, C.POINTER(C.POINTER(C.c_void_p)))[0]
    return C.CFUNCTYPE(result, C.c_void_p, *[type(x) for x in a])(table[slot])(o, *a)

class Compiler:
    def __init__(self, data):
        lib = C.CDLL(data + '/Tools/libdxcompiler.so'); lib.DxcCreateInstance.argtypes = [C.c_void_p] * 3; lib.DxcCreateInstance.restype = C.c_int32
        def make(kind, face):
            o = C.c_void_p(); r = lib.DxcCreateInstance(guid(kind), guid(face), C.byref(o))
            if r: sys.exit(f'no compiler: {r & 0xffffffff:x}')
            return o
        self.dxc = make('73e22d93-e6ce-47f3-b5bf-f0664f39c1b0', '228B4687-5A6A-4730-900C-9702B2203F54')
        tools = make('6245d6af-66e0-48fd-80b4-4d271796748c', '4605C4CB-2019-492A-ADA4-65F20BB7D67F'); self.files = C.c_void_p(); call(tools, 9, C.cast(C.byref(self.files), C.c_void_p))
        self.inc = tempfile.mkdtemp(); os.symlink(data + '/Resources/PackageManager/BuiltInPackages', self.inc + '/Packages')
    def __call__(self, src, stage, defs):
        a = ['pass.hlsl', '-HV', '2018', '-T', ('vs' if stage == 'vert' else 'ps') + '_6_2', '-E', stage, '-I', self.inc, '-I', SH, '-Wno-everything', '-Zpc', '-Vd']
        for d in ('SHADER_API_D3D11', 'UNITY_VERSION=60000006', 'UNITY_COMPILER_HLSL', 'UNITY_COMPILER_DXC', 'SHADER_TARGET=45', 'UNITY_REVERSED_Z=1', 'SHADER_STAGE_' + ('VERTEX' if stage == 'vert' else 'FRAGMENT') + '=1') + tuple(defs): a += ['-D', d]
        text = re.sub(r'#pragma .*', '', src).encode(); raw = C.create_string_buffer(text); b = Buffer(C.addressof(raw), len(text), 65001); args = (C.c_wchar_p * len(a))(*a); out = C.c_void_p()
        r = call(self.dxc, 3, C.cast(C.byref(b), C.c_void_p), C.cast(args, C.c_void_p), C.c_uint32(len(a)), self.files, C.cast(guid('58346CDA-DDE7-4497-9461-6F87AF5E0659'), C.c_void_p), C.cast(C.byref(out), C.c_void_p))
        if r: return f'the compiler gave up: {r & 0xffffffff:x}'
        state = C.c_int32(); call(out, 3, C.cast(C.byref(state), C.c_void_p)); said = C.c_void_p(); call(out, 5, C.cast(C.byref(said), C.c_void_p))
        words = C.string_at(call(said, 3, result=C.c_void_p) or 0, call(said, 4, result=C.c_size_t)).decode(errors='replace') if said.value and call(said, 4, result=C.c_size_t) else ''
        return (words or 'failed') if state.value else ''

if __name__ == '__main__':
    if len(sys.argv) < 2: sys.exit(__doc__)
    dxc = Compiler(os.path.abspath(sys.argv[1])); good = bad = 0
    for f in sys.argv[2:] or SPACE:
        for name, src in passes(f):
            for defs in ((), LIT, LIT[:1] + PHONE) if name in ('Forward', 'Main') else ((),):
                for stage in ('vert', 'frag'):
                    e = dxc(src, stage, defs)
                    if e: bad += 1; print('FAIL', f, name, stage, *defs[-1:], '\n' + '\n'.join(e.splitlines()[:8]))
                    else: good += 1
    print(good, 'compile,', bad, 'do not'); sys.exit(bad > 0)
