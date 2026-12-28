"""Draws the figures of the modules with the colours and rules of the design system.

    from figures import *
    figure("lever-long", "En vippe med en lang og en kort arm",
           line(80, 200, 620, 200), arrow(120, 90, 120, 190, A), label(120, 70, "let", A))

Every shape is a string of svg, so shapes are put together with + and moved with group(). A figure is checked before
it is written: see check(). Look at the result with sheet.py.
"""

import html
import math
import pathlib
import re
import subprocess

ROOT = pathlib.Path(__file__).resolve().parents[2]
FOLDER = ROOT / "content" / "figures"

INK, SOFT = "var(--ink)", "var(--ink-soft)"
SURFACE, GROUND = "var(--surface)", "var(--ground)"
# At most two parts in a figure. The text marks the same parts with {a:...} and {b:...}.
A, A_TINT = "var(--part-a)", "var(--part-a-tint)"
B, B_TINT = "var(--part-b)", "var(--part-b-tint)"
NONE = "none"

WIDTH, HEIGHT = 700, 320
CARD_WIDTH, CARD_HEIGHT = 160, 104

written = []


def tint(colour):
    """The fill that belongs to a line colour."""
    return {A: A_TINT, B: B_TINT}.get(colour, SURFACE)


def number(value):
    return f"{round(value, 1):g}"


# --- Shapes --------------------------------------------------------------------------------------


def path(d, colour=INK, fill=NONE, width=4, dash=None):
    dashes = f' stroke-dasharray="{dash}"' if dash else ""
    return (f'<path d="{d}" fill="{fill}" stroke="{colour}" stroke-width="{number(width)}"{dashes}'
            ' stroke-linejoin="round" stroke-linecap="round"/>')


def line(x1, y1, x2, y2, colour=INK, width=4, dash=None):
    return path(f"M{number(x1)} {number(y1)}L{number(x2)} {number(y2)}", colour, NONE, width, dash)


def shape(points, colour=INK, fill=NONE, width=4, dash=None, closed=True):
    """A polygon, or an open line through the points."""
    d = "M" + "L".join(f"{number(x)} {number(y)}" for x, y in points)
    return path(d + ("z" if closed else ""), colour, fill, width, dash)


def polygon(sides, x, y, radius, colour=INK, fill=None, width=4, turn=0):
    """A regular polygon around its middle, with a corner at the top."""
    corners = [around(x, y, radius, turn + 360 * i / sides) for i in range(sides)]
    return shape(corners, colour, tint(colour) if fill is None else fill, width)


def circle(x, y, radius, colour=INK, fill=None, width=4):
    return (f'<circle cx="{number(x)}" cy="{number(y)}" r="{number(radius)}" fill="{tint(colour) if fill is None else fill}"'
            f' stroke="{colour}" stroke-width="{number(width)}"/>')


def dot(x, y, radius=8, colour=INK):
    return f'<circle cx="{number(x)}" cy="{number(y)}" r="{number(radius)}" fill="{colour}"/>'


def ellipse(x, y, rx, ry, colour=INK, fill=None, width=4):
    return (f'<ellipse cx="{number(x)}" cy="{number(y)}" rx="{number(rx)}" ry="{number(ry)}"'
            f' fill="{tint(colour) if fill is None else fill}" stroke="{colour}" stroke-width="{number(width)}"/>')


def rect(x, y, width, height, colour=INK, fill=None, stroke=4, corner=4, dash=None):
    dashes = f' stroke-dasharray="{dash}"' if dash else ""
    return (f'<rect x="{number(x)}" y="{number(y)}" width="{number(width)}" height="{number(height)}" rx="{number(corner)}"'
            f' fill="{tint(colour) if fill is None else fill}" stroke="{colour}" stroke-width="{number(stroke)}"{dashes}/>')


def text(x, y, words, colour=INK, size=28, anchor="middle"):
    """Text on its baseline. Part b is underlined as in the explanation, so the colour never stands alone."""
    under = ' text-decoration="underline"' if colour == B else ""
    return (f'<text x="{number(x)}" y="{number(y)}" text-anchor="{anchor}" font-size="{number(size)}" font-weight="700"'
            f' fill="{colour}"{under}>{html.escape(str(words), quote=False)}</text>')


