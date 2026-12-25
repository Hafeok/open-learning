# Arkitektur: Varve i browseren

Status: retningen er godkendt, se beslutning 1 og 15-20 i `02-beslutninger.md`. Endnu ikke afprøvet på iPad.

## Helheden

```mermaid
flowchart LR
  subgraph Parent["Redaktørens side"]
    U[Udkast i en branch] --> CI{CI: SHACL og facit}
    CI -->|ok| PV[Forhåndsvisning]
    PV --> G{{Redaktøren godkender indholdet}}
  end
  G -->|merge til main| B[Byg indholdspakke]
  K[Kode og platform] -->|merge til main, uden redaktørens ja| B2[Byg app]
  B2 --> H
  B --> H[(Statisk hosting<br/>app + godkendt indhold)]
  H -->|kun GET| P
  H -->|kun GET| I
  subgraph Enheder["Familiens enheder"]
    P["Raspberry Pi 5<br/>egen event-log"]
    I["iPad<br/>egen event-log"]
    P <-.->|eksport og import, i hånden| I
  end
```

Der er to datastrømme, og de mødes aldrig på hostingen:

| | Indhold | Fremskridt |
|---|---|---|
| Hvad | Koncepter, moduler, godkendte opgaver | Profiler, startniveau, mål, svar |
| Bounded context | Curriculum og Content | Learning |
| Kilde | Git, `main` | Enhedens egen Varve-log |
| Retning | Hosting til enhed, automatisk | Kun mellem enheder, i hånden (*besluttet*) |
| Kan genskabes? | Ja, hent igen | Nej, kun fra en eksport |
| Lagres på enheden som | Fil i cache, læses ind i hukommelsen | Varve i IndexedDB |

Fordi de ligger hver for sig, kan en indholdsopdatering ikke skrive i børnenes events.

## På enheden

```mermaid
flowchart TB
  SW[Service worker<br/>app-filer, virker offline] --> UI
  subgraph Side["Blazor WebAssembly på siden"]
    UI[Skærme] --> PR[Projektioner: kendt, mestret, åbent, vej, dybde]
    UI -->|TaskAnswered| ST[(Varve-datasæt: fremskridt)]
    ST --> PR
    IX[Indhold i hukommelsen] --> PR
  end
  C[(Cache: indhold)] --> IX
  ST --- DB[(IndexedDB)]
```

`Varve.Store.Browser` har to lagre. Valget afgør, hvor .NET kører:

| | IndexedDB (anbefalet) | OPFS |
|---|---|---|
| .NET kører | På siden, som almindelig Blazor | I en worker, adskilt fra Blazors UI |
| Kompleksitet | Lav | To runtimes eller en beskedprotokol |
| Begrænsning | Åbne indeksfiler læses helt ind i hukommelsen | Ingen af betydning |
| Passer til | Tusindvis af svar | Store datasæt |

De to er adskilte datasæt, så et senere skift sker med eksport og import. Kun ét vindue ad gangen kan have loggen åben. App'en skal vise en venlig besked i vindue nummer to.

**Størrelse:** Varves egen Blazor-UI fylder ca. 1,9 MB komprimeret ved første indlæsning. Den indeholder ikke lageret, så regn med noget mere her. Det hentes kun ved første besøg og ved nye versioner.

## Nyt indhold ud til enhederne

```mermaid
sequenceDiagram
  participant F as Redaktør
  participant R as Git og CI
  participant H as Hosting
  participant E as Enhed
  F->>R: Siger ja, og indholdet merges
  H->>R: Henter den færdige side, når tests er grønne
  E->>H: Ved åbning: hent manifest
  alt Ny version, som app'en forstår
    E->>H: Hent ændrede filer
    E->>E: Kontrollér hash, skift samlet ved næste skærm
  else Offline, ingen ændring eller fejl
    E->>E: Brug den version, der ligger der
  end
```

- **Automatisk betyder ved hver åbning.** Skitsen regner ikke med opdatering i baggrunden på iPad.
- **Skiftet er samlet.** Et barn får aldrig halvt nyt indhold, og aldrig midt i en opgave.
- **App'en selv** opdateres af service workeren og slår først igennem, når den har været helt lukket. Derfor har manifestet et `schema`-nummer: er det nyere, end app'en kender, beholdes det gamle indhold.

Model og eksempel:

```json
{
  "version": "2026-12-22.1",
  "schema": 1,
  "files": [
    { "path": "curriculum/matematik.ttl", "sha256": "…" },
    { "path": "moduler/sammensatte-ord.ttl", "sha256": "…" }
  ]
}
```

