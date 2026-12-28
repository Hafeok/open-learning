"""python3 -m unittest discover tools/figures"""

import pathlib
import tempfile
import unittest
import xml.etree.ElementTree as xml

import figures as f
import parts as p
import sheet


class Figures(unittest.TestCase):
    def setUp(self):
        folder = tempfile.TemporaryDirectory()
        self.addCleanup(folder.cleanup)
        self.addCleanup(setattr, f, "FOLDER", f.FOLDER)
        self.addCleanup(f.written.clear)
        f.FOLDER = pathlib.Path(folder.name)

    def test_every_example_is_svg_in_the_colours_of_the_design(self):
        f.FOLDER = f.ROOT / "content" / "figures"
        for call, svg in sheet.examples().items():
            with self.subTest(call):
                xml.fromstring(svg)
                f.check("example", svg)

    def test_every_part_has_an_example(self):
        f.FOLDER = f.ROOT / "content" / "figures"
        calls = " ".join(sheet.examples())
        parts = [name for name, what in vars(p).items() if getattr(what, "__module__", "") == "parts" and not name.startswith("_")]
        self.assertEqual([], [name for name in parts if f"{name}(" not in calls])

    def test_a_figure_says_what_one_sees(self):
        f.figure("new-figure", "En \"rød\" kasse", p.crate(10, 10))
        svg = xml.parse(f.FOLDER / "new-figure.svg").getroot()
        self.assertEqual("En \"rød\" kasse", svg.get("aria-label"))
        with self.assertRaises(ValueError):
            f.figure("other-figure", "", p.crate(10, 10))

    def test_a_card_has_no_label(self):
        f.card("new-card", f.dot(10, 10))
        self.assertEqual("true", xml.parse(f.FOLDER / "new-card.svg").getroot().get("aria-hidden"))

    def test_what_breaks_the_rules_is_refused(self):
        for name, body in {
            "Vippe lang": f.dot(1, 1), "fixed": f.dot(1, 1, colour="#ff0000"), "hue": f.dot(1, 1, colour="var(--hue-red)"),
            "missing": f.dot(float("nan"), 1),
        }.items():
            with self.subTest(name), self.assertRaises(ValueError):
                f.card(name, body)
        f.card("colour-red", f.dot(1, 1, colour="var(--hue-red)"))
        f.card("words", f.text(1, 1, "nan #123456"))

    def test_a_figure_that_moves_is_drawn_as_it_is_at_the_start(self):
        f.live_figure("living", "En prik", 0, 10, f.live(f.dot(0, 0), move={0: (0, 0), 10: (100, 0)}, grip=(0, 0)),
                      f.live(f.dot(0, 0), turn={0: 0, 10: 90}, around=(5, 5), phase=.5), f.live(f.dot(0, 0), show=(3, 9)),
                      f.live(f.dot(0, 0), way=-1), f.counter(0, 0, {0: 0, 10: -5}, after=" m", decimals=1), start=4)
        svg = xml.parse(f.FOLDER / "living.svg").getroot()
        parts = [e for e in svg if e.tag == "g"]
        self.assertEqual("0,10", svg.get("data-live"))
        self.assertEqual("translate(40 0)", parts[0].get("transform"))
        self.assertEqual("rotate(81 5 5)", parts[1].get("transform"))
        self.assertEqual(["visible", "hidden"], [p.get("visibility") for p in parts[2:]])
        self.assertEqual("−2,0 m", "".join(svg.find("text").itertext()))

    def test_a_curve_becomes_a_track(self):
        self.assertEqual({0: 0, 1: 1, 2: 4}, f.sample(lambda v: v * v, 0, 2, 2))

    def test_a_name_is_drawn_once(self):
        f.card("twice", f.dot(1, 1))
        with self.assertRaises(ValueError):
            f.card("twice", f.dot(1, 1))

    def test_numbers_are_written_as_in_the_texts(self):
        self.assertEqual(["2000", "25.000", "−3", "0,7", "?"], [f.shown(v) for v in (2000, 25000, -3, .7, "?")])

    def test_a_gear_has_the_teeth_it_is_given(self):
        corners = p.gear(0, 0, 24).split('d="')[1].split('"')[0].count("L") + 1
        self.assertEqual(24, corners / 4)

    def test_part_b_is_underlined(self):
        self.assertIn("underline", f.text(0, 0, "b", f.B))
        self.assertNotIn("underline", f.text(0, 0, "a", f.A))


if __name__ == "__main__":
    unittest.main()
