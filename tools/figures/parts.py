"""Things that come up in many figures. Each says where its x and y are. All take a scale.

An animal or a thing that is drawn already is found in content/figures and used with reuse(). Draw a new part here when a
second module needs it.
"""

import math

from figures import (A, A_TINT, B, B_TINT, GROUND, INK, NONE, SOFT, SURFACE, around, circle, dot, ellipse, group, line, path, rect,
                     shape, text, tint)


def person(x, y, scale=1, arms="down", colour=INK):
    """Stands on x, y and is 130 high. The arms are down, up, out or forward."""
    reach = {"down": "M0 -84L-24 -56M0 -84L24 -56", "up": "M0 -84L-26 -110M0 -84L26 -110",
             "out": "M0 -84H-34M0 -84H34", "forward": "M0 -84L36 -80M0 -80L34 -70"}[arms]
    return group(circle(0, -114, 16, colour) + path("M0 -98V-46M0 -46L-16 0M0 -46L16 0" + reach, colour), x, y, scale)


def sun(x, y, scale=1, colour=A):
    """Around x, y, with rays out to 44."""
    rays = "".join(line(*around(0, 0, 32, a), *around(0, 0, 44, a), colour) for a in range(0, 360, 45))
    return group(circle(0, 0, 24, colour) + rays, x, y, scale)


def moon(x, y, scale=1, colour=B):
    """Around x, y, and 64 high."""
    return group(path("M10 -32A34 34 0 1 0 10 32A40 40 0 0 1 10 -32z", colour, tint(colour)), x, y, scale)


def star(x, y, scale=1, colour=B):
    """Around x, y, with points out to 24."""
    return group(shape([around(0, 0, 24 if i % 2 == 0 else 11, 36 * i) for i in range(10)], colour, tint(colour)), x, y, scale)


def cloud(x, y, scale=1, colour=INK):
    """Around x, y, 120 wide and 64 high."""
    return group(path("M-38 30Q-60 30 -60 10Q-60 -10 -38 -10Q-34 -34 -8 -34Q14 -34 20 -16Q58 -20 60 8Q60 30 36 30z", colour, SURFACE), x, y, scale)


def flame(x, y, scale=1):
    """Stands on x, y and is 72 high."""
    return group(path("M0 0C-26 0 -26 -30 -8 -48C-8 -36 2 -38 0 -72C24 -48 28 0 0 0z", A, A_TINT)
                 + path("M0 -4C-10 -4 -10 -18 0 -28C10 -18 10 -4 0 -4z", A, SURFACE, 3), x, y, scale)


def candle(x, y, scale=1, height=110, lit=True):
    """Stands on x, y."""
    return group(rect(-22, -height, 44, height) + line(0, -height, 0, -height - 16) + (flame(0, -height - 10) if lit else ""), x, y, scale)


def beaker(x, y, width=120, height=140, level=0, fill=B_TINT, inside=""):
    """An open glass with its upper left corner at x, y. `level` is how high the liquid stands."""
    liquid = rect(x, y + height - level, width, level, NONE, fill, 0, 0) if level else ""
    return liquid + inside + path(f"M{x} {y}V{y + height}H{x + width}V{y}")


def jar(x, y, width=120, height=150):
    """A jar turned upside down, with its upper left corner at x, y."""
    return path(f"M{x} {y + height}V{y + 30}Q{x} {y} {x + 30} {y}H{x + width - 30}Q{x + width} {y} {x + width} {y + 30}V{y + height}")


def crate(x, y, width=80, height=80, colour=INK):
    """A wooden box with its upper left corner at x, y."""
    return (rect(x, y, width, height, colour) + line(x, y, x + width, y + height, SOFT, 2.5)
            + line(x + width, y, x, y + height, SOFT, 2.5))


def block(x, y, size=30, colour=INK, words=None):
    """A building block that stands with its lower left corner at x, y."""
    return (rect(x, y - size, size, size, colour, GROUND if colour == INK else None, 3)
            + (text(x + size / 2, y - size * .24, words, colour, size * .72) if words is not None else ""))


def bag(x, y, scale=1, words="a", colour=A):
    """A bag that stands on x, y and is 66 high. For a number no one knows yet."""
    return group(path("M-11 -66Q-5 -58 -13 -52Q-31 -36 -29 -14Q-27 0 -13 0H13Q27 0 29 -14Q31 -36 13 -52Q5 -58 11 -66z", colour, tint(colour), 3)
                 + line(-13, -53, 13, -53, colour, 3) + text(0, -13, words, colour, 32), x, y, scale)