def label(x, y, words, colour=INK, to=None, size=26):
    """A name beside its part, never in a list. With `to`, a thin line runs to the part."""
    if to is None:
        return text(x, y, words, colour, size)
    left = x < to[0]
    return line(x + (6 if left else -6), y - size * .32, *to, colour, 2.5) + text(x, y, words, colour, size, "end" if left else "start")


def around(x, y, radius, degrees):
    """The point at an angle on a circle. 0 is at the top, and the angle grows with the clock."""
    a = math.radians(degrees)
    return x + radius * math.sin(a), y - radius * math.cos(a)


def _head(x, y, angle, size):
    ends = [(x - size * math.cos(angle + s), y - size * math.sin(angle + s)) for s in (.55, -.55)]
    return f"M{number(ends[0][0])} {number(ends[0][1])}L{number(x)} {number(y)}L{number(ends[1][0])} {number(ends[1][1])}"


def arrow(x1, y1, x2, y2, colour=INK, width=5, head=None):
    angle = math.atan2(y2 - y1, x2 - x1)
    size = min(head or 7 + 1.6 * width, .6 * math.hypot(x2 - x1, y2 - y1))
    return path(f"M{number(x1)} {number(y1)}L{number(x2)} {number(y2)}" + _head(x2, y2, angle, size), colour, NONE, width)


def arc(x, y, radius, start, end, colour=INK, width=5, head=True, dash=None):
    """A turn around a point, from one angle to another. It goes against the clock when end is less than start."""
    (x1, y1), (x2, y2) = around(x, y, radius, start), around(x, y, radius, end)
    way = 1 if end > start else -1
    r = number(radius)
    d = f"M{number(x1)} {number(y1)}A{r} {r} 0 {int(abs(end - start) > 180)} {int(way > 0)} {number(x2)} {number(y2)}"
    size = 7 + 1.6 * width
    if head:
        # The chord of the last bit of the circle, so the head follows the curve.
        bx, by = around(x, y, radius, end - way * math.degrees(size / radius) / 2)
        d += _head(x2, y2, math.atan2(y2 - by, x2 - bx), size)
    return path(d, colour, NONE, width, dash)


def hop(x1, x2, y, height=44, colour=A, words=None, width=4):
    """A jump from one place to another on a line, with what the jump is worth above it."""
    middle, top = (x1 + x2) / 2, y - 2 * height
    angle = math.atan2(2 * height, x2 - middle)
    d = f"M{number(x1)} {number(y)}Q{number(middle)} {number(top)} {number(x2)} {number(y)}" + _head(x2, y, angle, 13)
    return path(d, colour, NONE, width) + (text(middle, y - height - 12, words, colour, 26) if words else "")


def group(body, x=0, y=0, scale=1, turn=0, middle=(0, 0), flip=None):
    """Moves shapes, and then makes them larger, turns them around `middle`, or mirrors them inside the width `flip`."""
    how = f"translate({number(x)} {number(y)})"
    how += f" scale({scale:g})" if scale != 1 else ""
    how += f" rotate({number(turn)} {number(middle[0])} {number(middle[1])})" if turn else ""
    how += f" translate({number(flip)} 0) scale(-1 1)" if flip else ""
    return f'<g transform="{how}">{body}</g>'


def reuse(name, x=0, y=0, scale=1, part=None, **how):
    """A drawing that is there already, such as "animal-cow". With `part` A or B it gets the colours of that part."""
    body = re.sub(r"^<svg[^>]*>|</svg>$", "", (FOLDER / f"{name}.svg").read_text(encoding="utf-8").strip()).strip()
    if part:
        body = body.replace(INK, part).replace(SURFACE, tint(part))
    return group(body, x, y, scale, **how)


# --- What many figures are built of --------------------------------------------------------------


def shown(value):
    """A number as the texts write it: a comma, a real minus sign, and a point between the thousands from five digits on."""
    if isinstance(value, str):
        return value
    whole, _, rest = f"{abs(value):.10g}".partition(".")
    if len(whole) > 4:
        whole = f"{int(whole):,}".replace(",", ".")
    return ("−" if value < 0 else "") + whole + ("," + rest if rest else "")


