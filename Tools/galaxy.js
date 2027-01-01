#!/usr/bin/env node
// Takes the Milky Way and six galaxies behind the event horizon of Sagittarius A* out of the browser game, so that both games have the same stars: node Tools/galaxy.js <folder of the browser game>
// It runs the browser game's own code for its systems, weather and temperatures, and writes down what comes out. Run it again whenever
// the galaxy over there changes.
'use strict';
const fs = require('fs'), path = require('path'), vm = require('vm');

const from = process.argv[2], to = path.join(__dirname, '../Assets/Nostravector/Resources/Galaxy/MilkyWay.json');
if (!from) { console.error('Where is the browser game? node Tools/galaxy.js <its folder>'); process.exit(1); }
const page = fs.readFileSync(path.join(from, 'index.html'), 'utf8');

function cut(start, end) { // from the line that begins with the one to the line that begins with the other
  const a = page.indexOf('\n' + start), b = a < 0 ? -1 : page.indexOf('\n' + end, a + 1);
  if (b < 0) throw new Error(`The browser game has changed: cannot find "${start}" up to "${end}"`);
  return page.slice(a, b);
}
class Color { // as much of three.js as the weather asks for
  constructor(c) { this.c = c; } getHexString() { return ''; } clone() { return new Color(this.c); } multiplyScalar() { return this; }
}
const world = vm.createContext({ THREE: { Color }, wanderer: null });
vm.runInContext([
  cut('const clamp =', 'const ').split('\n').slice(0, 2).join('\n'),
  'const EARTH_GS = 14;',
  cut('const SOL = [', 'const ALL_BODIES ='),
  cut('const STORMS = {', 'const wxTag'),
  cut('const TEMP_SOL = {', 'const fmtTemp'),
  'globalThis.out = { SYSTEMS, planetWx, planetTemp };'
].join('\n'), world);
const { SYSTEMS, planetWx, planetTemp } = world.out;

// ------------------------------------------------------------ in the words of this game

