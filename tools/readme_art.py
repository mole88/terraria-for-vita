"""Draw the README pixel art (section icons and ground strips) as SVG. Standard library only."""

import argparse
from pathlib import Path
import random
import sys

OUT = Path(__file__).resolve().parents[1] / "docs" / "readme"
OUTLINE = "#2a2230"
COLORS = {
    "w": "#a8703f", "W": "#7a4a2a", "s": "#c3cad6", "S": "#8791a5", "d": "#5b6478",
    "g": "#7ccb4a", "G": "#4c9a3a", "y": "#f4cf57", "Y": "#c8922e", "r": "#e2554f",
    "R": "#a83240", "p": "#f7b0a4", "b": "#6fb7ea", "B": "#3c78c2", "c": "#f3e6c4",
    "C": "#cdb486", "k": "#2a2230", "x": "#ffffff",
}

# Each icon is 14x14. The outline is added around it.
ICONS = {
    "installation": """
...sssss......
..SSSSSSss....
......SSSswW..
........SwWSs.
.......wwWSSs.
......wwW.SSSs
.....wwW...SSs
....wwW....SSs
...wwW.....SSs
..wwW......SSs
.wwW........S.
wwW...........
wW............
..............""",
    "status": """
..............
..rrr....rrr..
.rrrrr..rrrrr.
rrpprrrrrrrrrR
rppprrrrrrrrrR
rpprrrrrrrrrrR
rrrrrrrrrrrrRR
.rrrrrrrrrrRR.
..rrrrrrrrRR..
...rrrrrrRR...
....rrrrRR....
.....rrRR.....
......RR......
..............""",
    "known-issues": """
..............
..............
.....gggg.....
...ggggggGG...
..gxxgggggGG..
..gxggggggGG..
.gggggggggGGG.
.ggkkgggkkGGG.
.ggkkgggkkGGG.
ggggggggggGGGG
gggggkkkggGGGG
gggggggggGGGGG
.GGGGGGGGGGGG.
..............""",
    "controls": """
..............
..............
..............
.dddddddddddd.
ddbbbbbbbbbbdd
dsbxbbbbbbbbrd
sssbbbbbyybbdd
dsbbbbbbyybbyd
ddbbggbbbbbbdd
dSggggggbbggSd
ddwwwwwwggwwdd
.dddddddddddd.
..............
..............""",
    "screenshots": """
..............
YyyyyyyyyyyyyY
ybbbbbbbbbbbby
ybbbbbbbbyybby
ybbxxbbbbyybby
ybxxxxbbbbbbby
ybbbbbbbbbGbby
ybbbbGbbbGGGby
ybbbGGGbGGGGGy
yggGGGGGGGgggy
yggggggggggggy
ywwwwwwwwwwwwy
YyyyyyyyyyyyyY
..............""",
    "files": """
..............
..............
..wwwwwwwwww..
.wwwwwwwwwwww.
ywwwwwwwwwwwwy
ywwwwwwwwwwwwy
yyyyyyssyyyyyy
YYYYYYskYYYYYY
yWWWWWssWWWWWy
yWWWWWWWWWWWWy
yWWWWWWWWWWWWy
YYYYYYYYYYYYYY
..............
..............""",
    "how-it-works": """
..............
..............
...sssssssssss
sssssssssssss.
.SSSSSSSSSSS..
...SSSSSSSS...
.....SSSSS....
.....dSSS.....
.....dSSS.....
....dSSSSS....
...ddSSSSSS...
..dddddddddd..
..dddddddddd..
..............""",
    "credits": """
......yy......
......yy......
.....yyyY.....
.....yyyY.....
yyyyyxyyyYYYYY
.yyyxyyyyyyYY.
..yyyyyyyyYY..
...yyyyyyYY...
...yyyyyyyY...
..yyyyyyyyYY..
..yyyYYYYyYY..
.yyYY....YYYY.
.YY........YY.
..............""",
    "license": """
..............
.cccccccccccc.
cCccccccccccCc
.CccccccccccC.
..cWWWWWWWcc..
..cccccccccc..
..cWWWWWWccc..
..cccccccccc..
..cWWWWWWWcc..
..cccccccrrc..
..cccccccrrc..
.CcccccccrcRC.
cCccccccccccCc
.cccccccccccc.""",
}


