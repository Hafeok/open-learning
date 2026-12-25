# Fundament

**Fri læring uden begrænsninger, for alle børn og unge. Bygget til hurtige hjerner.**

Fundament er en læringsplatform, der kører i browseren på din egen enhed. Hele emnet bliver forklaret, og intet er udeladt, fordi det er børn. Hvert emne viser, hvad det står på. Er noget for svært, går man et skridt ned og kommer tilbage.

> **Ingen tracking. Ingen konto. Ingen reklamer. Ingen cloud.**
> Navn, alder og svar bliver på enheden. Der findes ingen server, de kan sendes til. [Se, hvordan du selv kan efterprøve det](#ingen-tracking).

*Fundament is a free learning platform in Danish for curious children and teenagers. It runs entirely on your own device: no tracking, no accounts, no ads, no cloud.*

![Forsiden med et spørgsmål, fagene, dyrenes stamtræ og det periodiske system](docs/billeder/forside.png)

## Helheden

```mermaid
flowchart BT
  A[Tandhjul] --> C[Udveksling]
  B[Forhold] --> C
  C --> D((Racerkører))
  D -.->|giver grunden til at lære| A
```

| Del | Hvad det er | Eksempel |
|---|---|---|
| Mål | Noget, man gerne vil være | Racerkører |
| Emne | Én ting, man kan lære | Udveksling |
| Fundament | De emner, det står på | Tandhjul og forhold |
| Modul | Forklaringen og opgaverne til ét emne | *Hvorfor kører cyklen hurtigere i et højt gear?* |
| Mestret | Fem rigtige i alt. Fejl trækker ikke fra | 5 af 5 |

| Vælg et mål | Find vej i træet |
|---|---|
| ![Mål som racerkører, brandmand og astronaut](docs/billeder/maal.png) | ![Modulerne som et træ, hvor det næste lyser](docs/billeder/mit-trae.png) |

- **Alt er åbent.** Klassetrin spærrer aldrig. Kun tunge emner, fx folkedrab, har en mindstealder.
- **Man kan lytte.** Tekster kan læses højt, så man kan være med, før man selv læser.
- **Lysten er ens egen.** Der er ingen point, badges eller sammenligning med andre.

Hvorfor den findes, og hvem den er til, står i [00-hvorfor.md](00-hvorfor.md).

### Hvor langt er den?

Den kan bruges, men er ikke færdig. Kortet har omkring 1.200 emner i 20 fag. Knap 80 af dem har et modul, man kan øve sig i, og de ligger i matematik, dansk, fysik, kemi og biologi. Resten kan ses på kortet og venter. Nogle tekster mangler stadig en lydfil. Alt indhold er på dansk.

## Ingen tracking

Fundament er bygget til at køre på én enhed. App'en og indholdet hentes ned til browseren, og derefter sker alt dér.

```mermaid
flowchart LR
  H[Vært<br/>app og godkendt indhold] -->|hentes| B
  subgraph E[Din enhed]
    B[Browseren<br/>app'en kører her] <--> L[(Navn, alder, svar,<br/>mål og startniveau)]
    L <-->|gem eller hent, i hånden| F[Backupfil]
  end
```

Der går ingen pil fra enheden til værten. App'en har ingen kode, der sender svar eller profiler.

| Spørgsmål | Svar |
|---|---|
| Skal man oprette en konto? | Nej. Man vælger en profil, som kun findes i browseren |
| Er der statistik, telemetri eller fejlrapporter? | Nej, heller ikke anonyme |
| Er der cookies, reklamer eller scripts fra andre? | Nej. Alt, også skrifttypen, kommer fra samme sted som app'en |
| Hvor ligger svar, mål og startniveau? | I browserens database (IndexedDB) på enheden |
| Hvor ligger navn og alder? | I browserens `localStorage` på enheden |
| Bliver det synkroniseret mellem enheder? | Nej. Du flytter det selv med en fil |
| Bruger den AI, mens man lærer? | Nej. Forklaringerne er skrevet på forhånd, og opgaver og facit følger faste regler |
| Virker den uden internet? | Ja, når app'en og indholdet er hentet. Det kræver den udgivne udgave over https |

### Efterprøv det selv

| Hvad | Hvor |
|---|---|
| Browseren får besked på at afvise forbindelser til andre adresser end app'ens egen | `Content-Security-Policy` i [index.html](src/Fundament.App/wwwroot/index.html) |
| En test fejler, hvis app'en kalder en anden adresse | [fundament.spec.js](tests/e2e/fundament.spec.js) |
| Indholdet hentes med `GET`, og der sendes intet med | [HttpContentSource.cs](src/Fundament.App/Services/HttpContentSource.cs) |
| Serverscriptet slår ingen adgangslog til | [fundament.sh](server/fundament.sh) |
| Se trafikken, mens du bruger den | Browserens udviklerværktøjer, fanen *Netværk* |

### Det skal du selv passe på

- **Et link til en kilde går ud på nettet.** Modulerne viser, hvor deres fakta kommer fra. Åbner du en kilde, ser den side et almindeligt besøg, men ikke, hvor du kom fra. App'en henter aldrig selv noget derfra.
- **Værten kan se, at nogen henter app'en.** Sådan er det med alle hjemmesider: den ser IP-adressen, men ikke navn, alder eller svar. Slår du lyden til et fag fra, kan den se, at lyden ikke hentes. Valget følger aldrig, hvad barnet åbner. Mens app'en hentes første gang, hentes en figur eller lyd, der bruges, før de andre. Ligger app'en på dit eget netværk, er værten din egen.
- **Data er ikke krypteret eller låst.** Den, der kan bruge browseren på enheden, kan også se profilerne.
- **Sletter du browserens data for siden, er fremskridtet væk.** Sådan sletter du alt med vilje. Vil du beholde det, så gem en backup under *Forældre*.
- **Backupfilen har navne, alder og svar i sig.** Læg den ikke i en cloud-mappe, og læg den aldrig i dette repo.

## Kør den selv

Der er ikke nogen fælles, offentlig udgave. Du kører din egen.

| Du vil | Så |
|---|---|
| Prøve den på din computer | Følg trinene herunder |
| Bruge den på iPads og andre enheder derhjemme | Sæt en lille Ubuntu-server op, fx en Raspberry Pi. Se [docs/drift.md](docs/drift.md) |

Du skal bruge [.NET 10 SDK](https://dotnet.microsoft.com/download) og git.

```bash
git clone https://github.com/Hafeok/open-learning.git
cd open-learning
dotnet run --project src/Fundament.App
```

Åbn `http://localhost:5080`. Hold fast i den adresse, for browseren gemmer fremskridtet pr. adresse.

## Sådan er den bygget

Blazor WebAssembly i .NET, med [Varve](https://www.nuget.org/packages/Varve.Store.Browser) som RDF-lager i browseren. Der er ingen backend.

```mermaid
flowchart LR
  T[matematik.ttl, curriculum og content] --> P[ContentPackage]
  P --> G[ConceptGraph: dybde, fundament]
  E[(Varve i IndexedDB: svar, forsøg, mål, startniveau)] --> R[Progress: kendt, mestret, prøvet, åben]
  G --> R --> S[Skærme i Blazor]
```

| Mappe | Indhold |
|---|---|
| `matematik.ttl`, `curriculum/` | Emnerne og deres afhængigheder, én fil pr. fag |
| `content/` | Moduler, opgaver, mål, figurer og lydfiler |
| `src/Fundament.Domain` | Graf, projektioner, events og lager. Kender ikke browseren |
| `src/Fundament.Design` | [Designsystemet](src/Fundament.Design/README.md): farver, skrift, ikoner og komponenter. Se det på `/design`, når app'en kører |
| `src/Fundament.App` | App'en i Blazor WebAssembly |
| `server/` | Ét script, der gør en Ubuntu-server og enhederne klar |
| `tools/` | Værktøjer til figurer, lydfiler, dyrenes stamtræ og det periodiske system |
| `tests/` | Enhedstest og kontrol af indhold og facit. `tests/e2e` prøver app'en i Chromium |

```bash
dotnet test
dotnet publish src/Fundament.App -o artifacts/site
cd tests/e2e && npm install && npx playwright install chromium && npm test
```

| Vil du vide mere om | Så læs |
|---|---|
| Modellen, events og regler | [01-domaenemodel.md](01-domaenemodel.md) |
| Hvad der er besluttet og hvorfor | [02-beslutninger.md](02-beslutninger.md) |
| Arkitekturen | [arkitektur/06-arkitektur.md](arkitektur/06-arkitektur.md) |
| Server, offline og opdateringer | [docs/drift.md](docs/drift.md) |
| Nye opgaveformer og oplæsning | [docs/udvikling.md](docs/udvikling.md) |

## Vær med

- **Hvad mangler:** [12-arbejdsliste.md](12-arbejdsliste.md) viser de emner, der mangler et modul, og i hvilken rækkefølge de bygges.
- **Indhold:** Læs [11-indholdsspecifikation.md](11-indholdsspecifikation.md), før du skriver. Hvert svar skal have et facit, der er kontrolleret. Indhold har sin egen pull request, og et menneske godkender den.
- **Kode:** Kør testene, før du åbner en pull request. Kode, kommentarer og commits er på engelsk.
- **Privatliv:** Repoet er offentligt. Skriv aldrig om et bestemt barn eller en bestemt familie, heller ikke i en issue.

## Licens

Koden er under [MPL-2.0](LICENSE) og indholdet under [CC BY 4.0](LICENSE-CONTENT). Undtagelser og kilder står i [THIRD-PARTY.md](THIRD-PARTY.md).