const byte = v => Math.round(Math.min(1, Math.max(0, v)) * 255).toString(16).padStart(2, '0');
function hex(c) {
  if (!c) return undefined;
  const h = /^hsl\((-?\d+),(\d+)%,(\d+)%\)$/.exec(c);
  if (!h) { if (!/^#[0-9a-f]{6}$/i.test(c)) throw new Error('Unknown colour ' + c); return c.toLowerCase(); }
  const s = h[2] / 100, l = h[3] / 100, a = s * Math.min(l, 1 - l), f = n => { const k = (n + h[1] / 30) % 12; return l - a * Math.max(-1, Math.min(k - 3, 9 - k, 1)); };
  return '#' + byte(f(0)) + byte(f(8)) + byte(f(4));
}
const third = o => o.fac3 || o.faction;
function flags(o) { // who holds it in the first three chapters, in Chapter IV and in Chapter V, where that is not the same
  const three = third(o), four = o.fac4 || three, five = o.fac5 || four;
  return { faction: three, faction4: four !== three ? four : undefined, faction5: five !== four ? five : undefined };
}
function planet(P) {
  const W = planetWx(P), T = planetTemp(P), c = P.c || {};
  return {
    id: P.id, name: P.name, kind: P.kind, sort: P.gtype, parent: P.parent, minor: P.minor || undefined, dwarf: P.dwarf || undefined, ...flags(P),
    type: W.type, weather: W.wx, storm: W.storm ? W.storm.k : undefined, power: W.storm ? +W.storm.power.toFixed(3) : undefined, paradise: W.paradise || undefined, faux: W.faux || undefined,
    day: T ? T[0] : undefined, night: T ? T[1] : undefined, measured: T ? true : undefined,
    radius: +P.r.toFixed(2), orbit: P.orbit, angle: +P.ang.toFixed(4), seed: P.seed, land: P.landBias !== undefined ? +P.landBias.toFixed(4) : undefined,
    sand: hex(c.sand), low: hex(c.low), mid: hex(c.mid), forest: hex(c.forest), rock: hex(c.rock), snow: hex(c.snow), line: hex(c.line),
    sea: hex(P.sea), seaGlow: P.seaGlow || undefined, seaHeight: P.seaH !== undefined ? +P.seaH.toFixed(2) : undefined, atmosphere: hex(P.atmo), clouds: hex(P.clouds), cloudCover: P.cloudCover !== undefined ? +P.cloudCover.toFixed(3) : undefined,
    skyHigh: P.sky && hex(P.sky[0]), skyLow: P.sky && hex(P.sky[1]), fog: hex(P.fog),
    bands: P.bands && P.bands.map(hex), rings: P.rings || undefined, spot: P.spot || undefined, squash: P.squash ? P.squash.map(v => +v.toFixed(2)) : undefined
  };
}
// C is where a galaxy lies on the map of the browser game: here each has a map of its own, with its heart in the middle
const written = (from, C) => from.map(S => {
  const three = S.desc3 || S.desc, four = S.desc4 || three, five = S.desc5 || four;
  return {
    id: S.id, name: S.name, charted: S.gen ? undefined : true, x: +(S.map.x - C.x).toFixed(3), y: +(S.map.y - C.y).toFixed(3), home: S.home, ...flags(S),
    about: three, about4: four !== three ? four : undefined, about5: five !== four ? five : undefined,
    star: S.star.name, starType: S.star.type, hole: S.star.kind === 'hole' || undefined, starRadius: S.star.r, colour: hex(S.star.col), light: hex(S.star.light),
    disc: S.galaxy && S.star.kind === 'hole' ? '#' + /(\d+),(\d+),(\d+)/.exec(S.star.glow[1]).slice(1).map(v => (+v).toString(16).padStart(2, '0')).join('') : undefined,
    worlds: S.bodies.map(planet)
  };
});
const systems = written(SYSTEMS.filter(S => !S.galaxy), { x: 0, y: 0 });

// Where this game differs, in the user's words: the Catharsis rule from Ulmira I, and the Grek from Archiostal once Carax is lost
const at = (s, w) => systems.find(S => S.id === s).worlds.find(W => W.id === w);
const sgra = systems.find(S => S.id === 'sgra');
Object.assign(at('sgra', 'carax'), { faction4: 'The Catharsis · taken from the Grek', faction5: 'Former Catharsis space · taken at the siege of Carax' });
sgra.about4 = 'The black hole at the heart of the galaxy. Carax circles it, and Carax is the Catharsis’s now: they broke free of the Grek Empire and took it, with every Grek world but Malana. They rule from Ulmira I.';
Object.assign(at('g28', 'g28-1'), { faction: 'The Catharsis · puppet of the Grek Empire · their capital', faction4: 'The Catharsis · the capital' });
at('malana', 'archiostal').faction4 = 'The Grek Empire · the capital, led by Archamus and Am-Grek';

fs.mkdirSync(path.dirname(to), { recursive: true });
fs.writeFileSync(to, '{"systems":[\n' + systems.map(S => JSON.stringify(S)).join(',\n') + '\n]}\n');
const save = (name, all) => { fs.writeFileSync(path.join(path.dirname(to), name + '.json'), '{"systems":[\n' + all.map(S => JSON.stringify(S)).join(',\n') + '\n]}\n'); console.log(`${name}: ${all.length} systems, ${all.reduce((n, S) => n + S.worlds.length, 0)} worlds and moons, ${Math.max(...all.map(S => Math.hypot(S.x, S.y))).toFixed(2)} across`); };
for (const [name, galaxy, core] of [['Andromeda', 'Andromeda Galaxy', 'm31'], ['LargeCloud', 'Large Magellanic Cloud', 'lmc'], ['SmallCloud', 'Small Magellanic Cloud', 'smc'], ['Triangulum', 'Triangulum Galaxy', 'tri'], ['Chimaera', 'Chimaera Galaxy', 'chi'], ['Cyrannus', 'Cyrannus Galaxy', 'cyr']])
  save(name, written(SYSTEMS.filter(S => S.galaxy === galaxy), SYSTEMS.find(S => S.id === core).map));
console.log(`${systems.length} systems, ${systems.reduce((n, S) => n + S.worlds.length, 0)} worlds and moons -> ${path.relative(process.cwd(), to)}`);
