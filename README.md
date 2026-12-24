# Fundament

Fri læring uden begrænsninger, for alle børn og unge. Bygget til hurtige hjerner: hele emnet bliver forklaret, og ingen detalje er udeladt, fordi det er børn. Hvorfor den findes, står i `00-hvorfor.md`.

Den kører lokalt i browseren, og hvert koncept viser, hvilket fundament det står på.

```mermaid
flowchart LR
  T[matematik.ttl, curriculum og content] --> P[ContentPackage]
  P --> G[ConceptGraph: dybde, fundament]
  E[(Varve i IndexedDB: svar, mål, startniveau)] --> R[Progress: kendt, mestret, åben]
  G --> R --> S[Skærme i Blazor]
```

| Mappe | Indhold | Hvem godkender |
|---|---|---|
| `matematik.ttl`, `curriculum/` | Koncepter, én fil pr. fag | Forældre |
| `content/` | Moduler, opgaver og figurer. Alt, der ligger her på main, kommer med i app'en | Forældre |
| `src/Fundament.Domain` | Graf, projektioner, events, lager. Kender ikke browseren | - |
| `src/Fundament.App` | Blazor WebAssembly, uden server | - |
| `tools/` | Lydfiler til oplæsning og lister over manglende lyd, stamtræets arter ud fra NCBI Taxonomy og kontrol af det periodiske system | - |
| `server/` | Ét script, der gør en Ubuntu-server og enhederne klar | - |
| `tests` | Enhedstest og indholdets SHACL og facit. `tests/e2e` prøver app'en i Chromium | - |

Alt måles mod `00-hvorfor.md`. Beslutninger og model står i `01-domaenemodel.md`, `02-beslutninger.md` og `03-foerste-version.md`. Kontrakten for indhold står i `11-indholdsspecifikation.md`.

## Kør den på hjemmenetværket

```mermaid
flowchart LR
  M[main] -->|tests er grønne| P[branch published]
  P -->|serveren henter hvert 10. minut| S[Ubuntu-server<br/>https://fundament.local]
  S -->|app og indhold| I[iPad]
  S -->|app og indhold| R[Raspberry Pi]
```

Pilene går kun én vej. Serveren får aldrig noget om børnene, og den skriver ingen adgangslog.

| Trin | Hvor | Hvad |
|---|---|---|
| 1 | Serveren, én gang | `sudo bash server/fundament.sh server` |
| 2 | Routeren, én gang | Giv serveren en fast IP-adresse |
| 3 | Hver iPad, én gang | Åbn `http://<serverens-ip>` i Safari, og følg siden |
| 4 | Hver Ubuntu-enhed, én gang | `bash server/fundament.sh enhed <serverens-ip>` som den bruger, børnene er logget ind med |

- Brug altid `https://fundament.local`, også på selve serveren. Browseren gemmer fremskridtet pr. adresse. Navnet må derfor ikke ændres efter første brug.
- Er der allerede fremskridt på `localhost:5080`, så flyt det med eksport og import.
- Tag en kopi af `/var/lib/fundament/ca`. Med den kan en ny server overtage, uden at enhederne skal godkende et nyt certifikat.
- Fejlsøgning: `systemctl status fundament-web` og `journalctl -u fundament-update`.

## Kør den fra koden

```bash
sudo apt install dotnet-sdk-10.0
dotnet run --project src/Fundament.App
```

På Windows: `winget install Microsoft.DotNet.SDK.10` i stedet for den første linje.

Åbn `http://localhost:5080` i Chromium. Hold fast i den adresse: browseren gemmer fremskridtet pr. adresse.

### Offline og nyt indhold

| Hvad | Hvornår skifter det | Hvor ligger det |
|---|---|---|
| Indhold | Hentes ved hver åbning, hash kontrolleres, og alt skifter samlet ved næste skærm | Cache Storage, fundet på hash |
| App'en | Hentes i baggrunden og slår igennem, når alle vinduer har været lukket | Service worker, kun i den udgivne app |
| Fremskridt | Aldrig af en opdatering | Varve i IndexedDB |

