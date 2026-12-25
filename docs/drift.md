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

## Offline og nyt indhold

| Hvad | Hvornår skifter det | Hvor ligger det |
|---|---|---|
| Indhold | Hentes ved hver åbning, hash kontrolleres, og alt skifter samlet ved næste skærm | Cache Storage, fundet på hash |
| App'en | Hentes i baggrunden og slår igennem, når alle vinduer har været lukket | Service worker, kun i den udgivne app |
| Fremskridt | Aldrig af en opdatering | Varve i IndexedDB |

Kan det nye ikke bruges (forkert hash, nyere `schema`, ingen forbindelse), bliver det gamle. Siden *Forældre* viser, hvordan det gik.
Byggeriet finder selv filerne og kører `Fundament.Publishing`, som skriver `index.json` og `manifest.json`. Manifestet har hver fils hash. De ligger ikke i repoet, så to nye moduler støder aldrig sammen i dem. Indholdets version er udregnet af filerne.

### Hvad der hentes hvornår

App'en må ikke blive langsommere at åbne, når der kommer flere moduler. Derfor venter den kun på det, den ikke kan åbne uden.

| Del | Hentes | Læses |
|---|---|---|
| Emner, mål, dyr, stoffer og `index.json` | Før app'en åbner | Når den åbner |
| Moduler | Før app'en åbner | Når modulet åbnes. Kortene på oversigterne tager spørgsmål og figur fra `index.json` |
| Figurer | I baggrunden, eller når de vises | Når de vises |
| Lyd, der bruges overalt: knapper og spørgsmålene på kortene | I baggrunden efter figurerne | Når den afspilles |
| Lyd til et modul, et mål, stamtræet eller det periodiske system | Første gang stedet åbnes | Når den afspilles |
| Arter | I baggrunden til sidst | Når de bruges |

Al lyden fylder flere hundrede MB, og de færreste åbner alt. Derfor husker enheden, hvilke steder der er åbnet på den (`SpeechPlace.cs`). Kun dem får lyd, og ny lyd til dem kommer af sig selv ved næste opdatering. De virker derefter uden netværk. Lyd, der allerede ligger på enheden, bliver liggende og hentes ikke igen. Et modul, der åbnes første gang uden netværk, kan ikke læses højt, medmindre enheden selv har en dansk stemme.

Ved en opdatering hentes de nye figurer, og de ændrede moduler læses, før det nye indhold tages i brug. Går noget galt, bliver det gamle.

```bash
dotnet publish src/Fundament.App -o artifacts/site   # artifacts/site/wwwroot er hele siden
```

Værten skal svare med `index.html` på ukendte stier og bruge https. Uden https har browseren hverken service worker eller cache.
