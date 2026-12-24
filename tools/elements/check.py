"""Checks content/elements/elements.table against the CRC Handbook values in the mendeleev package.

  pip install -r tools/elements/requirements.txt
  python3 tools/elements/check.py
"""
import sys
from pathlib import Path

from mendeleev.fetch import fetch_table

# The form of the element the table is about, where the source has several.
FORMS = {"C": "graphite", "P": "white", "S": "monoclinic", "As": "gray", "Se": "gray", "Sn": "white"}


def celsius(kelvin):
    return None if kelvin != kelvin else kelvin - 273.15


def written(field):
    return None if field in ("-", "?") else float(field.lstrip("~"))


def main():
    points = fetch_table("phasetransitions")
    symbols = fetch_table("elements").set_index("atomic_number")["symbol"]
    errors = []
    checked = 0
    for row in Path("content/elements/elements.table").read_text().splitlines():
        if not row[:1].isdigit():
            continue
        number, symbol, _, _, melts, boils = (field.strip() for field in row.split("|"))
        if symbols[int(number)] != symbol:
            errors.append(f"{number} is {symbols[int(number)]}, not {symbol}")
        found = points[points.atomic_number == int(number)]
        if symbol in FORMS:
            found = found[found.allotrope == FORMS[symbol]]
        source = (None, None)
        if len(found):
            point = found.iloc[0]
            source = celsius(point.melting_point), celsius(point.boiling_point)
            if point.is_sublimation_point == 1:
                source = source[1], None
        for name, ours, theirs in zip(("melts", "boils"), (written(melts), written(boils)), source):
            checked += ours is not None
            if (ours is None) != (theirs is None) or (ours is not None and abs(ours - theirs) > 0.1):
                errors.append(f"{symbol} {name}: {ours}, but the source has {theirs}")
    print("\n".join(errors) or f"{checked} temperatures agree with the source")
    return bool(errors)


if __name__ == "__main__":
    sys.exit(main())