def svg(cells, width, height, scale=1):
    """Merge equal neighbours in each row into one rectangle, grouped by colour."""
    paths = {}
    for y in range(height):
        x = 0
        while x < width:
            color = cells.get((x, y))
            end = x + 1
            while end < width and cells.get((end, y)) == color:
                end += 1
            if color:
                paths.setdefault(color, []).append(f"M{x} {y}h{end - x}v1h-{end - x}z")
            x = end
    body = "\n".join(f'<path fill="{c}" d="{"".join(d)}"/>' for c, d in sorted(paths.items()))
    return (
        f'<svg xmlns="http://www.w3.org/2000/svg" width="{width * scale}" height="{height * scale}" '
        f'viewBox="0 0 {width} {height}" shape-rendering="crispEdges">\n{body}\n</svg>\n'
    )


def icon(text):
    rows = text.strip("\n").split("\n")
    if len(rows) != 14 or any(len(row) != 14 for row in rows):
        raise ValueError("an icon must be 14x14")
    cells = {(x + 1, y + 1): COLORS[c] for y, row in enumerate(rows) for x, c in enumerate(row) if c != "."}
    for x, y in list(cells):
        for spot in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)):
            cells.setdefault(spot, OUTLINE)
    return svg(cells, 16, 16, 2)


def ground(rng, width, height, top):
    """Return a smooth surface height for each column."""
    level, result = top, []
    while len(result) < width:
        result += [level] * rng.randint(6, 16)
        level = min(height, max(top - 2, level + rng.choice((-1, 1))))
    return result[:width]


def surface():
    """Grass with flowers over a thin layer of dirt that crumbles away."""
    rng = random.Random(1405)
    width, height = 220, 16
    cells = {}
    for x, top in enumerate(ground(rng, width, 8, 7)):
        depth = 5 + rng.randint(0, 2)
        for y in range(top, min(height, top + depth)):
            step = y - top
            if step == 0:
                color = "#7ccb4a"
            elif step == 1 or (step == 2 and rng.random() < 0.4):
                color = "#4c9a3a"
            else:
                color = rng.choice(("#8a5a3c", "#8a5a3c", "#7a4e35", "#96664a"))
            cells[x, y] = color
        if rng.random() < 0.3:
            for y in range(top - rng.randint(1, 2), top):
                cells[x, y] = "#4c9a3a"
        elif x % 23 == 11:
            cells[x, top - 1] = cells[x, top - 2] = "#4c9a3a"
            cells[x, top - 3] = rng.choice(("#f4cf57", "#e2554f", "#6fb7ea"))
    return svg(cells, width, height, 4)


def underground():
    """Stone with a few ores, the matching strip for the end of the page."""
    rng = random.Random(544)
    width, height = 220, 16
    cells = {}
    tops, bottoms = ground(rng, width, 6, 5), ground(rng, width, 12, 11)
    for x in range(width):
        for y in range(tops[x] + rng.randint(0, 1), bottoms[x] + rng.randint(0, 1)):
            cells[x, y] = rng.choice(("#6b7080", "#6b7080", "#6b7080", "#646979", "#727889"))
    for x in range(9, width - 6, 19):
        light, dark = rng.choice((("#f4cf57", "#c8922e"), ("#e58b5b", "#b0603a"), ("#6fb7ea", "#3c78c2")))
        cx, cy = x + rng.randint(-4, 4), rng.randint(6, 8)
        for dx, dy in ((0, 0), (1, 0), (0, 1), (1, 1), (2, 1), (1, 2)):
            if rng.random() < 0.85:
                cells[cx + dx, cy + dy] = light if (dx + dy) % 2 == 0 else dark
    return svg(cells, width, height, 4)


def outputs():
    result = {f"icons/{name}.svg": icon(text) for name, text in ICONS.items()}
    result["surface.svg"] = surface()
    result["underground.svg"] = underground()
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true", help="report outdated files without writing them")
    args = parser.parse_args()
    stale = 0
    for name, text in outputs().items():
        path = OUT / name
        if path.is_file() and path.read_text(encoding="ascii") == text:
            continue
        if args.check:
            print(f"Outdated: {name}", file=sys.stderr)
            stale = 1
        else:
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_text(text, encoding="ascii", newline="\n")
    return stale


if __name__ == "__main__":
    sys.exit(main())
