#!/usr/bin/env python3
"""Makes Resources/Menu/Blood.uss: the interface of Chapter IV after the ambush, and of Chapter V if the player wants it.

Every rule of the other stylesheets that has a cold colour in it comes back here with the same colour in blood red, behind the class
"blood", which Core/Era.cs puts on the root of every screen. Gold, green and orange still mean what they always do, so they stay.
Run it again after a change to any of them: python3 Tools/blood.py
"""
import colorsys, os, re

UI = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets", "Nostravector", "UI")
OUT = os.path.join(UI, "..", "Resources", "Menu", "Blood.uss")
SHEETS = ["MainMenu", "Prologue", "Station", "Frontier", "Craft", "Phone", "Space", "Touch"]
COLOUR = re.compile(r"rgba?\([^)]*\)|#[0-9a-fA-F]{6}\b|var\(--(\w+)\)")
# In a photograph, a flag or a shadow a colour is not the interface's own.
SKIP = ("imperarch", "is-nightmare", "is-alone", "vile", "nightmare")


def parse(c, names):
    if c.startswith("var("):
        c = names.get(c[6:-1], "")
    if c.startswith("#"):
        return int(c[1:3], 16), int(c[3:5], 16), int(c[5:7], 16), 1.0
    if not c.startswith("rgb"):
        return None
    v = [float(x) for x in c[c.index("(") + 1:-1].split(",")]
    return v[0], v[1], v[2], v[3] if len(v) > 3 else 1.0


# From black over blood to a pale rose, around the red of the browser game (#ff5a4e): brightness, and what becomes of it
RAMP = [(0.0, (0, 0, 0)), (0.05, (9, 1, 3)), (0.12, (28, 5, 6)), (0.25, (66, 14, 14)), (0.45, (124, 42, 38)), (0.62, (172, 74, 67)), (0.80, (240, 86, 74)), (0.88, (255, 92, 80)), (0.93, (255, 132, 120)), (1.0, (255, 214, 206))]


def red(r, g, b):
    h, s, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
    h *= 360
    if v > 0.16 and s > 0.16 and (h < 170 or h > 280):
        return None                                                     # gold, green, orange, and what is red already
    if v > 0.45 and s > 0.30:
        return round(255 * min(1, v * 1.02)), round(59 * v), round(47 * v)  # the signal colour: the brightest red there is
    for (a, x), (c, y) in zip(RAMP, RAMP[1:]):
        if v <= c:
            k = (v - a) / (c - a)
            return tuple(round(p + (q - p) * k) for p, q in zip(x, y))
    return RAMP[-1][1]


def rules(text):
    text = re.sub(r"/\*.*?\*/", "", text, flags=re.S)
    for m in re.finditer(r"([^{}]+)\{([^{}]*)\}", text):
        yield " ".join(m.group(1).split()), m.group(2)


def under(selector):
    selector = selector.strip()
    # The phone's class sits on the same element
    return ".blood" + selector if selector.startswith(".touch") else ".blood " + selector


def main():
    texts = {n: open(os.path.join(UI, n + ".uss"), encoding="utf-8").read() for n in SHEETS}
    names = dict(re.findall(r"--(\w+):\s*(rgb[^;]+);", texts["MainMenu"]))
    out = ["/* Made by Tools/blood.py out of the other stylesheets. Change those, and run it again. */", ""]
    count = 0
    for name in SHEETS:
        made = []
        for selector, body in rules(texts[name]):
            if selector.startswith((":root", "@")) or any(s in selector for s in SKIP):
                continue
            kept = []
            for line in body.split(";"):
                if ":" not in line:
                    continue
                prop, value = (x.strip() for x in line.split(":", 1))
                if prop.startswith("--") and "color" not in prop:
                    continue
                changed = False

                def swap(m):
                    nonlocal changed
                    c = parse(m.group(0), names)
                    if c is None:
                        return m.group(0)
                    new = red(*c[:3])
                    if new is None:
                        return "rgba(%d, %d, %d, %g)" % c
                    changed = changed or tuple(round(x) for x in c[:3]) != new
                    return "rgba(%d, %d, %d, %g)" % (*new, c[3]) if c[3] < 1 else "rgb(%d, %d, %d)" % new

                value = COLOUR.sub(swap, value)
                if changed:
                    kept.append("    %s: %s;" % (prop, value))
            if kept:
                made.append(",\n".join(under(s) for s in selector.split(",")) + " {\n" + "\n".join(kept) + "\n}\n")
                count += 1
        if made:
            out += ["/* ---------- %s.uss */" % name] + made
    # The name of the game is a white picture; it only needs a tint.
    out += ["/* ---------- pictures */", ".blood .brand__wordmark {\n    -unity-background-image-tint-color: rgb(255, 96, 82);\n}\n"]
    with open(OUT, "w", encoding="utf-8") as f:
        f.write("\n".join(out))
    print(count, "rules")


if __name__ == "__main__":
    main()
