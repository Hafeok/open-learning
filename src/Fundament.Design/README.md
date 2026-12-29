# Designsystemet

Fundament har fart på og viser én tanke ad gangen. Fagets farve fylder skærmen, det, man skal tænke over, ligger på et hvidt kort, og nederst ligger altid det, tanken står på.

Alt, der bestemmer, hvordan Fundament ser ud, ligger her. App'en bruger det herfra, og figurerne tegnes med de samme farver. Byg ikke noget igen, der findes: se først på siden `/design`.

```mermaid
flowchart LR
  T[tokens.css: farver, mål, skrift] --> C[components.css]
  C --> K[Components: ikoner, knapper, sten, svarformer]
  K --> A[Fundament.App: skærme, der kender barnets fremskridt]
  T --> F[tools/figures: farver og dele til figurer]
  F --> S[content/figures: svg]
  S --> K
```

| Jeg skal | Så brug |
|---|---|
| Se alt, der findes | `dotnet run --project src/Fundament.App`, og åbn `http://localhost:5080/design` |
| Lave en skærm | Komponenterne i `Components/`. Skærme ligger i `src/Fundament.App/Pages` |
| Tegne en figur | `tools/figures`. Se [Figurer](#figurer) |
| Bruge en farve eller et mål | Et navn fra `wwwroot/tokens.css`, aldrig en fast værdi |

**Hvad hører til her?** Det, der kan vises uden at kende et barns svar. `ConceptStone` tegner en sten i en tilstand. `ConceptNode` i app'en slår op, hvilken tilstand stenen har for barnet.

## Helheden

| Lag | Hvad det bestemmer | Eksempel |
|---|---|---|
| Fag | Farve på hele skærmen, og tegn | Kemi er lilla med en kolbe |
| Fagfamilie | Form | Naturen har to runde hjørner |
| Tilstand | Fyld og kant | Mestret er fuld farve med flueben |
| Del | `part-a` og `part-b` | *24 tænder* har samme farve i figur og tekst |
| Fundament | `bedrock`, altid nederst | *Udveksling* står på *Tandhjul* og *Forhold* |

Lagene blandes ikke. En fagfarve bruges aldrig inde i en figur, og en delfarve bruges aldrig på kortet.

## Fem regler

1. **Vis kun det, der forklarer.** Kan figuren undværes, uden at tanken bliver sværere, så fjern den. Det eneste pynt er fagets farve, de tre fartstriber og logoet, og de ligger altid uden for kortet.
2. **Vis først tingen, så figuren, så tegnet.** Fold de første trin sammen, når barnet kan det.
3. **Samme farve betyder samme del.** Højst to delfarver i en figur. `part-b` er også understreget, så farven aldrig står alene.
4. **Barnet styrer tempoet.** Intet bevæger sig eller taler af sig selv. Ét tryk er ét skridt. Det, der kan bevæge sig, kan barnet selv trække i.
5. **Vejen ned er altid synlig.** Fundamentet ligger nederst på alle opgaver. Intet er låst.

## Farver

Hvert fag har sit eget tema, klassen `theme-<fagets id>`. Familien giver formen, klassen `shape-family-<familie>`.

```css
.theme-Kemi { --c: #8a3fc4; --e: #863abf; --t: #f0e3fe; --on: var(--on-subject); }
```

`--c` er den fulde farve, `--on` er tekst på den, `--e` er kant og tekst på lyst, og `--t` er den lyse flade. I Blazor giver `SubjectTheme.Of(fag)` både farve og form.

| Familie | Form |
|---|---|
| Sprog | Rund |
| Matematik | Firkant |
| Naturen | To runde hjørner |
| Mennesker | Rund foroven |
| Hænder og krop | Rund forneden |

- En skærm, der hører til et fag, har fagets fulde farve i toppen og fagets tegn. I modul og opgave fylder farven hele skærmen. En skærm uden fag har `bedrock` i toppen.
- Figurer, tekst og svar ligger på hvide kort (`surface`), aldrig direkte på fagets farve, fordi farver i en figur betyder noget andet.
- Knapper skifter farve efter det, de ligger på: `.f-on-colour` på et fags farve og `.f-on-bedrock` på fundamentet. Brug `--button` og `--go`, aldrig en fast farve.
- `.f-striped` og `<Stripes />` giver fartstriberne. De er lysere end faget bag mørk tekst og mørkere bag hvid, så teksten altid kan læses. Testen måler det.
- Farven står aldrig alene. Tegnet er altid med.
- Et nyt fag får en linje i `tokens.css`. `SubjectThemeTests` måler kontrast, afstand til de andre fag, rød-grøn farveblindhed og afstand til farver med betydning.
- `correct` er den eneste farve for rigtigt. Der er ingen farve for forkert.
- Der er kun ét tema, lyst.

## Logo

En hjerne med tre fartstriber. `<Logo />` er til en flade i `bedrock`, og `<Logo IsIcon />` har sin egen flade og færre streger, så den kan læses, når den er lille. App-ikonet i `src/Fundament.App/wwwroot` (`icon.svg`, `icon-180.png`, `icon-512.png`) er den samme tegning. Logoet er et mærke, ikke en figur, der taler til barnet.

## Skrift

Andika bruges overalt. Den er lavet til nye læsere, og filen ligger i systemet, så den virker uden net.

- Ny profil starter med `read-large`. Skift til `read-medium`, når barnet læser flydende.
- Linjer er højst `measure` lange. Venstrestil altid, og brug ikke versaler eller kursiv.
- Ingen tekst til børnene er mindre end `label`. `adult` er kun til forældresiden.

## Kortet

Kortet har tre højder. Barnet starter tæt på og går selv udad. Hele grafen vises aldrig som ét net af streger.

| Højde | Skærm | Viser |
|---|---|---|
| Koncept | `ConceptPage` | Ét koncept, det, det står på, og det, der bygger videre |
| Fag | `SubjectMapPage` | Trin som lag, spor som kolonner, ét koncept pr. sten |
| Verden | `WorldPage` | Alle fag i fem familier, og dyrene, grundstofferne og kalejdoskopet |

- En fagside begynder med *Næste skridt*: højst fem billeder på en linje, det første størst. Hvert modul åbner med sit spørgsmål, så her står kun navnet. *Vis alle* fører til alle kort med spørgsmål.
- `ConceptMap` er vejen til ét mål. Den bruges, når barnet har valgt et.
- Et koncept uden modul er *på tegnebrættet*. Det kan besøges, men ikke startes. Så er kortet stort fra første dag uden at love noget, der ikke virker.

## Forsiden og vejen gennem et modul

| Komponent | Viser |
|---|---|
| `SubjectWheel` | Et hjul med en tand til hvert fag. Faget ved pilen er valgt, giver skærmen farve og stiller et spørgsmål |
| `LessonTrack` | Vejen gennem forklaringen: en cirkel er noget at se på, og en firkant er noget at prøve |

- Hvert trin har én rød knap, og den fører frem. Den har fokus, når et nyt trin begynder, så Enter er nok.
- Teksten i et trin må aldrig skubbe knappen ud af skærmen. Er den lang, får `main` klassen `is-wordy`, og kortet bliver bredere. På en telefon bliver rækken med knapper stående ved den nederste kant.
- Den, der er kommet ned for at få hjælp, har en knap med navnet på det, barnet kom fra. En pil alene er altid ét trin tilbage.

## Rumlig tænkning

Nogle tænker bedst i former. De får plads her, uden at de andre får det sværere: konceptet er det samme, kun måden at svare på er en anden.

| Koncept | Svar med tal | Svar med figur |
|---|---|---|
| Gange | Skriv 12 | Fyld 12 felter i lige lange rækker (`GridTask`) |
| Tandhjul | Skriv antal omgange | Sæt pile på alle hjul (`GearTask`) |

- **Se det for dig først.** Lad figuren stå stille, til svaret er givet. Det er arbejdet i hovedet, der træner.
- **Sværere betyder mere form, ikke mere tekst.** Flere hjul, en ny vinkel, en åben opgave.
- **Tilbyd det til alle.** Skiftet mellem tal og figur er barnets eget valg og følger aldrig en test eller en profil.
- **Hold sproget med.** Oplæsning og ord ved figuren er lige så vigtige for den, der er stærk i former.

## Sprog

- Korte sætninger, der også fungerer læst højt. Tanken må gerne være svær.
- Sig, hvad der sker: *Det lille hjul drejer 4 gange.* Skriv ikke *Flot klaret!*
- Forkert svar hedder *Ikke endnu*.
- Åbn et modul med et ægte spørgsmål: *Hvorfor kører cyklen hurtigere i et højt gear?*

## Tryk, træk og bevægelse

- Alt, der kan trykkes på, er mindst `target` stort, med `space-2` imellem. Målet er 2 cm på skærmen, så mål efter med lineal.
- Alt, der kan trækkes, kan også løses med to tryk. Et træk rammer inden for `snap`.
- Tastaturfokus er en ring på 4 px i `ink`, og i `on-bedrock` på mørk bund.
- Animer kun `transform` og `opacity`. Brug hverken filtre, slør eller bløde skygger, for det skal køre på en Raspberry Pi.
- En knap er en klods med en hård kant forneden (`box-shadow` uden slør). Et tryk skubber den ned.
- Et tryk på en grå *Svar* viser, hvad der mangler: det første tomme sted får en rød kant (`is-missing`) i halvandet sekund.
- To tryk på vejen frem inden for 0,3 sekund er ét tryk (`data-once`), så ingen springer et trin over.
- Faghjulet drejer kun, når barnet trækker, trykker på en tand, bruger piletasterne eller slår med terningen. Det standser altid ved et fag. Er bevægelse slået fra på enheden, hopper det.

## Skærme

| Skærm | Trykflade | Opgavens layout |
|---|---|---|
| Skærm med mus og tastatur | `target`, 76 px | Figur ved siden af svaret, højst 1440 px bredt |
| iPad på langs | `target-touch`, 104 px | Figur ved siden af svaret |
| iPad på højkant | `target-touch`, 104 px | Figur over svaret |

- Skiftet til touch sker selv i `components.css`. Skriv aldrig 76 eller 104 i en komponent.
- Sæt skaleringen i styresystemet på en højopløst skærm, til en trykflade måler cirka 2 cm. En 4K-skærm på 27 tommer skal typisk have 150 til 200 %.
- iPad mini har mindre punkter. Der bliver en trykflade cirka 1,6 cm, og ned til 1,4 cm på langs med browserens bjælke synlig.
- Alt skal kunne bruges både uden mus og uden touch.

## Ikoner

Børnenes knapper er ikoner uden tekst. Samme handling har samme ikon overalt, og et ikon betyder kun én handling på samme skærm. Navnet ligger i `aria-label` og bliver sagt højt, når en finger hviler på knappen.

| Ikon | Handling |
|---|---|
| `look` | Se hvordan |
| `try` | Til opgaven, Prøv selv |
| `hint` | Et vink |
| `play` | Gå i gang, Sæt i gang (en levende figur) |
| `next`, `back` | Næste, Tilbage |
| `check`, `not-yet` | Svar og rigtigt, Ikke endnu |
| `retry` | Prøv igen |
| `another` | En anden opgave, En opgave til |
| `die` | Vis andre, Vis mig noget nyt, Nyt glas |
| `down` | Gå et skridt ned (med konceptets navn) |
| `up` | Videre til det næste koncept |
| `built` | Se, hvad du har bygget |
| `source` | Hvor ved vi det fra? |
| `map` | Kortet, Hele kortet, Hele træet |
| `tree` | Mit træ |
| `goal` | Vælg som mål, Nyt mål |
| `home` | Hjem |
| `whole` | Alle fag |
| `animals` | Alle dyr, Dyrenes stamtræ |
| `person` | Skift |
| `number`, `figure` | Svar med tal, Svar med figur |
| `smaller`, `larger` | Mindre tal, Større tal |
| `more`, `less` | Vis alle og Vis flere (med antal), Flere spejlbilleder, Færre spejlbilleder |
| `pencil` | På tegnebrættet |
| `speaker` | Læs op |
| `delete` | Slet |
| `slice` | Se det ægte stykke |
| `turn`, `pause` | Drej, Stop |
| `erase` | Visk ud |
| `paper`, `clear` | Papir, Gennemsigtig plast |

- Et fag har sit tegn under sit id, fx `Kemi`.
- `down` og `up` følger fundamentet: ned til det, der bærer, og op til det næste.
- En puslebrik er altid en opgave: `try` er vejen til opgaverne, og `another` er en anden opgave.
- Oplæsning er altid en gul, rund knap (`SpeechButton`). Den har samme farve som ordet, der bliver læst op.
- `die` er altid *noget andet*, men aldrig en opgave. `next` er altid videre i rækkefølgen.
- Ikoner er runde streger på 2,6 i et felt på 24. Ingen emoji. Et nyt tegnes i `Icon.razor` og skrives i tabellen. Knappens navn skal stå i `ButtonNames.cs`, så det får en lydfil.

## Figurer

- Figurer er SVG med rigtige proportioner. Et tandhjul med 24 tænder har 24 tænder.
- Etiketter står på eller ved delen, aldrig i en liste ved siden af.
- Højst to dele, `A` og `B`, og de samme dele står som `{a:…}` og `{b:…}` i teksten.
- Reglerne står i [11-indholdsspecifikation.md](../../11-indholdsspecifikation.md#figur).

De tegnes med `tools/figures`, som kun bruger Python. Et modul får sit eget lille script. Læg det uden for repoet, for det er svg-filen, der er indholdet:

```python
import sys; sys.path.insert(0, "tools/figures")
from figures import *
from parts import *

figure("lever-balance", "En vippe i balance med en kasse på 3 kilo på hver side",
       ground(290), shape([(350, 220), (320, 287), (380, 287)]), line(110, 216, 590, 216, width=8),
       crate(180, 132, colour=A), crate(500, 132, colour=B), label(220, 110, "3 kg", A), label(540, 110, "3 kg", B))
card("thing-magnet", magnet(80, 52, 120, 40))
```

| Fil | Indhold |
|---|---|
| `figures.py` | Farver og former, pile, etiketter, tallinje, koordinatsystem, hop, tabel og trin. `figure` og `card` kontrollerer og skriver filen. `reuse` henter en tegning, der findes |
| `parts.py` | Ting, der går igen: person, sol, flamme, glas, tandhjul, batteri, magnet, ur og flere |
| `sheet.py` | Viser figurer side om side i app'ens farver og skrift |

```bash
python3 tools/figures/sheet.py /tmp/ark.png --parts   # alle dele, og hvordan de kaldes
python3 tools/figures/sheet.py /tmp/ark.png --new     # de figurer, der ikke er på main endnu
python3 tools/figures/sheet.py /tmp/ark.html magnet   # dem, der begynder med magnet
```

Skal et andet modul også bruge din del, så flyt den til `parts.py`, og giv den et eksempel i `sheet.py`. Dyr og ting, der er tegnet, ligger i `content/figures`: kig dér, før du tegner en ko.

### Levende figurer

En levende figur er en almindelig svg, der også siger, hvordan dens dele bevæger sig. Ét tal styrer det hele. Tænk på det som event sourcing for en tegning: tallet er positionen i strømmen, og hver del er en projektion af det.

```mermaid
flowchart LR
  K[Knappen i tegningen] --> T((Ét tal))
  S[Skyderen] --> T
  P[Sæt i gang] --> T
  T --> D1[Hjul 1 drejer]
  T --> D2[Hjul 2 drejer den anden vej]
  T --> D3[Tallet tæller tænder]
```

```python
live_figure("gears-example", "To tandhjul", 0, 360,
            live(gear(200, 150, 12, 2, A), turn={0: 0, 360: 360}, around=(200, 150), grip=(200, 90)),
            live(gear(368, 150, 9, 2, B), turn={0: 0, 360: -480}, around=(368, 150)), loop=True)
```

| I Python | I svg'en | Betydning |
|---|---|---|
| `live_figure(…, low, high)` | `data-live="0,360"` på `<svg>` | Hvor langt tallet går |
| `start`, `step`, `time` | `data-start`, `data-step`, `data-time` | Hvor det begynder, hele skridt, og hvor mange sekunder knappen tager |
| `loop` | `data-loop` | Det går rundt for altid. De to ender skal se ens ud |
| `spring` | `data-spring` | Det hopper tilbage, når barnet slipper |
| `move` | `data-move="0:0,0 10:120,0"` | Et spor: ved 0 er delen flyttet 0,0, ved 10 er den flyttet 120,0. Lige linjer imellem |
| `turn`, `size`, `around` | `data-turn`, `data-size`, `data-around` | Drejning i grader med uret og størrelse, omkring et punkt |
| `show=(2, 5)` | `data-show="2,5"` | Er der fra 2 op til, men ikke med, 5 |
| `way=1`, `way=-1` | `data-way` | Er der, mens tallet vokser eller falder. Så passer *med uret*, også når barnet trækker baglæns |
| `counter(…)` | `data-count`, `data-decimals` | Et tal, der tæller med |
| `grip=(x, y)` | `data-grip` | En knop, man kan trække i. Kun på en del med `move` eller `turn` |
| `phase=.25` | `data-phase` | Delen er en kvart omgang foran de andre |

- Tegningen i filen viser starten. Derfor virker figuren også på et kort og i en opgave, hvor den står stille.
- Ved en opgave bliver figuren først levende, når svaret er rigtigt. Før ville den give svaret.
- `sample` laver et spor af en kurve. `js/live.js` er det eneste, der læser felterne, og `LiveFigure` i testene kontrollerer dem.

## Det bruger vi ikke

Point, badges, stjerner som belønning, nedtælling, hængelås, ranglister, klassetrin og sammenligning mellem profiler.

## Når du ændrer noget

| Nyt | Gør sådan | Test, der holder øje |
|---|---|---|
| Fag | En linje i `tokens.css` og et tegn i `Icon.razor` | `SubjectThemeTests` |
| Komponent | En fil i `Components/`, css i `components.css` og et eksempel på `DesignPage.razor` | `DesignSystemTests` |
| Opgaveform | En komponent, en gren i `TaskAnswer.razor` og et eksempel | `DesignSystemTests` |
| Ikon | `Icon.razor`, listen `Signs` og tabellen her | `DesignSystemTests` |
| Figurdel | `parts.py` og `sheet.py` | `tools/figures/test_figures.py` |

`Figure` viser en tegning ved navn og henter den først, når den skal ses. Uden tegning viser den sit eget indhold.

En komponent, der skal bruge noget fra app'en, spørger gennem `IFigures`, `IVoice` eller `Gestures`. Projektet kender aldrig `Fundament.App`.

`/design` er kun med i en udviklingsudgave. Eksemplerne er ikke godkendte opgaver, så siden bliver ikke udgivet.