def number_line(x1, x2, y, low, high, step=1, marks=None, size=26, colour=INK):
    """A line with ticks. Returns the drawing, and a function from a number to its x."""
    def at(value):
        return x1 + (x2 - x1) * (value - low) / (high - low)
    body = line(x1 - 20, y, x2 + 20, y, colour)
    for i in range(round((high - low) / step) + 1):
        value = round(low + i * step, 10)
        is_marked = marks is None or value in marks
        reach = 14 if is_marked else 9
        body += line(at(value), y - reach, at(value), y + reach, colour, 3)
        body += text(at(value), y + 20 + size, shown(value), colour, size) if is_marked else ""
    return body, at


def plane(left, top, width, height, across, up, names=("", ""), marks=(None, None), size=20, grid=True):
    """A coordinate system. `across` and `up` are the lowest number, the highest and the step of each axis.

    The box is where the lines are; the numbers stand left of it and under it. `marks` are the numbers that are written, and
    `names` say what the axes count. Returns the drawing, and a function from two numbers to their place.
    """
    def at(x, y):
        return (left + width * (x - across[0]) / (across[1] - across[0]), top + height * (up[1] - y) / (up[1] - up[0]))

    def ticks(axis):
        return [round(axis[0] + i * axis[2], 10) for i in range(round((axis[1] - axis[0]) / axis[2]) + 1)]

    bottom, right = top + height, left + width
    cross_x, cross_y = at(max(across[0], min(0, across[1])), max(up[0], min(0, up[1])))
    body = ""
    if grid:
        body += "".join(line(at(v, up[0])[0], top, at(v, up[0])[0], bottom, SOFT, 1) for v in ticks(across))
        body += "".join(line(left, at(across[0], v)[1], right, at(across[0], v)[1], SOFT, 1) for v in ticks(up))
    body += arrow(left, cross_y, right + 20, cross_y, INK, 3.5, 10) + arrow(cross_x, bottom, cross_x, top - 20, INK, 3.5, 10)
    body += "".join(text(at(v, up[0])[0], bottom + 6 + size, shown(v), INK, size) for v in ticks(across) if marks[0] is None or v in marks[0])
    body += "".join(text(left - 9, at(across[0], v)[1] + size * .36, shown(v), INK, size, "end") for v in ticks(up) if marks[1] is None or v in marks[1])
    body += text(right + 28, cross_y + size * .36, names[0], INK, size, "start") if names[0] else ""
    body += text(cross_x + 14, top - 10, names[1], INK, size, "start") if names[1] else ""
    return body, at


def boxes(values, x, y, width=70, gap=20, colours=None, height=54, size=30):
    """Values in a row, and "?" as an empty box. Returns the drawing, and the middle of each box."""
    body, middles = "", []
    for i, value in enumerate(values):
        colour, left = (colours or {}).get(i, INK), x + i * (width + gap)
        middles.append(left + width / 2)
        body += rect(left, y, width, height, colour, corner=6, dash="8 8" if value == "?" else None)
        body += text(left + width / 2, y + height / 2 + size * .36, shown(value), colour, size)
    return body, middles


def table(columns, x, y, width=120, row=50, size=26, colours=None):
    """Columns with a heading first. `width` is one number, or one for each column."""
    widths = width if isinstance(width, list) else [width] * len(columns)
    body = ""
    for i, column in enumerate(columns):
        colour, left = (colours or {}).get(i, INK), x + sum(widths[:i])
        for j, value in enumerate(column):
            fill = GROUND if j == 0 and colour == INK else tint(colour) if j == 0 else SURFACE
            body += rect(left, y + j * row, widths[i], row, INK, fill, 2.5, 0)
            body += text(left + widths[i] / 2, y + j * row + row / 2 + size * .36, shown(value), colour, size)
    return body