def kitchen_scale(x, y, words, scale=1, colour=INK):
    """A scale that shows a weight. What is weighed stands on x, y."""
    return group(rect(-100, 0, 200, 12, INK, GROUND) + shape([(-80, 70), (-66, 12), (66, 12), (80, 70)], INK, SURFACE)
                 + text(0, 52, words, colour, 30), x, y, scale)


def gear(x, y, teeth, scale=1, colour=INK, turn=0, words=None):
    """A gear with the right number of teeth. Its radius is 4 for each tooth, so two gears that touch fit together.

    Teeth meet gaps when one of them is turned half a tooth, 180 / teeth degrees."""
    radius, points = 4 * teeth, []
    for i in range(teeth):
        for part, reach in ((-.27, -5), (-.14, 5), (.14, 5), (.27, -5)):
            points.append(around(0, 0, radius + reach, 360 * (i + part) / teeth))
    middle = dot(0, 0, 6, colour) if words is None else text(0, 10, words, colour, 28)
    return group(group(shape(points, colour, tint(colour), 3), turn=turn) + middle, x, y, scale)


def battery(x, y, scale=1):
    """Around x, y, 98 wide. The pole on the right is plus."""
    return group(rect(-44, -20, 88, 40, INK, B_TINT) + rect(44, -9, 9, 18, INK, INK, 1, 2)
                 + text(-26, 10, "−", INK, 30) + text(26, 10, "+", INK, 30), x, y, scale)


def bulb(x, y, scale=1, lit=False):
    """Around the glass at x, y. The glass has the radius 28."""
    light = "".join(line(*around(0, 0, 38, a), *around(0, 0, 50, a), A) for a in (-90, -45, 0, 45, 90)) if lit else ""
    return group(circle(0, 0, 28, INK, A_TINT if lit else SURFACE) + path("M-12 12L-6 -10L6 -10L12 12", INK, NONE, 3)
                 + rect(-10, 28, 20, 14, INK, GROUND, 3, 2) + light, x, y, scale)


def magnet(x, y, width=160, height=48, north="left"):
    """A bar magnet around x, y. North is part a, and south is part b."""
    left, right = (("N", A), ("S", B)) if north == "left" else (("S", B), ("N", A))
    return "".join(rect(side, y - height / 2, width / 2, height, colour, corner=2) + text(side + width / 4, y + height * .2, pole, colour, height * .6)
                   for side, (pole, colour) in ((x - width / 2, left), (x, right)))


def thermometer(x, y, share, scale=1, height=150):
    """Stands on x, y. `share` is how much of the tube is filled, from 0 to 1."""
    top = -40 - height
    filled = -40 - share * height
    return group(path(f"M-11 -44V{top}A11 11 0 0 1 11 {top}V-44A22 22 0 1 1 -11 -44z", INK, SURFACE)
                 + line(0, -24, 0, filled, A, 9) + dot(0, -24, 13, A), x, y, scale)


def bubble(x, y, width, height, words, size=24):
    """Speech, with the tail at the lower left. "|" breaks a line."""
    lines = words.split("|")
    top = y + height / 2 + size * .36 - (len(lines) - 1) / 2 * size * 1.16
    return (rect(x, y, width, height, corner=16) + path(f"M{x + width * .2 - 12} {y + height}L{x + width * .2 - 22} {y + height + 24}L{x + width * .2 + 14} {y + height}", INK, SURFACE)
            + "".join(text(x + width / 2, top + i * size * 1.16, t, INK, size) for i, t in enumerate(lines)))


def clock(x, y, hour, minute, radius=80):
    """A clock face around x, y."""
    ticks = "".join(line(*around(x, y, radius - 12, a), *around(x, y, radius - 4, a), INK, 3) for a in range(0, 360, 30))
    return (circle(x, y, radius) + ticks + line(x, y, *around(x, y, radius * .5, 30 * hour + minute / 2), A, 8)
            + line(x, y, *around(x, y, radius * .75, 6 * minute), B, 5) + dot(x, y, 6))


def tick(x, y, scale=1, colour=INK):
    """A check mark around x, y. It has no colour of its own: green means that the child was right."""
    return group(path("M-12 0L-3 10L14 -12", colour, NONE, 7), x, y, scale)


def cross(x, y, scale=1, colour=INK):
    """For what does not work, around x, y."""
    return group(path("M-11 -11L11 11M-11 11L11 -11", colour, NONE, 7), x, y, scale)


def ground(y, x1=30, x2=670):
    """The floor everything stands on."""
    return line(x1, y, x2, y, INK, 6)