### Kontrakten mellem indhold og events

Et `TaskAnswered` peger på id'er i indholdet. Derfor skal CI håndhæve:

1. **Id'er er for evigt.** Et koncept eller en opgave slettes eller omdøbes aldrig. Det udgår med en markering. CI sammenligner med forrige version.
2. **En rettet opgave får et nyt id,** hvis facit ændrer sig. Gamle svar beholder deres betydning.
3. **En genereret opgave har et fast id** ud fra skabelon og tal, fx `tandhjul-24-8`. Ellers kan "5 forskellige opgaver" ikke tælles.

### Hvor godkendelsen sker

Kun indhold skal godkendes af redaktøren:

| | Indhold til børnene | Kode, platform og dokumentation |
|---|---|---|
| Hvad | Moduler, opgaver, skabeloner, grafen | Alt andet |
| Redaktørens ja før merge | **Ja** | Nej |
| CI skal være grøn | Ja | Ja |

De to slags ligger i hver sin pull request, så en kodeændring aldrig tager ikke-godkendt indhold med.

For indhold er vejen:

| Trin | Hvem | Spærrer for |
|---|---|---|
| Udkast i en branch | Redaktøren, Claude, senere lokal model | - |
| SHACL, facit og id-regler | CI | Merge, efter aftale: rødt merges ikke |
| Forhåndsvisning på `localhost` | Redaktøren ser og prøver opgaven | - |
| Ja til indholdet, derefter merge til `main` | **Redaktøren siger ja** | Udgivelse. Kun `main` bygges til børnenes adresse |

Redaktørens ja svarer til `TaskApproved`. For beregnelige opgaver godkender redaktøren skabelonen én gang, for fakta hver opgave, som i beslutning 6. Forhåndsvisningen har sin egen adresse og dermed sit eget lager, så den kan ikke røre børnenes data.

## Eksport og import

Hver enhed for sig, med eksport og import (*besluttet*). Teknisk er import en **foreningsmængde af events**, ikke en kopi af loggen. To Varve-logge kan ikke flettes, for hver log har sin egen rækkefølge. Events med unikke id'er kan.

| Egenskab | Følge |
|---|---|
| Hvert event har et globalt id og et tidspunkt | Samme fil kan importeres igen uden skade |
| "Mestret" tæller kun rigtige | Rækkefølgen af import er ligegyldig |
| Mål, startniveau og "sidder fast" afhænger af tid | Nyeste tidspunkt vinder. Enhedernes ure skal passe |
| Filen er RDF, ikke Varves eget format | Data overlever et skift af motor |

**Afprøvet** med Varve 0.1.0-preview.23 på .NET 10, i hukommelsen: to datasæt med hver 3 svar blev importeret i hinanden. Begge endte med alle 6, og en gentaget import gav `NoChange`.

Et event, abstrakt og konkret:

```turtle
# TaskAnswered: id, profile, task, concept, answer, correct, at, device
<urn:uuid:…> a f:TaskAnswered ;
  f:profile f:profil-8ebffe9059c892685dc234e44710febe ; f:task f:tandhjul-24-8 ; f:concept f:udveksling ;
  f:answer 3 ; f:correct true ; f:at "2026-12-22T15:04:00Z"^^xsd:dateTime ; f:device "ipad" .
```

`concept`, `at` og `device` er nye i forhold til `01-domaenemodel.md`.

**Sådan flyttes filen:** en USB-nøgle mellem iPad og Pi. Fra iPad til en forælders Mac eller iPhone går AirDrop også. Mappen må ikke være iCloud Drive, for så ender data i cloud. Filen kender profilen på dens unikke id og har navn og alder med (beslutning 56), så den må ikke ligge fremme.

## Hvor holdbart er lageret?

| | iPad | Raspberry Pi 5 |
|---|---|---|
| Anbefalet | App på hjemmeskærmen | Chromium, som Varve testes i |
| Almindelig fane | Safari sletter data efter 7 dages brug af Safari uden besøg på siden | Kan slettes, hvis disken er ved at være fuld |
| Så sikkert som muligt | Hjemmeskærm og `navigator.storage.persist()` | `navigator.storage.persist()` |
| Data forsvinder stadig, hvis | App'en eller dens data slettes | Browserprofilen slettes, eller SD-kortet dør |

