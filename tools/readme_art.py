"""Draw the README pixel art (icons, badges, Vita buttons and ground strips) as SVG. Standard library only."""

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
    "C": "#cdb486", "k": "#2a2230", "x": "#ffffff", "n": "#484a5c", "N": "#383848", "h": "#74788e",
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

# Capitals and digits, 5 pixels tall. Each glyph is a list of rows from top to bottom.
FONT = {
    "A": ".#. #.# ### #.# #.#", "C": ".## #.. #.. #.. .##", "D": "##. #.# #.# #.# ##.",
    "E": "### #.. ##. #.. ###", "F": "### #.. ##. #.. #..", "I": "# # # # #",
    "L": "#.. #.. #.. #.. ###", "M": "#...# ##.## #.#.# #...# #...#", "N": "#..# ##.# #.## #..# #..#",
    "O": ".##. #..# #..# #..# .##.", "P": "##. #.# ##. #.. #..", "R": "##. #.# ##. #.# #.#",
    "S": ".## #.. .#. ..# ##.", "T": "### .#. .#. .#. .#.", "V": "#...# #...# .#.#. .#.#. ..#..",
    "W": "#...# #...# #.#.# #.#.# .#.#.", "v": "... ... #.# #.# .#.",
    "0": "### #.# #.# #.# ###", "1": ".# ## .# .# .#", "2": "### ..# ### #.. ###", "3": "### ..# .## ..# ###",
    "4": "#.# #.# ### ..# ..#", "5": "### #.. ### ..# ###", "6": "### #.. ### #.# ###",
    "7": "### ..# ..# .#. .#.", "8": "### #.# ### #.# ###", "9": "### #.# ### ..# ###",
    ".": ". . . . #", " ": ".. .. .. .. ..",
}

# Badge name: label, value, value colours (light, base, dark). Update the version with every release.
BADGES = {
    "download": ("DOWNLOAD", "v0.4.1", ("#7ccb4a", "#4c9a3a", "#3a7a30")),
    "terraria": ("TERRARIA", "1.4.6.2", ("#c08a55", "#a0693a", "#7a4a2a")),
    "platform": ("PLATFORM", "PS VITA", ("#6fb7ea", "#3c78c2", "#2f5c9c")),
    "license": ("LICENSE", "MIT", ("#f08a7c", "#c84a4c", "#a83240")),
}

DISC = """
....hhhhhh....
..hhnnnnnnnn..
.hnnnnnnnnnnn.
.hnnnnnnnnnnn.
hnnnnnnnnnnnnN
hnnnnnnnnnnnnN
hnnnnnnnnnnnnN
hnnnnnnnnnnnnN
hnnnnnnnnnnnnN
hnnnnnnnnnnnnN
.nnnnnnnnnnnN.
.nnnnnnnnnnnN.
..nnnnnnnnNN..
....NNNNNN...."""

STICK = """
....ssssss....
..sskkkkkkss..
.skkhhhhhhkkS.
.skhnnnnnnnkS.
skhnnnnnnnnnkS
skhnnnnnnnnnkS
skhnnnnnnnnnkS
skhnnnnnnnnNkS
skhnnnnnnnnNkS
sknnnnnnnnnNkS
.sknnnnnnnNkS.
.skkNNNNNNkkS.
..SSkkkkkkSS..
....SSSSSS...."""

DPAD = """
....hhhhhh....
....hnnnnN....
....hnnnnN....
....hnnnnN....
hhhhnnnnnnhhhh
hnnnnnnnnnnnnN
hnnnnnNNnnnnnN
hnnnnnNNnnnnnN
hnnnnnnnnnnnnN
hNNNnnnnnnNNNN
....hnnnnN....
....hnnnnN....
....hnnnnN....
....NNNNNN...."""

SHOULDERS = {
    "L": """
.....xxxxxxxxxxxxx.
...xxsssssssssssssS
..xsssssssssssssssS
.xssssssssssssssssS
.xssssssssssssssssS
xsssssssssssssssssS
xsssssssssssssssssS
xsssssssssssssssssS
.SSSSSSSSSSSSSSSSS.""",
    "R": """
.xxxxxxxxxxxxx.....
xsssssssssssssSS...
xsssssssssssssssS..
xssssssssssssssssS.
xssssssssssssssssS.
xsssssssssssssssssS
xsssssssssssssssssS
xsssssssssssssssssS
.SSSSSSSSSSSSSSSSS.""",
}

