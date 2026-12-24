# Det periodiske system med faser

## Helheden

```mermaid
flowchart LR
  C[(CRC Handbook<br/>smelte- og kogepunkter)] -->|tools/elements/check.py| E
  K[Kalzium, dansk<br/>navne] --> E[elements.table]
  E --> P[Fase = stof + temperatur]
  T[Termometeret,<br/>barnet skruer] --> P
  P --> S[Det periodiske system]
  B[Koncepter, fx Fast, flydende og gas] -.->|vej ind, ikke et krav| S
```

Det er et opslag ligesom dyrenes stamtræ: ingen opgaver, ingen mestring, og `requires` peger aldrig derhen.

## Model og eksempel

| Begreb | Betydning | Jern |
|---|---|---|
| Stof | Et grundstof, eller et af de få andre stoffer | `26 \| Fe \| jern \| \| 1538 \| 2861` |
| Skift | En temperatur, hvor stoffet skifter fase | 1538 og 2861 grader |
| Fase | Regnes ud af temperaturen og gemmes aldrig | 20: fast. 2000: flydende. 3000: gas |

## Regler

1. Temperaturerne gælder ved almindeligt lufttryk, og det står på skærmen.
2. App'en runder til hele grader, så det, den viser, altid passer med, hvornår stoffet skifter.
3. Er noget ikke målt, siges det. `~` er regnet ud, og `?` er usikkert. Fra nummer 104 er der lavet for få atomer til at se fasen.
4. Fasen vises med form før farve: hel klods, væske i bunden eller løse prikker.
5. Termometeret er ikke jævnt. Fra −273 til 100 grader fylder det næsten halvdelen, fordi mange stoffer skifter dér.
6. Pilene går til næste temperatur, hvor et stof skifter, og viser hvilket.

## Valg, der er værd at kende

| Stof | Valg | Hvorfor |
|---|---|---|
| Helium | Aldrig fast | Det kræver et tryk på cirka 25 gange det almindelige |
| Kulstof, arsen og kuldioxid | Aldrig flydende | De går direkte fra fast til gas ved almindeligt lufttryk |
| Fosfor | Hvidt fosfor | Rødt fosfor smelter ikke ved almindeligt tryk |
| Kulstof, svovl, selen og tin | Grafit, monoklint svovl, gråt selen og hvidt tin | Det er de former, kildens tal gælder for ved smeltning |
| 57-71 og 89-103 | To rækker nedenunder | Ellers bliver tabellen for bred til en iPad |

- Kilder er uenige om de højeste kogepunkter. For wolfram siger CRC 5555 grader og andre omkring 5900. Tabellen følger CRC hele vejen.
- Ved flere tusind grader går vand, salt og kuldioxid i stykker til andre stoffer. Det viser tabellen ikke.

## Kilder

| Hvad | Kilde |
|---|---|
| Grundstoffernes temperaturer | CRC Handbook of Chemistry and Physics, via pakken [mendeleev](https://pypi.org/project/mendeleev/) 1.4.0 (MIT) |
| Vand, salt og kuldioxid | Pakken [chemicals](https://pypi.org/project/chemicals/) 1.5.2 (MIT) |
| Danske navne | Den danske oversættelse af [Kalzium](https://apps.kde.org/kalzium/). Hverdagsnavne som brint, ilt og kvælstof er sat først |
| Kendte temperaturer (stue, bageovn, lava, Solen) | Runde tal, skrevet uden opslag |

```bash
pip install -r tools/elements/requirements.txt
python3 tools/elements/check.py
```