def steps(items, x=10, y=24, width=WIDTH - 20, colours=None, height=70, size=24, across=None):
    """Boxes joined by arrows, in as many rows as it takes. "|" breaks a line."""
    across = across or (3 if len(items) > 4 else len(items))
    box = (width - (across - 1) * 46) / across
    body = ""
    for i, item in enumerate(items):
        row, column = divmod(i, across)
        left, top, colour = x + column * (box + 46), y + row * (height + 56), (colours or {}).get(i, INK)
        lines = item.split("|")
        body += rect(left, top, box, height, colour, corner=8)
        body += "".join(text(left + box / 2, top + height / 2 + size * .36 + (k - (len(lines) - 1) / 2) * size * 1.1, t, colour, size)
                        for k, t in enumerate(lines))
        if i == len(items) - 1:
            break
        if column < across - 1:
            body += arrow(left + box + 6, top + height / 2, left + box + 40, top + height / 2)
        else:
            turn = top + height + 27
            body += path(f"M{number(left + box / 2)} {number(top + height + 4)}V{number(turn)}H{number(x + box / 2)}", INK, NONE, 5)
            body += arrow(x + box / 2, turn, x + box / 2, top + height + 52)
    return body


# --- Figures the child can move ------------------------------------------------------------------
#
# One number drives the whole figure: how far something is pulled, how many pieces, how many seconds. A track says what a
# part does along the way, as {number: value}, and it moves in straight lines between them. live_figure() says how far the
# number goes. The drawing shows how it looks at the start, so the figure also works where nothing moves.


def sample(what, low, high, count=24):
    """A track that follows a curve: `what` gives the value for each number."""
    return {low + (high - low) * i / count: what(low + (high - low) * i / count) for i in range(count + 1)}


def _track(stops):
    def one(value):
        return ",".join(f"{round(v, 2):g}" for v in (value if isinstance(value, tuple) else (value,)))
    return " ".join(f"{round(at, 4):g}:{one(stops[at])}" for at in sorted(stops))


def live(body, move=None, turn=None, around=(0, 0), size=None, show=None, way=None, grip=None, phase=0):
    """A part that follows the number.

    move, turn and size are tracks: {0: (0, 0), 10: (120, 0)}, {0: 0, 360: -480} in degrees with the clock, {0: (1, 1), 1: (.8, .8)}.
    Turning and size are around the point `around`. show=(2, 5) is there from 2 up to, but not at, 5. way=1 is there while the
    number grows, and way=-1 while it falls. grip=(x, y) puts a knob there, and then the part can be pulled. phase=.25 is a part that is a quarter ahead.
    """
    how = "".join(f' data-{name}="{_track(stops)}"' for name, stops in (("move", move), ("turn", turn), ("size", size)) if stops)
    how += f' data-around="{number(around[0])},{number(around[1])}"' if turn or size else ""
    how += f' data-show="{show[0]:g},{show[1]:g}"' if show else ""
    how += f' data-way="{way}"' if way else ""
    how += f' data-grip="{number(grip[0])},{number(grip[1])}"' if grip else ""
    how += f' data-phase="{phase:g}"' if phase else ""
    return f"<g{how}>{body}</g>"


def counter(x, y, track, after="", before="", colour=INK, size=28, anchor="middle", decimals=0):
    """A number that counts along, with words around it."""
    count = f'<tspan data-count="{_track(track)}"' + (f' data-decimals="{decimals}"' if decimals else "") + ">0</tspan>"
    return text(x, y, "@", colour, size, anchor).replace("@", f"{html.escape(before)}{count}{html.escape(after)}")


def _at(stops, value):
    """What a track says at a number, as live.js works it out."""
    pairs = [(float(at), [float(v) for v in values.split(",")]) for at, values in (s.split(":") for s in stops.split())]
    if value <= pairs[0][0]:
        return pairs[0][1]
    for (low, a), (high, b) in zip(pairs, pairs[1:]):
        if value <= high:
            return [x + (y - x) * (value - low) / (high - low) for x, y in zip(a, b)]
    return pairs[-1][1]