SYMBOLS = {
    "cross": ("b", """
#......#
##....##
.##..##.
..####..
..####..
.##..##.
##....##
#......#"""),
    "circle": ("r", """
..####..
.##..##.
##....##
#......#
#......#
##....##
.##..##.
..####.."""),
    "square": ("p", """
########
#......#
#......#
#......#
#......#
#......#
#......#
########"""),
    "triangle": ("g", """
...##...
...##...
..#..#..
..#..#..
.#....#.
.#....#.
#......#
########"""),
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


def pixels(text):
    """Return the coloured cells of a drawing, moved by one to leave room for the outline."""
    rows = text.strip("\n").split("\n")
    if any(len(row) != len(rows[0]) for row in rows):
        raise ValueError("all rows of a drawing must have the same length")
    return {(x + 1, y + 1): COLORS[c] for y, row in enumerate(rows) for x, c in enumerate(row) if c != "."}


def outlined(cells, width, height):
    """Add the dark outline around a drawing of the given size and return a finished SVG."""
    for x, y in list(cells):
        for spot in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)):
            cells.setdefault(spot, OUTLINE)
    return svg(cells, width + 2, height + 2, 2)


def icon(text):
    return outlined(pixels(text), 14, 14)


def write(cells, text, left, top, color):
    """Draw text with the pixel font and return the column after its last letter."""
    for letter in text:
        rows = FONT[letter].split()
        for y, row in enumerate(rows):
            for x, mark in enumerate(row):
                if mark == "#":
                    cells[left + x, top + y] = color
        left += len(rows[0]) + 1
    return left - 1


def text_width(text):
    return write({}, text, 0, 0, "")


def badge(label, value, colors):
    """A two-part button: dark label on the left, coloured value on the right."""
    split = text_width(label) + 7
    width, height = split + text_width(value) + 6, 9
    cells = {}
    for x in range(1, width + 1):
        light, base, dark = ("#74788e", "#484a5c", "#383848") if x < split else colors
        for y in range(1, height + 1):
            if x in (1, width) and y in (1, height):
                continue
            cells[x, y] = light if y == 1 else dark if y == height else base
    write(cells, label, 4, 3, "#ffffff")
    write(cells, value, split + 3, 3, "#ffffff")
    return outlined(cells, width, height)


def face_button(name):
    color, text = SYMBOLS[name]
    cells = pixels(DISC)
    for y, row in enumerate(text.strip("\n").split("\n")):
        for x, mark in enumerate(row):
            if mark == "#":
                cells[x + 4, y + 4] = COLORS[color]
    return outlined(cells, 14, 14)


def stick(letter):
    cells = pixels(STICK)
    write(cells, letter, 7, 6, COLORS["x"])
    return outlined(cells, 14, 14)


def dpad(*lit):
    """The directional buttons with arrows on the ones that are used."""
    cells = pixels(DPAD)
    up = [(x, y) for y in (2, 3, 4) for x in range(9 - y, 7 + y)]
    arrows = {
        "up": up,
        "down": [(x, 15 - y) for x, y in up],
        "left": [(y, x) for x, y in up],
        "right": [(15 - y, x) for x, y in up],
    }
    for direction in lit:
        for spot in arrows[direction]:
            cells[spot] = COLORS["y"]
    return outlined(cells, 14, 14)


def shoulder(letter):
    cells = pixels(SHOULDERS[letter])
    write(cells, letter, 9, 3, COLORS["k"])
    return outlined(cells, 19, 9)


def pill(text):
    """The small oval START and SELECT buttons."""
    width, height = text_width(text) + 8, 9
    cells = {}
    for y in range(1, height + 1):
        inset = {1: 2, 2: 1, height - 1: 1, height: 2}.get(y, 0)
        for x in range(1 + inset, width + 1 - inset):
            cells[x, y] = COLORS["h" if y == 1 else "N" if y == height else "n"]
    write(cells, text, 5, 3, COLORS["x"])
    return outlined(cells, width, height)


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
    result.update({f"badges/{name}.svg": badge(*parts) for name, parts in BADGES.items()})
    result.update({f"buttons/{name}.svg": face_button(name) for name in SYMBOLS})
    result["buttons/left-stick.svg"] = stick("L")
    result["buttons/right-stick.svg"] = stick("R")
    result["buttons/dpad-left-right.svg"] = dpad("left", "right")
    result["buttons/dpad-up-down.svg"] = dpad("up", "down")
    result["buttons/l.svg"] = shoulder("L")
    result["buttons/r.svg"] = shoulder("R")
    result["buttons/start.svg"] = pill("START")
    result["buttons/select.svg"] = pill("SELECT")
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