Kan det nye ikke bruges (forkert hash, nyere `schema`, ingen forbindelse), bliver det gamle. Siden *Forældre* viser, hvordan det gik.
Byggeriet finder selv filerne og skriver `manifest.json` med hver fils hash. Listen ligger ikke i repoet, så to nye moduler støder aldrig sammen i den. Indholdets version er udregnet af filerne.

```bash
dotnet publish src/Fundament.App -o artifacts/site   # artifacts/site/wwwroot er hele siden
```

Værten skal svare med `index.html` på ukendte stier og bruge https. Uden https har browseren hverken service worker eller cache.

### Dansk oplæsning

Teksterne læses op af færdige lydfiler i `content/speech`. De hentes i baggrunden og virker uden netværk. En lydfil er navngivet efter sin tekst, så en ændret tekst har ingen lyd, før der er lavet en ny.

```bash
dotnet run tools/speech.cs               # viser de tekster i modulerne, der mangler lyd
dotnet run tools/speech.cs -- --animals  # også dyr og grene i stamtræet
dotnet run tools/speech.cs -- --elements # også stofferne i det periodiske system
```

Stemmen er Nic fra den danske model [Røst v3](https://huggingface.co/CoRal-project/roest-v3-chatterbox-500m) (OpenRAIL). Modellen kører på maskinen selv og får kun teksten:

```bash
uv run tools/speech.py                   # laver lyd til de tekster, der mangler
uv run tools/speech.py --animals         # også stamtræet
```

Hver sætning indtales op til fem gange, og en talegenkendelse vælger den, der ligger tættest på teksten. Til sidst vises de sætninger, der bør høres igennem af et menneske. Uden grafikkort bliver det til cirka fire sætninger i minuttet på fire kerner. Lyden er indhold og skal i sin egen PR.

Mangler lyden til en tekst, bruger app'en en dansk stemme på enheden, aldrig en på nettet. En enkelt lyd skrives i skråstreger, fx `/s/`, og siges kun af en lydfil. Er der heller ingen dansk stemme, er højttaleren skjult ved den tekst. På Ubuntu:

```bash
sudo apt install speech-dispatcher speech-dispatcher-espeak-ng
chromium --enable-speech-dispatcher http://localhost:5080
```

Siden *Forældre* viser, hvilken stemme den fandt.

## Test

```bash
dotnet test
dotnet publish src/Fundament.App -o artifacts/site
cd tests/e2e && npm install && npx playwright install chromium && npm test
```

## Tilføj indhold

Reglerne for emner, moduler, opgaver og figurer står i `11-indholdsspecifikation.md`. Læs den, før du skriver.

1. Læg et emne i `curriculum/` og et modul i `content/modules/`. Byggeriet finder selv filen.
2. Kør `dotnet test`. Kendte fejl, der venter på en forælder, står i lister i `ContentGraphTests.cs`. Ret indholdet, og slet linjen i samme pull request.
3. Åbn en pull request, der kun har indhold. En forælder godkender den ved at merge.

### Ny opgaveform

En ny form er en ny record i `LearningTask.cs`, en gren i `ContentPackage`, en shape med formens regler og en med dens felter, en svarkomponent i `TaskPlayer` og en linje i specifikationen. En test fejler, hvis specifikationen mangler et felt. Barnet kan gå tilbage til et svar, så en form skal kunne læse sit eget svar fra loggen igen (`CanShow`).

Et trin i en forklaring kan have `cells` og `side` i stedet for en `figure`. Så er det et spejl, barnet kan prøve: det, barnet fylder på den ene side, kommer også på den anden.

Valget af tal eller figur huskes pr. profil og talstørrelsen pr. koncept og profil (beslutning 28 og 47).

## Licens

Koden er under MPL-2.0 og indholdet under CC BY 4.0. Undtagelser og kilder står i [THIRD-PARTY.md](THIRD-PARTY.md).