def _as_at(start, low, high):
    """Puts the parts where they are at the start."""
    def place(tag):
        d = dict(re.findall(r'data-([a-z]+)="([^"]*)"', tag[0]))
        value = start if "phase" not in d else low + (start - low + float(d["phase"]) * (high - low)) % (high - low)
        x, y = (float(v) for v in d.get("around", "0,0").split(","))
        how = []
        if "move" in d:
            how.append("translate({:g} {:g})".format(*_at(d["move"], value)))
        if "turn" in d:
            how.append(f"rotate({_at(d['turn'], value)[0]:g} {x:g} {y:g})")
        if "size" in d:
            how.append("translate({0:g} {1:g}) scale({2:g} {3:g}) translate({4:g} {5:g})".format(x, y, *_at(d["size"], value), -x, -y))
        extra = f' transform="{" ".join(how)}"' if how else ""
        if "show" in d or "way" in d:
            first, last = (float(v) for v in d.get("show", "-inf,inf").split(","))
            extra += f' visibility="{"visible" if first <= value < last and d.get("way") != "-1" else "hidden"}"'
        return tag[0][:-1] + extra + ">"

    def count(tag):
        value = f"{_at(tag[2], start)[0]:.{int(tag[4] or 0)}f}".replace(".", ",").replace("-", "−")
        return f"{tag[1]}{value}</tspan>"

    return lambda body: re.sub(r'(<tspan data-count="([^"]*)"( data-decimals="(\d)")?>)0</tspan>', count, re.sub(r"<g data-[^>]*>", place, body))


def live_figure(name, seen, low, high, *parts, start=None, step=None, loop=False, spring=False, time=5, width=WIDTH, height=HEIGHT, replace=False):
    """Writes a figure the child can move, with a slider and a button under it.

    The number goes from `low` to `high`, in whole `step`s if it is given. With `loop` it goes round for ever, so the figure must
    look the same at both ends. With `spring` it jumps back when it is let go. The button takes `time` seconds for all of it.
    """
    if not seen:
        raise ValueError(f"{name}: say what the figure shows")
    start = low if start is None else start
    how = f'data-live="{low:g},{high:g}" data-start="{start:g}"' + (f' data-step="{step:g}"' if step else "")
    how += (' data-loop=""' if loop else "") + (' data-spring=""' if spring else "") + f' data-time="{time:g}"'
    _write(name, f'<svg viewBox="0 0 {width} {height}" role="img" aria-label="{html.escape(seen)}" {how}>',
           [_as_at(start, low, high)("".join(parts))], replace)


# --- Writing a figure ----------------------------------------------------------------------------


def figure(name, seen, *parts, width=WIDTH, height=HEIGHT, replace=False):
    """Writes a figure for a step or a task. `seen` says what one sees, and never the answer."""
    if not seen:
        raise ValueError(f"{name}: say what the figure shows")
    _write(name, f'<svg viewBox="0 0 {width} {height}" role="img" aria-label="{html.escape(seen)}">', parts, replace)


def card(name, *parts, replace=False):
    """Writes a drawing for a card or beside a word. The name stands next to it, so it has no label."""
    _write(name, f'<svg viewBox="0 0 {CARD_WIDTH} {CARD_HEIGHT}" aria-hidden="true">', parts, replace)


def check(name, body):
    """What a machine can see. The rules are F1 to F6 in 11-indholdsspecifikation.md."""
    if not re.fullmatch(r"[a-z0-9]+(-[a-z0-9]+)*", name):
        raise ValueError(f"{name}: a name is English, in small letters, with hyphens")
    drawn = re.sub(r">[^<]*<", "><", body)
    if found := re.search(r"#[0-9a-fA-F]{3,8}\b|rgb|hsl", drawn):
        raise ValueError(f"{name}: {found[0]} is a fixed colour. Use the names in figures.py")
    if "--hue-" in drawn and not name.startswith("colour-"):
        raise ValueError(f"{name}: only a figure about colours, named colour-..., uses the hues")
    if re.search(r"\b(nan|inf)\b", drawn):
        raise ValueError(f"{name}: a coordinate is not a number")


def _write(name, start, parts, replace):
    body = "".join(parts)
    check(name, body)
    if name in written:
        raise ValueError(f"{name}: drawn twice in the same script")
    if not replace and _is_published(name):
        raise ValueError(f"{name}: is on main already, and another module may use it. Say replace=True to draw it again")
    written.append(name)
    (FOLDER / f"{name}.svg").write_text(f"{start}\n{body}\n</svg>\n", encoding="utf-8", newline="\n")


def _is_published(name):
    found = subprocess.run(["git", "cat-file", "-e", f"origin/main:content/figures/{name}.svg"], cwd=ROOT, capture_output=True)
    return found.returncode == 0