- WebKit tæller dage for sig for apps på hjemmeskærmen og forventer ikke, at deres data slettes. Den oplyser også, at netop hjemmeskærms-apps er et kriterium for at få varigt lager.
- På iPad deler app'en på hjemmeskærmen **ikke** lager med Safari. Åbnes siden i Safari, skal den derfor bede om at blive lagt på hjemmeskærmen og ikke oprette profiler.
- Ingen af delene er en garanti. **Eksporten er den eneste backup.** Forældresiden bør vise dato for seneste eksport.

## Spørgsmål D: kører SHACL i Varve?

**Ja.** `Varve.Shacl` og `Varve.Shacl.Sparql` dækker SHACL Core og SPARQL-regler. Jeg har kørt reglerne fra `01-domaenemodel.md` uændret:

| Graf | Resultat | Tid |
|---|---|---|
| `matematik.ttl` | Overholder reglerne | 0,2 s |
| De 13 koncepter i første version | Overholder reglerne | under 0,1 s |
| `matematik.ttl` med en indsat cyklus | Afvist med den rigtige besked | 0,1 s |
| `matematik.ttl` med krav til et højere trin | Afvist med den rigtige besked | 0,1 s |

De 13 koncepter har ingen `stage` endnu, så trin-reglen kontrollerer intet dér.

Valideringen hører til i CI. Så skal SHACL ikke med i app'en, og ugyldigt indhold når aldrig ud.

## Privatliv: hvad hostingen må vide

- Hostingen leverer kun filer og har intet sted at modtage data.
- En Content Security Policy med `connect-src 'self'` gør, at app'en ikke kan kalde andre adresser, heller ikke ved en fejl. Varve kræver, at `script-src` tillader `data:`.
- Hostingen er en Ubuntu-server på hjemmenetværket (beslutning 34). Den fører ingen adgangslog.
- Indhold må stadig aldrig nævne børnene, for det ligger i repoet.

| Del | Valg |
|---|---|
| Adresse | `https://fundament.local`, annonceret på netværket med mDNS |
| Certifikat | Serverens eget, begrænset til den ene adresse, godkendt én gang pr. enhed |
| Udgivelse | CI lægger den færdige side i branchen `published`, når alle tests på `main` er grønne. Serveren henter den hvert 10. minut og skifter samlet |

Installation står i `docs/drift.md`, og alt ligger i `server/fundament.sh`.

## Risici

| Risiko | Hvad vi gør |
|---|---|
| Varve er en preview og testes kun i Chromium. Jeg fandt ingen Safari-test i repoet, og jeg har ikke selv prøvet i Safari | Vi bygger og tester i Ubuntu nu og prøver på en rigtig iPad, så snart der er en. Lageret holdes bag ét interface, så det kan skiftes, hvis Safari driller |
| Børnene mister fremskridt | Hjemmeskærm, varigt lager, eksport |
| Et barn starter forfra på den anden enhed | Forældre sætter samme startniveau, eller importerer |
| Dansk oplæsning på Pi'en (spørgsmål B) er stadig åben | Statisk hosting gør en ny vej mulig: færdige lydfiler i indholdspakken |

## Næste skridt

1. Byg app'en, og test den i Chromium på Ubuntu. Der laves ingen særskilt testside.
2. Når der er en rigtig iPad, prøves disse fire ting i app'en: et svar overlever en genstart, app'en virker offline, eksport og import virker, og `navigator.storage.persist()` bliver givet.

Indtil trin 2 er gjort, er iPad en antagelse og ikke et løfte.

## Kilder

- [Varve](https://github.com/Hafeok/Varve): [ADR 0084 om browserlageret](https://github.com/Hafeok/Varve/blob/main/docs/adr/0084-the-browser-backend.md), [ADR 0200 om Blazor](https://github.com/Hafeok/Varve/blob/main/docs/adr/0200-varve-webui-a-blazor-webassembly-host.md)
- WebKit: [7-dages-reglen og hjemmeskærms-apps](https://webkit.org/?p=10218), [lagerpolitik](https://webkit.org/?p=14403), [hjemmeskærms-apps deler ikke lager med Safari](https://bugs.webkit.org/show_bug.cgi?id=181849)
- MDN: [lagerkvoter og sletning](https://developer.mozilla.org/docs/Web/API/Storage_API/Storage_quotas_and_eviction_criteria)
- Microsoft: [Blazor som PWA](https://learn.microsoft.com/aspnet/core/blazor/progressive-web-app/), [Static Web Apps: konfiguration](https://learn.microsoft.com/azure/static-web-apps/configuration), [planer](https://learn.microsoft.com/azure/static-web-apps/plans)
