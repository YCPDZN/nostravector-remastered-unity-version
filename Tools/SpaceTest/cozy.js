// Draws what "sim3.dll cozy <folder>" wrote down: node cozy.js <folder> <folder of three, from npm> <view> ...
// The shapes, colours and lanterns are the game's. Ground, sky, sun and trees are only there for the picture, and the light is three.js, not Unity.
const fs = require('fs'), http = require('http'), path = require('path'), { chromium } = require('playwright');
const [dir, three, ...views] = process.argv.slice(2), W = +(process.env.WIDE || 1280), H = Math.round(W * 9 / 16);
// eye, what it looks at, field of view, exposure, how much of the day is left
const VIEWS = {
    'house-out': ['house', [-8.2, 4.7, -18.5], [4.9, 2.5, -1], 50, 1.05, 'day'], 'cozy-out': ['cozy', [-9.5, 7.4, -27], [4, 2.1, -6.5], 50, 1.25, 'dusk'],
    'cozy-in': ['cozy', [7.35, 1.75, -0.35], [3.3, 0.95, 6], 62, 1.3, 'in'], 'cozy-room': ['cozy', [-1.1, 1.95, -1.1], [5.2, 0.8, 5], 66, 1.3, 'in'], 'cozy-side': ['cozy', [23.5, 6, -19], [8.5, 1.8, -2], 50, 1.25, 'dusk'], 'cozy-garden': ['cozy', [2.2, 1.7, -25.2], [3.1, 2.7, -8], 58, 1.25, 'dusk']
};
const server = http.createServer((q, r) => {
    const u = decodeURIComponent(q.url.split('?')[0].slice(1));
    if (!u) { r.setHeader('content-type', 'text/html'); return r.end('<body style="margin:0"><script type="importmap">{"imports":{"three":"/three/build/three.module.js","three/addons/":"/three/examples/jsm/"}}</script>'); }
    const f = u.startsWith('three/') ? path.join(three, u.slice(6)) : path.join(dir, path.basename(u));
    if (!fs.existsSync(f)) { r.statusCode = 404; return r.end(); }
    if (f.endsWith('.js')) r.setHeader('content-type', 'text/javascript'); fs.createReadStream(f).pipe(r);
});
async function draw({ view, W, H }) {
    const T = await import('three'), { EffectComposer } = await import('three/addons/postprocessing/EffectComposer.js'), { RenderPass } = await import('three/addons/postprocessing/RenderPass.js'),
        { GTAOPass } = await import('three/addons/postprocessing/GTAOPass.js'), { UnrealBloomPass } = await import('three/addons/postprocessing/UnrealBloomPass.js'), { OutputPass } = await import('three/addons/postprocessing/OutputPass.js');
    const [file, eye, to, fov, exposure, hour] = view, S = await (await fetch(file + '.json')).json(), B = await (await fetch(file + '.bin')).arrayBuffer();
    const R = new T.WebGLRenderer({ antialias: true, preserveDrawingBuffer: true }); R.setSize(W, H); document.body.append(R.domElement);
    R.shadowMap.enabled = true; R.shadowMap.type = T.PCFSoftShadowMap; R.toneMapping = T.AgXToneMapping; R.toneMappingExposure = exposure;
    const scene = new T.Scene(), dusk = hour !== 'day';
    const top = new T.Color(dusk ? 0x27406e : 0x3f78b8), low = new T.Color(dusk ? 0xf0a875 : 0xc4dcec), haze = new T.Color(dusk ? 0xb08a86 : 0xb4cfe0);
    scene.fog = new T.Fog(haze, 45, 190);
    scene.add(new T.Mesh(new T.SphereGeometry(400, 32, 24), new T.ShaderMaterial({ side: T.BackSide, depthWrite: false, fog: false, uniforms: { top: { value: top }, low: { value: low } }, vertexShader: 'varying vec3 d;void main(){d=position;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}',
        fragmentShader: 'varying vec3 d;uniform vec3 top,low;float h(vec2 p){return fract(sin(dot(p,vec2(127.1,311.7)))*43758.5);}float n(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);return mix(mix(h(i),h(i+vec2(1,0)),f.x),mix(h(i+vec2(0,1)),h(i+vec2(1,1)),f.x),f.y);}void main(){vec3 v=normalize(d);float y=max(v.y,0.);vec3 c=mix(low,top,pow(smoothstep(0.,.62,y),.6));vec2 q=v.xz/(v.y+.18)*1.6;float k=n(q)*.5+n(q*2.1)*.25+n(q*4.3)*.13+n(q*9.)*.07;c=mix(c,mix(low,vec3(1.),.35),smoothstep(.48,.78,k)*.6*smoothstep(.02,.2,y));gl_FragColor=vec4(c,1.);}' })));
    // The speckle of the game's NVLife shader, and its brightness
    const speck = m => { m.onBeforeCompile = s => { s.vertexShader = 'varying vec3 vAt;\n' + s.vertexShader.replace('#include <begin_vertex>', '#include <begin_vertex>\nvAt=position;'); s.fragmentShader = 'varying vec3 vAt;float h3(vec3 p){p=fract(p*.3183+.1);p*=17.;return fract(p.x*p.y*p.z*(p.x+p.y+p.z));}float n3(vec3 x){vec3 i=floor(x),f=fract(x);f=f*f*(3.-2.*f);return mix(mix(mix(h3(i),h3(i+vec3(1,0,0)),f.x),mix(h3(i+vec3(0,1,0)),h3(i+vec3(1,1,0)),f.x),f.y),mix(mix(h3(i+vec3(0,0,1)),h3(i+vec3(1,0,1)),f.x),mix(h3(i+vec3(0,1,1)),h3(i+vec3(1,1,1)),f.x),f.y),f.z);}\n' + s.fragmentShader.replace('#include <color_fragment>', '#include <color_fragment>\ndiffuseColor.rgb*=1.3*(.78+.44*n3(vAt*9.));'); }; return m; };
    for (const p of S.parts) {
        const g = new T.BufferGeometry(); let at = p.at; g.setAttribute('position', new T.BufferAttribute(new Float32Array(B, at, p.n * 3), 3)); at += p.n * 12; g.setAttribute('normal', new T.BufferAttribute(new Float32Array(B, at, p.n * 3), 3)); at += p.n * 12;
        const c = new Uint8Array(B, at, p.n * 4), f = new Float32Array(p.n * 3); for (let i = 0; i < p.n; i++) for (let k = 0; k < 3; k++) f[i * 3 + k] = Math.pow(c[i * 4 + k] / 255, 2.2); g.setAttribute('color', new T.BufferAttribute(f, 3)); at += p.n * 4; g.setIndex(new T.BufferAttribute(new Uint32Array(B, at, p.t), 1));
        const m = p.glow ? new T.MeshBasicMaterial({ color: new T.Color(...p.glow.map(x => Math.pow(x / 255, 2.2) * 2.6)), toneMapped: true }) : speck(new T.MeshStandardMaterial({ vertexColors: true, roughness: 0.88, side: T.DoubleSide }));
        const mesh = new T.Mesh(g, m); mesh.castShadow = mesh.receiveShadow = !p.glow; scene.add(mesh);
    }
    for (const q of S.glass) { const g = new T.BufferGeometry(); g.setAttribute('position', new T.BufferAttribute(new Float32Array(q), 3)); g.setIndex([0, 1, 2, 0, 2, 3]); g.computeVertexNormals(); scene.add(new T.Mesh(g, new T.MeshStandardMaterial({ color: 0xbfe0e6, transparent: true, opacity: 0.16, roughness: 0.08, side: T.DoubleSide, depthWrite: false }))); }
    // Ground, with blades of grass where nobody walks
    const high = (x, z) => { z = -z; const d = Math.max(0, -13 - x, x - 25, -24 - z, z - 11), s = Math.min(1, d / 30); return -0.1 + s * s * (3 - 2 * s) * (5 + 4 * Math.sin(x * .05 + 1) + 3 * Math.cos(z * .06)); };
    const land = new T.PlaneGeometry(420, 420, 260, 260).rotateX(-Math.PI / 2), P = land.attributes.position, C = new Float32Array(P.count * 3); let seed = 7; const rnd = () => (seed = (seed * 16807) % 2147483647) / 2147483647;
    for (let i = 0; i < P.count; i++) { P.setY(i, high(P.getX(i), P.getZ(i)) - 0.02); const v = .82 + .3 * rnd(); C.set([.075 * v, .125 * v, .035 * v], i * 3); } land.setAttribute('color', new T.BufferAttribute(C, 3)); land.computeVertexNormals();
    const ground = new T.Mesh(land, speck(new T.MeshStandardMaterial({ vertexColors: true, roughness: 1 }))); ground.receiveShadow = true; scene.add(ground);
    const laid = (x, z) => file === 'cozy' ? x > -1.7 && x < 16.7 && z > -4.8 && z < 7.7 || Math.abs(x - 3) < 1.05 && z < -4 && z > -21 || Math.hypot(x - 3, z + 12.5) < 4.6 || Math.hypot(x - 12.6, z + 14.4) < 3.2 || Math.hypot(x + 6.6, z + 12.6) < 1.1 || x > 10 && x < 17 && z > -8.5 && z < -4.8 : x > -1.7 && x < 16.7 && z > -4.8 && z < 7.7 || Math.abs(x - 3) < 1.6 && z < -4 && z > -19.7 || x > -4.7 && x < 10.7 && Math.abs(z + 12) < 1.6;
    const blade = new T.BufferGeometry(); blade.setAttribute('position', new T.BufferAttribute(new Float32Array([-.018, 0, 0, .018, 0, 0, .03, .17, .03, -.1, 0, .05, -.07, 0, .06, -.13, .13, .1, .08, 0, -.06, .11, 0, -.05, .13, .15, -.1]), 3)); blade.setAttribute('normal', new T.BufferAttribute(new Float32Array(Array(9).fill([0, 1, 0]).flat()), 3)); blade.setIndex([0, 1, 2, 0, 2, 1, 3, 4, 5, 3, 5, 4, 6, 7, 8, 6, 8, 7]);   // both sides, so that neither turns its light away
    const many = hour === 'in' ? 1000 : 150000, grass = new T.InstancedMesh(blade, new T.MeshStandardMaterial({ roughness: 1 }), many), M = new T.Matrix4(), Q = new T.Quaternion(), up = new T.Vector3(0, 1, 0); let put = 0;
    while (put < many) { const r = Math.pow(rnd(), 0.75), x = eye[0] + (rnd() - .5) * 90 * r, z = eye[2] - 4 + rnd() * 60 * r; if (laid(x, z)) { continue; } const s = .7 + rnd() * .9; M.compose(new T.Vector3(x, high(x, -z), -z), Q.setFromAxisAngle(up, rnd() * 6.28), new T.Vector3(s, s, s)); grass.setMatrixAt(put, M); const v = .7 + rnd() * .7; grass.setColorAt(put, new T.Color(.1 * v, .17 * v * (.9 + .2 * rnd()), .04 * v)); put++; }
    grass.receiveShadow = true; scene.add(grass);
    scene.add(new T.HemisphereLight(dusk ? 0x9fb2e0 : 0xcfe2f5, dusk ? 0x5a4a3c : 0x6a6a50, hour === 'in' ? 0.7 : dusk ? 1.05 : 1.5));
    const sun = new T.DirectionalLight(dusk ? 0xffa562 : 0xffedd0, dusk ? 2.3 : 3.6); sun.position.set(3 + (dusk ? -42 : -26), dusk ? 17 : 34, 5 + (dusk ? 20 : 30)); sun.target.position.set(3, 0, 5); scene.add(sun, sun.target);
    sun.castShadow = true; sun.shadow.mapSize.set(4096, 4096); Object.assign(sun.shadow.camera, { left: -34, right: 34, top: 30, bottom: -26, near: 1, far: 140 }); sun.shadow.bias = -0.001; sun.shadow.normalBias = 0.07; sun.shadow.radius = 2.5;
    // Lanterns: the nearest few throw shadows
    const at = new T.Vector3(eye[0], eye[1], -eye[2]), mid = new T.Vector3(to[0], to[1], -to[2]);
    S.lamps.map(l => ({ l, far: new T.Vector3(l[0], l[1], l[2]).distanceTo(mid) - l[6] * 2 })).sort((a, b) => a.far - b.far).forEach(({ l }, i) => { const p = new T.PointLight(new T.Color(...[3, 4, 5].map(k => (hour === 'in' ? 0.45 + 0.55 * l[k] : l[k]) ** 2.2)), l[6] * (hour === 'day' ? 3 : 7), l[7], 1.7); p.position.set(l[0], l[1], l[2]); if (i < (hour === 'in' ? 4 : 3)) { p.castShadow = true; p.shadow.mapSize.set(1024, 1024); p.shadow.bias = -0.002; p.shadow.normalBias = 0.02; p.shadow.camera.near = 0.15; p.shadow.radius = 3; } scene.add(p); });
    const cam = new T.PerspectiveCamera(fov, W / H, 0.08, 600); cam.position.copy(at); cam.lookAt(mid);
    const target = new T.WebGLRenderTarget(W, H, { type: T.HalfFloatType, samples: 4 }), co = new EffectComposer(R, target); co.addPass(new RenderPass(scene, cam));
    const ao = new GTAOPass(scene, cam, W, H); ao.updateGtaoMaterial({ radius: 0.5, distanceExponent: 1.2, thickness: 1, scale: 1.1, samples: 16 }); ao.blendIntensity = 0.9; co.addPass(ao);
    co.addPass(new UnrealBloomPass(new T.Vector2(W, H), hour === 'day' ? 0.12 : 0.3, 0.55, 1.0)); co.addPass(new OutputPass());
    co.render(); R.getContext().finish();
    const out = document.createElement('canvas'); out.width = W; out.height = H; const g2 = out.getContext('2d'); g2.filter = hour === 'in' ? 'contrast(1.18) saturate(1.08)' : 'contrast(1.2) saturate(1.2)'; g2.drawImage(R.domElement, 0, 0); return out.toDataURL('image/png');
}
server.listen(0, async () => {
    const url = 'http://localhost:' + server.address().port + '/', b = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
    try { await Promise.all(views.map(async v => { const p = await b.newPage({ viewport: { width: W, height: H } }); p.setDefaultTimeout(0); p.on('pageerror', e => console.log(v, String(e))); p.on('console', m => m.type() === 'error' && console.log(v, m.text().slice(0, 400))); await p.goto(url); const d = await p.evaluate(draw, { view: VIEWS[v], W, H }); fs.writeFileSync(path.join(dir, v + '.png'), Buffer.from(d.split(',')[1], 'base64')); console.log(v, 'drawn'); })); } finally { await b.close(); server.close(); }
});
