// What the villain's good ending says in the browser game, as JSON. crown.py reads it: node crown.js <index.html>
const fs = require('fs'), html = fs.readFileSync(process.argv[2], 'utf8');
function block(start, open, close) { // from a declaration to the bracket that ends it; brackets in strings do not count
  const i = html.indexOf(start), j = html.indexOf(open, i + start.length - 1); let depth = 0, quote = null;
  for (let k = j; k < html.length; k++) {
    const c = html[k];
    if (quote) { if (c === '\\') k++; else if (c === quote) quote = null; continue; }
    if (c === '/' && html[k + 1] === '/') { k = html.indexOf('\n', k); continue; }
    if (c === "'" || c === '"' || c === '`') { quote = c; continue; }
    if (c === open) depth++; else if (c === close && --depth === 0) return html.slice(j, k + 1);
  }
}
const no = () => ({}), leadSpec = no, leadTag = () => no, leadTimpur = no, hzRig = no, amgRig = no, p2Dress = no, armRig = no, leadArchamusU = no, glbRig = no, GV_NAME = new Proxy({}, { get: () => ['', ''] });
const gvBossSpec = (k, lead, X) => Object.assign({ k }, X);
const HAKZ_WHO = 'HAK, PRINCE OF ZARK';
const HAKZ_LINES = eval('(' + block('const HAKZ_LINES =', '{', '}') + ')'), HAKZ_TAUNTS = eval(block('const HAKZ_TAUNTS =', '[', ']')), HAS_LINES = eval(block('const HAS_LINES =', '[', ']'));
const BST_BOSS = eval('(' + block('const BST_BOSS =', '{', '}') + ')');
const GV_P2 = eval('(' + block('const GV_P2 =', '{', '}') + ')');
const GV_FEAR = eval('(' + block('const GV_FEAR =', '{', '}') + ')'), LAST = eval('(' + block('const GV_LAST_LINES =', '{', '}') + ')'), REPLY = eval('(' + block('const GV_REPLY =', '{', '}') + ')');
const out = {};
for (const k of ['hak', 'dar', 'arch', 'tim', 'vis', 'amg']) {
  const b = k === 'hak' ? BST_BOSS.hak() : BST_BOSS['gv' + k](), p = GV_P2[k];
  out[k] = { fear: GV_FEAR[k] || null, last: LAST[k], reply: REPLY[k], lines: b.lines, taunts: b.taunts, two: { who2: p.who2, full: p.full, title: p.title, up: p.up, ghosts: p.ghosts, c1: p.c1, c2: p.c2, evil: p.evil, names: p.names, lines: p.lines, fight: p.fight, taunts: p.taunts, her: p.he } };
}
console.log(JSON.stringify(out));
