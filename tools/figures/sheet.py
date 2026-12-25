"""Shows figures side by side with the colours and the font of the app, so they can be looked through.

    python3 tools/figures/sheet.py sheet.html --new           what is not on main yet
    python3 tools/figures/sheet.py sheet.html magnet compass  names that begin with one of these
    python3 tools/figures/sheet.py sheet.html --parts         the parts in parts.py

The page opens in any browser. With a name that ends in .png, Playwright takes a picture of it.
"""

import argparse
import base64
import html
import pathlib
import re
import subprocess
import tempfile

import figures as f
import parts as p

DESIGN = f.ROOT / "src" / "Fundament.Design" / "wwwroot"


def examples():
    """Every part and shape that stands for a thing, as an example of how it is called."""
    stand = f.HEIGHT - 60
    calls = {
        'person(x, y)': p.person(350, stand), 'person(x, y, arms="up")': p.person(350, stand, arms="up"),
        "sun(x, y)": p.sun(350, 160, 2), "moon(x, y)": p.moon(350, 160, 2), "star(x, y)": p.star(350, 160, 2),
        "cloud(x, y)": p.cloud(350, 160, 2), "flame(x, y)": p.flame(350, stand, 2), "candle(x, y)": p.candle(350, stand),
        "beaker(x, y, level=70)": p.beaker(290, 90, level=70), "jar(x, y)": p.jar(290, 90), "crate(x, y)": p.crate(290, 100, 120, 120),
        "block(x, y, words=3)": p.block(300, 200, 90, words=3), 'bag(x, y, words="a")': p.bag(350, stand, 2),
        'kitchen_scale(x, y, "250 g")': p.kitchen_scale(350, 130, "250 g"),
        "gear(x, y, 24), gear(x, y, 12, turn=15)": p.gear(260, 160, 24, colour=f.A, words=24) + p.gear(404, 160, 12, colour=f.B, turn=15, words=12),
        "battery(x, y)": p.battery(350, 160, 2), "bulb(x, y, lit=True)": p.bulb(350, 150, 2, lit=True), "magnet(x, y)": p.magnet(350, 160, 320, 90),
        "thermometer(x, y, 0.4)": p.thermometer(350, 290, .4), 'bubble(x, y, 300, 110, "...")': p.bubble(200, 80, 300, 110, "Hvorfor|flyder is?"),
        "clock(x, y, 3, 40)": p.clock(350, 160, 3, 40, 120), "tick(x, y), cross(x, y)": p.tick(280, 160, 3) + p.cross(420, 160, 3),
        "arrow(...), arc(...)": f.arrow(80, 160, 280, 160, f.A) + f.arc(480, 160, 80, 0, 270, f.B),
        "number_line(...), hop(...)": hops(), "plane(...)": graph(), "boxes(...)": f.boxes([3, 6, 9, "?"], 100, 130, 80, 40, {3: f.A})[0],
        "table([[...], [...]], x, y)": f.table([["Kilo", 1, 2], ["Gram", 1000, 2000]], 200, 80, 150), "steps([...])": f.steps(["Vand", "Damp", "Sky", "Regn"], y=120),
        "ground(y)": p.ground(260), 'label(x, y, "kant", A, to=(...))': p.crate(300, 100, 120, 120) + f.label(240, 100, "kant", f.A, (300, 130)),
        'reuse("animal-cow", part=B)': f.reuse("animal-cow", 150, 30, 2.5, f.B),
    }
    return {call: f'<svg viewBox="0 0 {f.WIDTH} {f.HEIGHT}">{body}</svg>' for call, body in calls.items()}


def hops():
    body, at = f.number_line(60, 640, 200, 0, 10, marks=[0, 5, 10])
    return body + f.hop(at(2), at(5), 180, words="+3") + f.hop(at(5), at(9), 180, words="+4", colour=f.B)


def graph():
    body, at = f.plane(120, 50, 420, 210, (-2, 5, 1), (-2, 5, 1), ("timer", "grader"))
    return body + f.line(*at(-2, -1), *at(4, 5), f.A) + f.dot(*at(1, 2), colour=f.B)


def new_names():
    def git(*what):
        return subprocess.run(["git", *what], cwd=f.ROOT, capture_output=True, text=True, check=True).stdout.split()
    changed = git("diff", "--name-only", "--diff-filter=d", "origin/main", "--", "content/figures")
    return sorted({pathlib.Path(n).stem for n in changed + git("ls-files", "--others", "--exclude-standard", "content/figures")})


def page(drawings):
    css = (DESIGN / "tokens.css").read_text(encoding="utf-8")
    css = re.sub(r'url\("(fonts/[^"]+)"\)', lambda m: f'url("data:font/woff2;base64,{base64.b64encode((DESIGN / m[1]).read_bytes()).decode()}")', css)
    cells = "".join(f"<figure>{svg}<figcaption>{html.escape(name)}</figcaption></figure>" for name, svg in drawings.items())
    return ("<!DOCTYPE html><html lang=\"da\"><meta charset=\"utf-8\"><title>Figurer</title><style>" + css
            + "body{margin:12px;font-family:var(--font-read);color:var(--ink);display:grid;grid-template-columns:repeat(auto-fill,minmax(290px,1fr));gap:10px}"
            "figure{margin:0;padding:8px;border:1px solid var(--ink-soft)}figcaption{font-size:14px}svg{display:block;width:100%;height:170px}</style>"
            + cells + "</html>")


def picture(source, target):
    script = ("const {chromium}=require('playwright');(async()=>{const b=await chromium.launch();const p=await b.newPage({viewport:{width:1560,height:900}});"
              "await p.goto('file://'+process.argv[1]);await p.evaluate(()=>document.fonts.ready);await p.screenshot({path:process.argv[2],fullPage:true});await b.close()})()")
    subprocess.run(["node", "-e", script, source, target], check=True)


def main():
    ask = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ask.add_argument("target", type=pathlib.Path)
    ask.add_argument("names", nargs="*")
    ask.add_argument("--new", action="store_true")
    ask.add_argument("--parts", action="store_true")
    asked = ask.parse_args()

    names = new_names() if asked.new else sorted(s.stem for s in f.FOLDER.glob("*.svg") if s.stem.startswith(tuple(asked.names) or ("\0",)))
    drawings = examples() if asked.parts else {n: (f.FOLDER / f"{n}.svg").read_text(encoding="utf-8") for n in names}
    if asked.target.suffix == ".png":
        with tempfile.TemporaryDirectory() as folder:
            source = pathlib.Path(folder) / "sheet.html"
            source.write_text(page(drawings), encoding="utf-8")
            picture(str(source), str(asked.target.resolve()))
    else:
        asked.target.write_text(page(drawings), encoding="utf-8")
    print(f"{len(drawings)} drawings in {asked.target}")


if __name__ == "__main__":
    main()
