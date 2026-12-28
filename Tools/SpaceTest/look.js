// Draws what Look3.cs wrote down, with the shaders look.py translated. node look.js <repository> <work folder> <pictures> <scene> ...
const fs = require('fs'), http = require('http'), path = require('path'), { chromium } = require('playwright');
const [home, work, to, ...scenes] = process.argv.slice(2), res = home + '/Assets/Nostravector/Resources/', art = home + '/Assets/Nostravector/Art/Prologue/';
const W = +(process.env.WIDE || 1280), H = Math.round(W * 9 / 16);
// A guid stands for a file next to a .meta that has it
const guids = {};
for (const dir of ['Space', 'Planet', 'Nightmare', 'Menu'].map(d => res + d).concat(art)) for (const f of fs.existsSync(dir) ? fs.readdirSync(dir) : []) if (/\.(png|jpg)\.meta$/.test(f)) guids[/guid: (\w+)/.exec(fs.readFileSync(path.join(dir, f), 'utf8'))[1]] = path.join(dir, f.slice(0, -5));
const picture = n => n === '@day' ? art + 'Earth_Day.jpg' : n === '@detail' ? art + 'Earth_Detail.jpg' : n.startsWith('guid:') ? guids[n.slice(5)] : ['.png', '.jpg'].map(e => res + n.slice(5) + e).find(fs.existsSync);

const server = http.createServer((q, r) => {
    const u = decodeURIComponent(q.url.slice(1));
    if (!u) { r.setHeader('content-type', 'text/html'); return r.end('<canvas></canvas>'); }
    const f = u.startsWith('work/') ? path.join(work, path.basename(u)) : picture(u.slice(4));
    if (!f || !fs.existsSync(f)) { r.statusCode = 404; return r.end(); }
    fs.createReadStream(f).pipe(r);
});

