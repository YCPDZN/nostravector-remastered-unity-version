import sys
ROOT='/home/claude/nostravector-remastered-unity-version/'
S='Assets/Nostravector/Scripts/'
def ed(f,*pairs):
    p=ROOT+(f if f.startswith('Assets') or f.startswith('Tools') else S+f)
    b=open(p,'rb').read().decode('utf-8-sig' if open(p,'rb').read(3)==b'\xef\xbb\xbf' else 'utf-8'); bom=open(p,'rb').read(3)==b'\xef\xbb\xbf'
    crlf='\r\n' in b; t=b.replace('\r\n','\n')
    for old,new in pairs:
        n=t.count(old)
        assert n==1,(f,n,old[:90])
        t=t.replace(old,new)
    if crlf: t=t.replace('\n','\r\n')
    open(p,'wb').write((b'\xef\xbb\xbf' if bom else b'')+t.encode('utf-8'))
    print('ok',f,len(pairs))
