"""Writes 12-arbejdsliste.md: which concepts lack a module, and the packages that lead to 1.0.

    pip install rdflib
    python tools/worklist.py

A concept is done when a module teaches it, so nothing is ticked off by hand. The script stops
if a package is missing a concept, holds one twice, or needs something no earlier package builds.
"""

import pathlib
import sys
from collections import Counter

import rdflib

ROOT = pathlib.Path(__file__).resolve().parent.parent
F = rdflib.Namespace("https://example.org/fundament#")

# What the app must be able to do before the content that needs it can be written.
PLATFORM = {
    "P1": ("Prøvet", "App'en tæller *prøvet* efter 5 færdige forsøg (beslutning 29), og emner uden facit kan mærkes i alle fag"),
    "P2": ("Belæg i en tekst", "En svarform, hvor barnet peger på den linje, der viser svaret"),
    "P3": ("Stemmer til fremmedsprog", "Oplæsning på engelsk, tysk og fransk. Den danske stemme kan kun dansk"),
}

# id: (name, platform needed first, concepts). The order inside a package is worked out from the graph.
PACKAGES = {
    "A1": ("Figurer og rum", [], "plane-figurer vinkler linjer tangram areal rumlige-figurer rumfang-kasse"),
    "A2": ("Brøker, decimaltal og store stykker", [], "regne-store-tal gange-store-tal broeker ligevaerdige-broeker gange-broeker decimaltal regne-decimaltal procent"),
    "A3": ("Spil, chance og data", [], "placering labyrinter nim skak-strategi sandhed-og-loegn tabel-diagram chance chance-forsoeg kombinatorik"),
    "A4": ("Mønstre, negative tal og bogstaver", [], "moenstre talfoelger regneregler variable udtryk formler negative-tal regne-negative-tal"),
    "A5": ("Kræfter og rummet", [], "friktion tyngde kraft-maaling kraefter-i-balance flyvning masse-og-tyngdekraft dag-og-nat solsystem tyngdekraft-i-rummet"),
    "A6": ("Energi, strøm og magneter", [], "energi energiformer varmetransport ledere serie-parallel stroem-og-spaending magneter kompas"),
    "A7": ("Materialer, blandinger og ild", [], "materialer materialers-egenskaber ild oploese blandinger skille-blandinger rent-stof nyt-stof massebevarelse"),
    "A8": ("Kroppen", [], "kroppens-dele skelet muskler aandedraet hjerte-og-blod motion udholdenhed haandhygiejne smaa-organismer koekkenhygiejne"),
    "A9": ("Dyr, planter og arv", [], "levesteder foedekaede variation tilpasning livscyklus forplantning arv-lighed naturlig-udvaelgelse plantens-dele aarets-gang"),
    "A10": ("Programmer og opfindelser", [], "hvad-er-teknologi mekanismer opskrift-i-trin input-output sekvens betingelse fejlfinding undre-spoergsmaal finde-behov prototype"),
    "A11": ("Ord og deres betydning", [], "rim stavelser alfabetisk-orden ordbog ordbetydning overbegreber flertydige-ord synonymer-og-modsaetninger foerst-saa-til-sidst"),
    "A12": ("Sætninger og tegn", [], "saetning punktum navneord udsagnsord stedord tillaegsord bindeord udsagnsled udsagnsleddets-plads ledsaetning komma"),
    "A13": ("Kort og steder", [], "set-oppefra kortsignaturer hoejdekurver by-og-land hvor-ting-kommer-fra sten-og-jord"),
    "A14": ("Før i tiden og store fortællinger", [], "foer-og-nu boern-foer familiens-historie gamle-ting hellige-steder hoejtider jesu-fortaellinger nordiske-guder skabelse"),
    "B1": ("Grafer og acceleration", [], "koordinatsystem grafer funktioner proportionalitet lineaere-funktioner fart-graf acceleration"),
    "B2": ("Måle, målestok og sandsynlighed", [], "maale-vinkler enheder maalestok kort-i-maal udfaldsrum sammensat-chance"),
    "B3": ("Tryk, vejr og differentiale", [], "tryk hydraulik vejret-i-dag maale-vejr vind lufttryk remtraek-retning differentiale"),
    "B4": ("Kemiens sprog og batterier", [], "grundstoffer kemiske-symboler periodesystem ioner salte reaktionsskema forbraending redox batteri elektrolyse"),
    "B5": ("Celler og gener", [], "mikroskop celle celledeling dna gener mutation koensceller immunforsvar"),
    "B6": ("Sanser, følelser og hukommelse", [], "sanser dyrs-sanser dyreadfaerd grundsmage synsbedrag opmaerksomhed grundfoelelser foelelser-i-kroppen styre-foelelser huske-leg oevelse andres-blik"),
    "B7": ("Løkker, koder, køkken og værksted", [], "loekke variabel-i-kode hemmelige-koder opskrift skaere-sikkert flette maerke-materialer papir-konstruktion sikker-vaerksted"),
    "B8": ("Forstå en historie", ["P1", "P2"], "lytte begrunde argument genfortaelle hvad-foeler-personen hvad-vil-personen historiens-problem regne-det-ud virkelig-eller-opdigtet laese-med-forstaaelse laese-mellem-linjerne fortaeller synsvinkel fortaelling-opbygning"),
    "B9": ("Bolde, balance og vand", ["P1"], "balancere kaste-gribe loebe-hoppe rulle-klatre drible sparke aflevere frit-rum taktik vandtilvaenning flyde-synke svoemme"),
    "B10": ("Billeder og lyd", ["P1"], "streger farver collage modellere se-billede lyd puls hoej-dyb kraftig-svag instrumenter"),
    "B11": ("Fair, regler og store spørgsmål", ["P1"], "store-spoergsmaal virkeligt-eller-ej liv-og-doed godt-og-ondt retfaerdigt regler-og-love lege-regler boerns-rettigheder faellesskaber hjaelpere bytte"),
    "C1": ("Arv og evolution", [], "arvegang gener-og-evolution antibiotika-resistens"),
    "C2": ("Skrive og undersøge kilder", ["P1", "P2"], "samtale bestemme-sammen fortaelle afsender-og-modtager afsnit finde-oplysninger soege-information kildekritik ord-der-binder-tekst skrive-en-saetning beskrive skrive-til-en-laeser fagtekst rette-sin-egen-tekst skrive-en-historie"),
    "C3": ("Engelsk", ["P1", "P3"], "en-ord-omkring-mig en-tal-og-farver en-hilse en-hoeflig en-sange en-om-mig en-ordstilling en-spoerge en-nutid en-spoergsmaal-do en-samtale"),
    "C4": ("Fransk, tysk og sang", ["P1", "P3"], "fr-kendte-ord fr-hilse fr-lyde ty-ligner-dansk ty-hilse ty-lyde synge-sammen"),
}
WAVES = {"A": "Bølge 1: alle krav er bygget", "B": "Bølge 2: står på bølge 1", "C": "Bølge 3: står på bølge 2"}


