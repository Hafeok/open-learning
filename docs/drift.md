# Drift

Sådan lægger du Fundament på dit eget netværk, og sådan når en ny udgave ud til enhederne. Hvad der bliver på enheden, står i [README](../README.md#ingen-tracking).

## På hjemmenetværket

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

## Offentligt på Cloudflare Pages

Samme side kan ligge åbent på nettet. Serveren derhjemme mærker intet til det og henter stadig `published`.

```mermaid
flowchart LR
  M[main] -->|tests er grønne| P[published] --> S[Server derhjemme]
  M -->|tests er grønne| K[prepare.sh<br/>pakker lyden] --> C[Cloudflare Pages]
  C -->|app og indhold| E[Enheder]
```

| Trin | Hvor | Hvad |
|---|---|---|
| 1 | Cloudflare | Lav et Pages-projekt af typen *Direct Upload* med produktionsbranchen `main` |
| 2 | Cloudflare | Lav et API-token, der kun har *Account, Cloudflare Pages, Edit* |
| 3 | GitHub, *Settings*, *Secrets and variables*, *Actions* | Hemmelighederne `CLOUDFLARE_ACCOUNT_ID` og `CLOUDFLARE_API_TOKEN` og variablen `CLOUDFLARE_PROJECT` med projektets navn |
| 4 | Cloudflare, projektets *Custom domains* | Tilføj dit eget domæne, og lav derefter den CNAME, siden viser. Et subdomæne kan blive hos den DNS-udbyder, det har |

Uden variablen springes udlægningen over.

- En ny enhed henter kun lyd til spørgsmål og knapper, til en voksen vælger fag under *Forældre* og *Lyd*. `prepare.sh` skriver det i manifestet. På serveren derhjemme hentes al lyd af sig selv.
- Del kun dit eget domæne, ikke `pages.dev`-adressen. Browseren gemmer fremskridtet pr. adresse, så det følger ikke med, hvis adressen skiftes.
- Slå ikke *Web Analytics* til. Det lægger et script i siden, og Fundament har ingen tracking.
- Cloudflare ser IP-adresser og hvilke filer der hentes, som enhver anden vært, men aldrig navn, alder eller svar.
- Gratisplanen tager højst 20.000 filer pr. side. `prepare.sh` samler derfor lydfilerne i pakker på højst 512 kB og fejler, hvis grænsen nås. Et moduls lyd ligger samlet, og manifestet siger, hvor i pakken hver fil er.

## Offline og nyt indhold

| Hvad | Hvornår skifter det | Hvor ligger det |
|---|---|---|
| Indhold | Hentes ved hver åbning, hash kontrolleres, og alt skifter samlet ved næste skærm | Cache Storage, fundet på hash |
| App'en | Hentes i baggrunden og slår igennem, når alle vinduer har været lukket, eller når en voksen trykker *Skift til den nye udgave* | Service worker, kun i den udgivne app |
| Fremskridt | Aldrig af en opdatering | Varve i IndexedDB |

Kan det nye ikke bruges (forkert hash, nyere `schema`, ingen forbindelse), bliver det gamle. Siden *Forældre* viser under *Ny udgave*, hvor langt enheden er med app'en, indholdet og billeder og lyd. Afbrydes hentningen, bliver det, der er hentet, og resten hentes næste gang.
Byggeriet finder selv filerne og kører `Fundament.Publishing`, som skriver `index.json` og `manifest.json`. Manifestet har hver fils hash. De ligger ikke i repoet, så to nye moduler støder aldrig sammen i dem. Indholdets version er udregnet af filerne.

### Hvad der hentes hvornår

App'en må ikke blive langsommere at åbne, når der kommer flere moduler. Derfor venter den kun på det, den ikke kan åbne uden.

| Del | Hentes | Læses |
|---|---|---|
| Emner, mål, dyr, stoffer og `index.json` | Før app'en åbner | Når den åbner |
| Moduler | Før app'en åbner | Når modulet åbnes. Kortene på oversigterne tager spørgsmål og figur fra `index.json` |
| Figurer | I baggrunden, eller når de vises | Når de vises |
| Lydfiler og arter | I baggrunden efter figurerne, undtagen lyd til fravalgte fag | Når de bruges |

Al lyden bliver flere hundrede MB. En voksen kan derfor slå fag fra under *Forældre* og *Lyd*. Så slettes fagets lyd på enheden, og ny lyd til det hentes ikke. Knapperne og spørgsmålene på kortene har altid lyd. Hvad der hentes i baggrunden, må aldrig følge, hvad et barn åbner, for så kan værten se det.

Bruges en figur eller lydfil, før baggrunden er nået til den, hentes den med det samme. Det sker kun, til alt er hentet.

Ved en opdatering hentes de nye figurer, og de ændrede moduler læses, før det nye indhold tages i brug. Går noget galt, bliver det gamle.

```bash
dotnet publish src/Fundament.App -o artifacts/site   # artifacts/site/wwwroot er hele siden
```

Værten skal svare med `index.html` på ukendte stier og bruge https. Uden https har browseren hverken service worker eller cache.
