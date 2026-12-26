import re,sys,subprocess,os,hashlib
W='/home/claude/w/gl/';SH='/home/claude/nostravector-remastered-unity-version/Assets/Nostravector/Shaders/'
ENV=dict(os.environ,LD_LIBRARY_PATH=W+'lib')
def passes(f):
    s=open(SH+f).read();inc=''
    m=re.search(r'HLSLINCLUDE(.*?)ENDHLSL',s,re.S)
    if m:inc=m.group(1);s=s[:m.start()]+s[m.end():]
    out=[]
    for m in re.finditer(r'HLSLPROGRAM(.*?)ENDHLSL',s,re.S):
        n=re.findall(r'"LightMode"\s*=\s*"(\w+)"',s[:m.start()]);nm=re.findall(r'Name\s+"(\w+)"',s[:m.start()])
        out.append((nm[-1] if nm else 'Main',inc+m.group(1)))
    return out
def dxc(src,stage,spv,defs=(),api='VULKAN',out=None):
    p=re.sub(r'#pragma .*','',src);t=W+f'out/{hashlib.md5((p+str(defs)+api).encode()).hexdigest()[:10]}';open(t+'.hlsl','w').write(p)
    a=[W+'bin/dxc','-HV','2018','-T',('vs' if stage=='vert' else 'ps')+'_6_2','-E',stage,'-I',W+'inc','-I',SH,'-D','SHADER_API_'+api,'-D','UNITY_VERSION=60000006','-D','UNITY_COMPILER_HLSL','-D','UNITY_COMPILER_DXC','-D','SHADER_TARGET=45','-D','UNITY_REVERSED_Z=1' ,'-D','SHADER_STAGE_'+('VERTEX' if stage=='vert' else 'FRAGMENT')+'=1','-Wno-everything' ,'-Zpr' if 0 else '-Zpc']
    a=[x for x in a if x!='UNITY_REVERSED_Z=1'] if 0 else a
    if spv:a+=['-spirv','-fspv-target-env=vulkan1.1','-fvk-use-gl-layout','-fvk-auto-shift-bindings' ,'-fvk-bind-globals','200','0','-auto-binding-space','0']
    for d in defs:a+=['-D',d]
    a+=['-Fo',out or t+'.'+stage,t+'.hlsl']
    r=subprocess.run(a,capture_output=True,text=True,env=ENV);return r.returncode,r.stderr,out or t+'.'+stage
if __name__=='__main__':
    bad=0
    for f in sys.argv[1:]:
        for n,src in passes(f):
            for v in ((),('_MAIN_LIGHT_SHADOWS_CASCADE=1','_SHADOWS_SOFT=1','_ADDITIONAL_LIGHTS=1','_CLUSTER_LIGHT_LOOP=1','_REFLECTION_PROBE_ATLAS=1','_SCREEN_SPACE_OCCLUSION=1')):
                for st in('vert','frag'):
                    c,e,o=dxc(src,st,False,v,'D3D11');bad+=c!=0;print(f,n,st,'ok' if not c else 'FAIL',len(v));
                    if c:print('\n'.join(e.splitlines()[:14]))
    print('bad',bad)
