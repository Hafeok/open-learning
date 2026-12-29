# Udvikling

Hvordan du starter app'en og kører testene, står i [README](../README.md#kør-den-selv).

## Tilføj indhold

Reglerne for emner, moduler, opgaver og figurer står i [11-indholdsspecifikation.md](../11-indholdsspecifikation.md). Læs den, før du skriver.

1. Læg et emne i `curriculum/` og et modul i `content/modules/`. Byggeriet finder selv filen.
2. Kør `dotnet test`. Kendte fejl, der venter på redaktøren, står i lister i `ContentGraphTests.cs`. Ret indholdet, og slet linjen i samme pull request.
3. Åbn en pull request, der kun har indhold. Redaktøren læser og godkender den.

### Tegn figurerne

Farver, former og ting, der går igen, ligger i `tools/figures`. Se [Figurer](../src/Fundament.Design/README.md#figurer) i designsystemet.

### Få et modul læst igennem

`laerer` er en agent til Claude Code. Den er lærer med speciale i børn og unge med høj IQ, og den ser det, testene ikke kan: et *hvorfor*, der stopper for tidligt, et vink, der røber svaret, og en opgave med to rigtige svar. Den foreslår også nye trin, opgaver og moduler. Den retter og godkender aldrig noget. Den køres altid på nye og ændrede moduler, før deres pull request vises til redaktøren.

```text
Lad laerer gennemgå Tandhjul
Lad laerer finde de tre moduler, vi bør lave næste gang
```

Den står i [.claude/agents/laerer.md](../.claude/agents/laerer.md). Kontrollér dens fund, før du retter efter dem, især dem, der er mærket *skøn* eller *mangler kilde*.

### Få appen prøvet for brugervenlighed

`brugervenlighed` er en agent til Claude Code. Den åbner appen på iPad, telefon og skærm, går vejene igennem med tryk, som et barn, der ikke læser endnu, og går en liste med kendte fejl igennem. Den køres, når en skærm eller en vej gennem appen er ny eller ændret. Den foreslår kun.

```text
Lad brugervenlighed gennemgå ændringen
Lad brugervenlighed gå hele appen igennem
```

Den står i [.claude/agents/brugervenlighed.md](../.claude/agents/brugervenlighed.md). Snubler nogen over noget, den ikke fandt, så får dens liste en ny række, eller testene får en ny prøve.

Den måler med et script, som også kan bruges alene, mens app'en kører. Det giver billeder og en tabel over det, øjet springer over: knapper under kanten, for små trykflader, tekst, der er brudt, og knapper, der ikke kan sige deres navn:

```bash
node tools/usability/look.mjs /tmp/look                            # alle skærme på fire enheder
node tools/usability/look.mjs /tmp/look --device=ipad fag/Matematik # én skærm på én enhed
```

Det er Chromium, så Safari på iPad skal stadig prøves i hånden.

### Ny opgaveform

En ny form er en ny record i `LearningTask.cs`, en gren i `ContentPackage`, en shape med formens regler og en med dens felter, en svarkomponent i `Fundament.Design` med en gren i `TaskAnswer` og et eksempel på siden `/design` og en linje i specifikationen. En test fejler, hvis specifikationen mangler et felt. Barnet kan gå tilbage til et svar, så en form skal kunne læse sit eget svar fra loggen igen (`CanShow`).

Et trin kan pege på opgaver med `then`. `Lesson` lægger trin og opgaver på én vej, og `ModulePage` går ad den. Opgaver uden for vejen kommer til sidst.

En figur med `data-live` kan barnet trække i. Se [Levende figurer](../src/Fundament.Design/README.md#levende-figurer).

Et trin i en forklaring kan have `cells` og `side` i stedet for en `figure`. Så er det et spejl, barnet kan prøve: det, barnet fylder på den ene side, kommer også på den anden. Med `degrees` er det i stedet et kalejdoskop med den vinkel mellem spejlene. Det tegnes med WebGL 2 i `kaleidoscope.js`, og det samme kalejdoskop har sin egen side, `/kalejdoskop`. Med `word` og `sheet` er det et ark med et ord foran ét spejl. Barnet kan vende arket og skrive sit eget ord, som aldrig bliver gemt.

Valget af tal eller figur huskes pr. profil og talstørrelsen pr. koncept og profil (beslutning 28 og 47).

## Oplæsning

Teksterne læses op af færdige lydfiler i `content/speech`. De hentes i baggrunden og virker uden netværk. En voksen kan slå lyden til et fag fra. En lydfil er navngivet efter sin tekst, så en ændret tekst har ingen lyd, før der er lavet en ny.

```bash
dotnet run tools/speech.cs               # viser de tekster i modulerne, der mangler lyd
dotnet run tools/speech.cs -- --animals  # også dyr og grene i stamtræet
dotnet run tools/speech.cs -- --elements # også stofferne i det periodiske system
```

Stemmen er Nic fra den danske model [Røst v3](https://huggingface.co/CoRal-project/roest-v3-chatterbox-500m) (OpenRAIL). Engelsk, tysk og fransk har hver sin stemme, og ordene mærkes i teksten (regel T12 i [11-indholdsspecifikation.md](../11-indholdsspecifikation.md)):

| Sprog | Stemme | Model |
|---|---|---|
| Dansk | Nic | Røst v3 |
| Engelsk, britisk | Emma | [Kokoro](https://huggingface.co/hexgrad/Kokoro-82M) (Apache 2.0) |
| Tysk | Thorsten | [Piper](https://huggingface.co/rhasspy/piper-voices) (stemmen er CC0) |
| Fransk | Siwis | [Kokoro](https://huggingface.co/hexgrad/Kokoro-82M) (Apache 2.0) |

`tools/speech.py` skifter selv mellem dem. Modellerne kører på maskinen selv og får kun teksten:

```bash
uv run tools/speech.py                   # laver lyd til de tekster, der mangler
uv run tools/speech.py --animals         # også stamtræet
```

Hver sætning indtales op til fem gange, og en talegenkendelse vælger den, der ligger tættest på teksten. Til sidst vises de sætninger, der bør høres igennem af et menneske. Uden grafikkort bliver det til cirka fire sætninger i minuttet på fire kerner. Lyden er indhold og skal i sin egen PR.

Mangler der meget, kan GitHubs maskiner dele arbejdet: start `record` i `.github/workflows/record.yml` i hånden. Hver maskine tager sin del med `--share`, og resultatet lægges i en branch, `recordings/<nummer>`, som ikke er godkendt endnu.

Mangler lyden til en tekst, bruger app'en en dansk stemme på enheden, aldrig en på nettet. En enkelt lyd, fx `/s/`, og tekst med fremmede ord siges kun af en lydfil. Er der heller ingen dansk stemme, er højttaleren skjult ved den tekst. På Ubuntu:

```bash
sudo apt install speech-dispatcher speech-dispatcher-espeak-ng
chromium --enable-speech-dispatcher http://localhost:5080
```

Siden *Forældre* viser, hvilken stemme den fandt.