def local(node):
    return str(node).split("#")[-1]


graph = rdflib.Graph()
for folder in ("curriculum", "content/modules", "content/dreams"):
    for path in sorted((ROOT / folder).glob("*.ttl")):
        graph.parse(path)
graph.parse(ROOT / "matematik.ttl")

concepts = {local(c) for c in graph.subjects(rdflib.RDF.type, F.Concept)}
label = {local(s): str(o) for s, o in graph.subject_objects(F.label)}
subject = {local(s): local(o) for s, o in graph.subject_objects(F.subject)}
stage = {local(s): local(o) for s, o in graph.subject_objects(F.stage)}
requires = {c: {local(o) for o in graph.objects(F[c], F.requires)} for c in concepts}
taught = {local(o) for o in graph.objects(None, F.teaches)}

dreams = {}
for dream in graph.subjects(rdflib.RDF.type, F.Dream):
    used = set()
    for part in graph.items(graph.value(dream, F.parts)):
        for use in graph.items(graph.value(part, F.uses)):
            used.add(local(graph.value(use, F.concept)))
    dreams[local(dream)] = used


def with_foundation(start):
    found, queue = set(), list(start)
    while queue:
        concept = queue.pop()
        if concept not in found:
            found.add(concept)
            queue.extend(requires[concept])
    return found


on_a_dream = with_foundation(c for used in dreams.values() for c in used)
at_a_start = with_foundation(c for c in concepts if stage[c].endswith("stage-0"))
goal = on_a_dream | at_a_start

home = {}
errors = []
for package, (_, _, members) in PACKAGES.items():
    for concept in members.split():
        if concept not in concepts:
            errors.append(f"{package}: {concept} is not in the graph")
        if concept in home:
            errors.append(f"{package}: {concept} is also in {home[concept]}")
        home[concept] = package
errors += [f"{c} is needed for 1.0 but is in no package" for c in sorted(goal - taught - set(home))]
errors += [f"{home[c]}: {c} is not needed for 1.0" for c in sorted(set(home) - goal)]

needs = {p: set() for p in PACKAGES}
for concept, package in home.items():
    for r in requires.get(concept, ()):
        if r in home and home[r] != package:
            needs[package].add(home[r])
            if home[r][0] >= package[0]:
                errors.append(f"{package}: {concept} needs {r} from {home[r]}, which is not in an earlier wave")
if errors:
    sys.exit("\n".join(errors))


def depth(concept):
    return 1 + max((depth(r) for r in requires[concept]), default=0)