async function draw({ scene, W, H }) {
    const S = await (await fetch('work/' + scene + '.json')).json(), B = await (await fetch('work/' + scene + '.bin')).arrayBuffer(), code = await (await fetch('work/shaders.json')).json();
    const canvas = document.querySelector('canvas'); canvas.width = W; canvas.height = H;
    const gl = canvas.getContext('webgl2', { preserveDrawingBuffer: true, antialias: false });
    if (!gl.getExtension('EXT_color_buffer_float')) return 'no float targets';
    gl.getExtension('OES_texture_float_linear');
    const said = [];
    function program(v, f, name) {
        const p = gl.createProgram();
        for (const [t, s] of [[gl.VERTEX_SHADER, v], [gl.FRAGMENT_SHADER, f]]) { const o = gl.createShader(t); gl.shaderSource(o, s); gl.compileShader(o); if (!gl.getShaderParameter(o, gl.COMPILE_STATUS)) said.push(name + ': ' + gl.getShaderInfoLog(o).slice(0, 400)); gl.attachShader(p, o); }
        gl.linkProgram(p); if (!gl.getProgramParameter(p, gl.LINK_STATUS)) said.push(name + ' link: ' + gl.getProgramInfoLog(p).slice(0, 400));
        return p;
    }
    // ---- everything a shader wants to know, by name
    const made = {};
    function shader(name) {
        if (made[name]) return made[name];
        const p = program(code[name].vert, code[name].frag, name), blocks = [], textures = [];
        for (let i = 0, n = gl.getProgramParameter(p, gl.ACTIVE_UNIFORM_BLOCKS) || 0; i < n; i++) {
            const ids = [...gl.getActiveUniformBlockParameter(p, i, gl.UNIFORM_BLOCK_ACTIVE_UNIFORM_INDICES)], offs = gl.getActiveUniforms(p, ids, gl.UNIFORM_OFFSET);
            gl.uniformBlockBinding(p, i, i);
            blocks.push({ size: gl.getActiveUniformBlockParameter(p, i, gl.UNIFORM_BLOCK_DATA_SIZE), buffer: gl.createBuffer(), at: ids.map((u, k) => [gl.getActiveUniform(p, u).name.replace(/^.*\./, '').replace('[0]', ''), offs[k]]) });
        }
        gl.useProgram(p);
        for (let i = 0; i < gl.getProgramParameter(p, gl.ACTIVE_UNIFORMS); i++) { const u = gl.getActiveUniform(p, i), m = /SPIRV_Cross_Combined(\w+?)sampler_/.exec(u.name); if (m) { textures.push([m[1].startsWith('scene') ? m[1] : '_' + m[1].replace(/^_/, ''), u.type]); gl.uniform1i(gl.getUniformLocation(p, u.name), textures.length - 1); } }
        const inputs = {}; for (let i = 0; i < gl.getProgramParameter(p, gl.ACTIVE_ATTRIBUTES); i++) { const a = gl.getActiveAttrib(p, i).name; inputs[a.slice(3)] = gl.getAttribLocation(p, a); }
        return made[name] = { p, blocks, textures, inputs };
    }
    // ---- pictures
    const got = {};
    const Linear = /BaseMap|Day|BaseColor/;
    async function texture(name, slot) {
        const key = name + (Linear.test(slot) ? '+' : ''); if (key in got) return got[key];
        const t = got[key] = gl.createTexture(), d = S.textures[name]; gl.bindTexture(gl.TEXTURE_2D, t);
        if (d) { if (d.kind === 'half') gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA16F, d.w, d.h, 0, gl.RGBA, gl.HALF_FLOAT, new Uint16Array(B, d.at, d.w * d.h * 4)); else gl.texImage2D(gl.TEXTURE_2D, 0, gl.SRGB8_ALPHA8, d.w, d.h, 0, gl.RGBA, gl.UNSIGNED_BYTE, new Uint8Array(B, d.at, d.w * d.h * 4)); }
        else {
            const r = await fetch('pic/' + encodeURIComponent(name)); if (!r.ok) { said.push('no picture ' + name); return got[key] = null; }
            const image = await createImageBitmap(await r.blob(), { imageOrientation: 'flipY', premultiplyAlpha: 'none', colorSpaceConversion: 'none' });
            gl.bindTexture(gl.TEXTURE_2D, t); gl.texImage2D(gl.TEXTURE_2D, 0, Linear.test(slot) ? gl.SRGB8_ALPHA8 : gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, image);
        }
        gl.generateMipmap(gl.TEXTURE_2D); gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR); gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_WRAP_T, slot === '_Relief' ? gl.CLAMP_TO_EDGE : gl.REPEAT);
        return t;
    }
    const white = gl.createTexture(); gl.bindTexture(gl.TEXTURE_2D, white); gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA8, 1, 1, 0, gl.RGBA, gl.UNSIGNED_BYTE, new Uint8Array([0, 128, 0, 255])); gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.NEAREST);
    const mirror = gl.createTexture(); gl.bindTexture(gl.TEXTURE_CUBE_MAP, mirror);
    if (S.cube) { for (let f = 0, n = S.cube.size; f < 6; f++) gl.texImage2D(gl.TEXTURE_CUBE_MAP_POSITIVE_X + f, 0, gl.RGBA16F, n, n, 0, gl.RGBA, gl.FLOAT, new Float32Array(B, S.cube.at + f * n * n * 16, n * n * 4)); gl.generateMipmap(gl.TEXTURE_CUBE_MAP); gl.texParameteri(gl.TEXTURE_CUBE_MAP, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR); }
    // ---- where the eye is
    const near = Math.max(S.near, 0.25), far = S.far, k = 1 / Math.tan(S.fov * Math.PI / 360), [r, u, a, e] = [S.right, S.up, S.ahead, S.eye], dot = (p, q) => p[0] * q[0] + p[1] * q[1] + p[2] * q[2];
    const look = [k * H / W * r[0], k * u[0], 0, a[0], k * H / W * r[1], k * u[1], 0, a[1], k * H / W * r[2], k * u[2], 0, a[2], -k * H / W * dot(r, e), -k * dot(u, e), 0, -dot(a, e)];
    for (let c = 0; c < 4; c++) look[c * 4 + 2] = look[c * 4 + 3] * (far + near) / (far - near) - (c === 3 ? 2 * far * near / (far - near) : 0);
    const back = m => { const [x, y, z] = [[m[0], m[1], m[2]], [m[4], m[5], m[6]], [m[8], m[9], m[10]]], cross = (p, q) => [p[1] * q[2] - p[2] * q[1], p[2] * q[0] - p[0] * q[2], p[0] * q[1] - p[1] * q[0]], A = cross(y, z), C = cross(z, x), D = cross(x, y), d = dot(x, A) || 1, t = [m[12], m[13], m[14]]; return [A[0] / d, C[0] / d, D[0] / d, 0, A[1] / d, C[1] / d, D[1] / d, 0, A[2] / d, C[2] / d, D[2] / d, 0, -dot(A, t) / d, -dot(C, t) / d, -dot(D, t) / d, 1]; };
    const lamps = S.lights.slice().sort((p, q) => Math.hypot(...p.at.map((v, i) => v - e[i])) - Math.hypot(...q.at.map((v, i) => v - e[i]))).slice(0, 16);
    const scene_ = { sceneView: look, _Time: [S.time / 20, S.time, S.time * 2, S.time * 3], sceneEye: [...e, 1], sceneSun: [...S.key.to, 0], sceneSunColour: [...S.key.c, 0], sceneAbove: [...S.ambient[0], 0], sceneAround: [...S.ambient[1], 0], sceneBelow: [...S.ambient[2], 0], sceneMany: [lamps.length, 0, 0, 0], lampAt: lamps.flatMap(l => [...l.at, l.range]), lampColour: lamps.flatMap(l => [...l.c, l.point ? 1 : 0]), ...S.globals };
    // ---- the picture, in light
    const hdr = (w, h, depth) => { const t = gl.createTexture(), f = gl.createFramebuffer(); gl.bindTexture(gl.TEXTURE_2D, t); gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA16F, w, h, 0, gl.RGBA, gl.FLOAT, null); for (const q of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T]) gl.texParameteri(gl.TEXTURE_2D, q, gl.CLAMP_TO_EDGE); gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR); gl.bindFramebuffer(gl.FRAMEBUFFER, f); gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, t, 0); return { t, f, w, h }; };
    const flat = hdr(W, H), many = gl.createFramebuffer(), colour = gl.createRenderbuffer(), depth = gl.createRenderbuffer(), samples = 4;
    gl.bindFramebuffer(gl.FRAMEBUFFER, many);
    gl.bindRenderbuffer(gl.RENDERBUFFER, colour); gl.renderbufferStorageMultisample(gl.RENDERBUFFER, samples, gl.RGBA16F, W, H); gl.framebufferRenderbuffer(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.RENDERBUFFER, colour);
    gl.bindRenderbuffer(gl.RENDERBUFFER, depth); gl.renderbufferStorageMultisample(gl.RENDERBUFFER, samples, gl.DEPTH_COMPONENT32F, W, H); gl.framebufferRenderbuffer(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.RENDERBUFFER, depth);
    if (gl.checkFramebufferStatus(gl.FRAMEBUFFER) !== gl.FRAMEBUFFER_COMPLETE) said.push('no picture to draw into');
    gl.viewport(0, 0, W, H); gl.clearColor(0, 0, 0, 1); gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT); gl.frontFace(gl.CW); gl.depthFunc(gl.LEQUAL);

    const kinds = { 'Space/Cave': 'cave', 'Space/WorldGround': 'ground', 'Space/WorldAir': 'air', 'Space/WorldGrowth': 'growth', 'Space/Star': 'star', 'Space/HullPlate': 'plate', 'Space/SpaceFire': 'fire', 'Nightmare/CyrannusSky': 'picture', 'Nightmare/BurningWorld': 'picture', 'Planet/GearLight': 'energy', 'Planet/Flame': 'energy', 'Space/Nostra': 'ship', 'Space/Plain': 'ship', 'Planet/Gear': 'gear', 'Menu/SplitWorld': 'split', 'Menu/EarthInHand': 'held', 'Menu/Nightmare': 'dread', 'Menu/QuietSky': 'hush' };
    const vertex = {}, sizes = { pos: 3, nrm: 3, c: 4, t: 4, uv: 4, u0: 4, u1: 4 };
    const data = gl.createBuffer(); gl.bindBuffer(gl.ARRAY_BUFFER, data); gl.bufferData(gl.ARRAY_BUFFER, B, gl.STATIC_DRAW);
    const index = S.meshes.map(m => { const b = gl.createBuffer(); gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, b); gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint32Array(B, m.i, m.count), gl.STATIC_DRAW); return b; });
    async function put(name, mesh, m, props) {
        const s = shader(name), g = S.meshes[mesh], all = { ...scene_, ...props, sceneModel: m, sceneBack: back(m) };
        gl.useProgram(s.p);
        s.blocks.forEach((b, i) => { const f = new Float32Array(b.size / 4); for (const [n, at] of b.at) { const v = all[n]; if (Array.isArray(v)) f.set(v.slice(0, f.length - at / 4), at / 4); } gl.bindBuffer(gl.UNIFORM_BUFFER, b.buffer); gl.bufferData(gl.UNIFORM_BUFFER, f, gl.DYNAMIC_DRAW); gl.bindBufferBase(gl.UNIFORM_BUFFER, i, b.buffer); });
        // All of them first: a picture that has yet to be loaded takes the place of whatever was bound
        const these = []; for (const [n, type] of s.textures) these.push(type === gl.SAMPLER_CUBE ? mirror : typeof props[n] === 'string' ? await texture(props[n], n) || white : white);
        for (let i = 0; i < s.textures.length; i++) { const [, type] = s.textures[i], t = these[i]; gl.activeTexture(gl.TEXTURE0 + i); gl.bindTexture(type === gl.SAMPLER_CUBE ? gl.TEXTURE_CUBE_MAP : gl.TEXTURE_2D, t); }
        gl.bindBuffer(gl.ARRAY_BUFFER, data);
        for (let i = 0; i < 8; i++) gl.disableVertexAttribArray(i);
        const from = { pos: 'pos', n: 'nrm', c: 'c', t: 't', uv: 'uv', land: 'u0', lit: 'u0', more: name === 'growth' ? 'u0' : 'u1' };
        for (const [n, at] of Object.entries(s.inputs)) { const w = from[n]; if (at < 0) continue; if (!(w in g)) { gl.vertexAttrib4f(at, 0, 0, 0, w === 'c' ? 0 : 1); continue; } gl.enableVertexAttribArray(at); if (w === 'c') gl.vertexAttribPointer(at, 4, gl.UNSIGNED_BYTE, true, 0, g[w]); else gl.vertexAttribPointer(at, sizes[w], gl.FLOAT, false, 0, g[w]); }
        gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, index[mesh]); gl.drawElements(gl.TRIANGLES, g.count, gl.UNSIGNED_INT, 0);
    }
    const state = (cull, write, blend) => { cull ? (gl.enable(gl.CULL_FACE), gl.cullFace(cull)) : gl.disable(gl.CULL_FACE); gl.depthMask(write); blend ? (gl.enable(gl.BLEND), gl.blendFunc(...blend)) : gl.disable(gl.BLEND); };
    // The sky: a ball around the eye
    const ball = S.draws.find(q => ['Star', 'Ground', 'Air'].includes(q.name));
    if (ball && S.sky) { gl.disable(gl.DEPTH_TEST); state(0, false); await put('sky', ball.mesh, [1000, 0, 0, 0, 0, 1000, 0, 0, 0, 0, 1000, 0, ...e, 1], S.sky); }
    gl.enable(gl.DEPTH_TEST);
    const away = q => { const g = S.meshes[q.mesh], v = new Float32Array(B, g.pos, 3), m = q.m, p = q.mat === 'Nightmare/CyrannusSky' ? [0, 1, 2].map(i => m[i] * v[0] + m[4 + i] * v[1] + m[8 + i] * v[2] + m[12 + i]) : [m[12], m[13], m[14]]; return Math.hypot(p[0] - e[0], p[1] - e[1], p[2] - e[2]); };
    const order = { dread: -5, hush: -5, ground: 1, star: 2, picture: 5, air: 6, fire: 8, energy: 8 };
    const list = S.draws.map(q => ({ q, kind: kinds[q.mat] || (said.push('unknown material ' + q.mat), 'gear'), far: away(q) })).sort((p, q) => (order[p.kind] || 0) - (order[q.kind] || 0) || ((order[p.kind] || 0) >= 5 ? q.far - p.far : p.far - q.far));
    const states = kind => { if (kind === 'dread' || kind === 'hush') state(0, false); else if (kind === 'air') state(gl.FRONT, false, [gl.ONE, gl.SRC_ALPHA]); else if (kind === 'fire') state(0, false, [gl.ONE, gl.ONE_MINUS_SRC_ALPHA]); else if (kind === 'energy' || kind === 'picture') state(0, false, [gl.ONE, gl.ONE]); else state(['growth', 'ship', 'gear', 'split'].includes(kind) ? 0 : gl.BACK, true); };
    for (const { q, kind } of list) {
        states(kind);
        await put(kind, q.mesh, q.m, q.props);
    }
    gl.bindFramebuffer(gl.READ_FRAMEBUFFER, many); gl.bindFramebuffer(gl.DRAW_FRAMEBUFFER, flat.f); gl.blitFramebuffer(0, 0, W, H, 0, 0, W, H, gl.COLOR_BUFFER_BIT, gl.NEAREST);
    // Numbers that are none: in the game the bloom makes black blotches of them
    const raw = new Float32Array(W * H * 4); gl.bindFramebuffer(gl.FRAMEBUFFER, flat.f); gl.readPixels(0, 0, W, H, gl.RGBA, gl.FLOAT, raw);
    const bad = []; for (let i = 0; i < W * H; i++) if (![0, 1, 2].every(k => Number.isFinite(raw[i * 4 + k]) && raw[i * 4 + k] >= -1e-3)) bad.push(i);
    if (bad.length) {
        said.push(bad.length + ' bad pixels, first ' + bad.slice(0, 3).map(i => `${i % W},${H - 1 - (i / W | 0)}: ${[...raw.slice(i * 4, i * 4 + 3)]}`).join('; '));
        const one = new Float32Array(4), x = bad[0] % W, y = bad[0] / W | 0; gl.bindFramebuffer(gl.FRAMEBUFFER, many); gl.viewport(0, 0, W, H); gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT); gl.enable(gl.DEPTH_TEST);
        for (const { q, kind } of list) {
            gl.bindFramebuffer(gl.FRAMEBUFFER, many); states(kind); await put(kind, q.mesh, q.m, q.props);
            gl.bindFramebuffer(gl.READ_FRAMEBUFFER, many); gl.bindFramebuffer(gl.DRAW_FRAMEBUFFER, flat.f); gl.blitFramebuffer(0, 0, W, H, 0, 0, W, H, gl.COLOR_BUFFER_BIT, gl.NEAREST);
            gl.bindFramebuffer(gl.FRAMEBUFFER, flat.f); gl.readPixels(x, y, 1, 1, gl.RGBA, gl.FLOAT, one);
            if (![0, 1, 2].every(k => Number.isFinite(one[k]) && one[k] >= -1e-3)) said.push(`it is there once ${q.name} (${q.mat}) is drawn`);
        }
    }
    // ---- the eye: bloom, exposure, contrast, ACES
    gl.disable(gl.DEPTH_TEST); gl.disable(gl.CULL_FACE); gl.disable(gl.BLEND); for (let i = 0; i < 8; i++) gl.disableVertexAttribArray(i);
    const quad = '#version 300 es\nout vec2 uv; void main() { uv = vec2((gl_VertexID << 1) & 2, gl_VertexID & 2); gl_Position = vec4(uv * 2.0 - 1.0, 0.0, 1.0); }', head = '#version 300 es\nprecision highp float; in vec2 uv; out vec4 o; uniform sampler2D a, b; uniform vec2 px; ';
    const first = program(quad, head + 'void main() { vec3 c = clamp(texture(a, uv).rgb, 0.0, 65000.0); float m = max(c.r, max(c.g, c.b)), t = 0.95, k = t * 0.5, s = clamp(m - t + k, 0.0, 2.0 * k); s = s * s / (4.0 * k + 1e-4); o = vec4(c * max(m - t, s) / max(m, 1e-4), 1.0); }', 'first');
    const down = program(quad, head + 'void main() { vec3 c = vec3(0.0); float w = 0.0; for (int x = -2; x <= 2; x++) for (int y = -2; y <= 2; y++) { float k = exp(-float(x * x + y * y) * 0.35); c += texture(a, uv + vec2(x, y) * px).rgb * k; w += k; } o = vec4(c / w, 1.0); }', 'down');
    const up = program(quad, head + 'void main() { o = vec4(mix(texture(a, uv).rgb, texture(b, uv).rgb, mix(0.05, 0.95, 0.74)), 1.0); }', 'up');
    const last = program(quad, head + `
        const mat3 AP1 = mat3(0.613097, 0.070194, 0.020616, 0.339523, 0.916354, 0.109570, 0.047379, 0.013452, 0.869815), BACK = mat3(1.704859, -0.130078, -0.023964, -0.621715, 1.140734, -0.128975, -0.083299, -0.010560, 1.153013);
        vec3 cc(vec3 x) { return (log2(max(x, 1e-5)) + 9.72) / 17.52; } vec3 un(vec3 x) { return exp2(x * 17.52 - 9.72); }
        void main() {
            vec3 c = texture(a, uv).rgb + texture(b, uv).rgb * 0.85 * vec3(0.95, 0.985, 1.05);
            vec2 d = abs(uv - 0.5) * 0.27 * 3.0; d = pow(clamp(d, 0.0, 1.0), vec2(1.0)); c *= pow(clamp(1.0 - dot(d, d), 0.0, 1.0), 2.5);
            c *= exp2(0.35); c = AP1 * max(c, 0.0); c = un((cc(c) - 0.4135884) * 1.12 + 0.4135884);
            float l = dot(c, vec3(0.2722287, 0.6740818, 0.0536895)); c = max(l + (c - l) * 1.10, 0.0);
            c = max(mix(vec3(dot(c, vec3(0.2722287, 0.6740818, 0.0536895))), c, 0.96), 0.0);
            c = c * (278.5085 * c + 10.7772) / (c * (293.6045 * c + 88.7122) + 80.6889);
            c = mix(vec3(dot(c, vec3(0.2722287, 0.6740818, 0.0536895))), c, 0.93);
            c = clamp(BACK * c, 0.0, 1.0); o = vec4(mix(c * 12.92, 1.055 * pow(c, vec3(1.0 / 2.4)) - 0.055, step(0.0031308, c)), 1.0); }`, 'last');
    const pass = (p, into, a, b) => { gl.bindFramebuffer(gl.FRAMEBUFFER, into ? into.f : null); gl.viewport(0, 0, into ? into.w : W, into ? into.h : H); gl.useProgram(p); [a, b].forEach((t, i) => { if (!t) return; gl.activeTexture(gl.TEXTURE0 + i); gl.bindTexture(gl.TEXTURE_2D, t.t); gl.uniform1i(gl.getUniformLocation(p, 'ab'[i]), i); }); gl.uniform2f(gl.getUniformLocation(p, 'px'), 1 / a.w, 1 / a.h); gl.drawArrays(gl.TRIANGLES, 0, 3); };
    const steps = []; let w = W >> 1, h = H >> 1; for (let i = 0; i < 7 && h > 3; i++, w >>= 1, h >>= 1) steps.push(hdr(w, h));
    const bright = hdr(W, H); pass(first, bright, flat); steps.forEach((s, i) => pass(down, s, i ? steps[i - 1] : bright));
    let sum = steps[steps.length - 1]; for (let i = steps.length - 2; i >= 0; i--) { const n = hdr(steps[i].w, steps[i].h); pass(up, n, steps[i], sum); sum = n; }
    pass(last, null, flat, sum);
    const mean = new Uint8Array(W * H * 4); gl.readPixels(0, 0, W, H, gl.RGBA, gl.UNSIGNED_BYTE, mean); let light = 0; for (let i = 0; i < mean.length; i += 4) light += mean[i] + mean[i + 1] + mean[i + 2];
    const err = gl.getError(); if (err) said.push('gl error ' + err);
    return `${scene}: brightness ${(light / (W * H * 3)).toFixed(0)} of 255  ${[...new Set(said)].join(' | ')}`;
}

(async () => {
    await new Promise(r => server.listen(0, '127.0.0.1', r));
    const browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
    for (const scene of scenes) {
        const page = await browser.newPage({ viewport: { width: W, height: H } }); page.setDefaultTimeout(240000);
        page.on('console', m => m.type() === 'error' && console.log(m.text().slice(0, 300)));
        await page.goto(`http://127.0.0.1:${server.address().port}/`);
        console.log(await page.evaluate(draw, { scene, W, H }));
        const png = await page.evaluate(() => document.querySelector('canvas').toDataURL('image/png')); fs.writeFileSync(`${to}/${scene}.png`, Buffer.from(png.split(',')[1], 'base64'));
        await page.close();
    }
    await browser.close(); server.close();
})();