def ordered(some):
    return sorted(some, key=lambda c: (depth(c), label[c].lower()))


def package_order(package):
    return package[0], int(package[1:])


def names(some):
    return ", ".join(f"~~{label[c]}~~" if c in taught else label[c] + ("" if c in on_a_dream else " °") for c in some)


left = goal - taught
out = []
write = out.append
write("# Arbejdsliste frem mod 1.0\n")
write("Skrevet af `tools/worklist.py` ud fra graferne. Ret ikke filen i hånden: et emne er færdigt, når det har et modul, og så kommer det selv af listen.\n")
write("## Helheden\n")
write("| | Emner |\n|---|---|")
write(f"| På kortet | {len(concepts)} |")
write(f"| Har et modul | {len(taught)} |")
write(f"| Mangler til 1.0 | {len(left)} |")
write(f"| Venter til efter 1.0 | {len(concepts - taught - goal)} |\n")
write("```mermaid\nflowchart LR")
for wave, title in WAVES.items():
    count = sum(1 for c in left if home[c][0] == wave)
    write(f'  {wave}["{title}<br/>{count} emner"]')
write('  P["Platform: P1, P2, P3"]\n  V(("1.0"))\n  A --> B --> C --> V\n  P --> B\n  P --> C\n```\n')
write("## Forslag: hvad 1.0 er\n")
write("Grænsen er foreslået og afventer redaktøren. Et emne er med i 1.0, når det opfylder mindst én af de to regler. Alt under det i grafen følger med.\n")
write("| Regel | Hvorfor | Mangler |\n|---|---|---|")
write(f"| Et mål bruger emnet | Vælger et barn racerkører eller dyrlæge, må vejen ikke ende i et tomt emne | {len(on_a_dream - taught)} |")
write(f"| Emnet ligger på fagets første trin | Alle {len(set(subject.values()))} fag kan åbnes og har noget i | {len(at_a_start - taught)} |")
write(f"| Mindst én af dem | | {len(left)} |\n")
write("Ny matematik skal også indgå i en kobling (K6). Koblingerne kommer oveni og er ikke talt med.\n")
write("## Mål: hvor langt er vejen?\n")
write("| Mål | Emner på vejen | Mangler |\n|---|---|---|")
for dream in sorted(dreams, key=lambda d: len(with_foundation(dreams[d]) - taught)):
    way = with_foundation(dreams[dream])
    write(f"| {label[dream]} | {len(way)} | {len(way - taught)} |")
write("\n## Platformen først\n")
write("| # | Hvad | Uden det |\n|---|---|---|")
for key, (name, text) in PLATFORM.items():
    waiting = sorted((p for p in PACKAGES if key in PACKAGES[p][1]), key=package_order)
    write(f"| {key} | **{name}.** {text} | Venter {', '.join(waiting)} |")
write("\n## Pakkerne\n")
write("Pakker i samme bølge kan bygges samtidig. Emnerne i en pakke står i den rækkefølge, de skal bygges. ° er med på grund af fagets første trin og bruges ikke af et mål.\n")
for wave, title in WAVES.items():
    write(f"### {title}\n")
    write("| Pakke | Emner | Står på |\n|---|---|---|")
    for package in sorted((p for p in PACKAGES if p[0] == wave), key=package_order):
        name, platform, members = PACKAGES[package]
        members = ordered(members.split())
        before = platform + sorted(needs[package], key=package_order)
        write(f"| **{package} {name}** ({sum(c not in taught for c in members)}) | {names(members)} | {', '.join(before) or '-'} |")
    write("")
write("## Alt, der mangler, fag for fag\n")
write("**Fed** er med i 1.0. Resten venter.\n")
write("| Fag | På kortet | Har modul | Mangler til 1.0 | Venter |\n|---|---|---|---|---|")
by_subject = sorted(set(subject.values()), key=lambda s: label[s])
for s in by_subject:
    own = {c for c in concepts if subject[c] == s}
    write(f"| {label[s]} | {len(own)} | {len(own & taught)} | {len(own & left)} | {len(own - taught - goal)} |")
write("")
for s in by_subject:
    write(f"### {label[s]}\n")
    own = {c for c in concepts - taught if subject[c] == s}
    for step in sorted({stage[c] for c in own}, key=lambda x: int(x.rsplit("-", 1)[1])):
        line = ", ".join(f"**{label[c]}**" if c in goal else label[c] for c in ordered(c for c in own if stage[c] == step))
        write(f"- *{label[step]}:* {line}")
    write("")
(ROOT / "12-arbejdsliste.md").write_text("\n".join(out).rstrip() + "\n", encoding="utf-8")
print(f"{len(left)} concepts left to 1.0 in {len(PACKAGES)} packages:", dict(Counter(home[c][0] for c in left)))
