# Dyrenes stamtræ

## Helheden

```mermaid
flowchart LR
  N[(NCBI Taxonomy<br/>slægtskab)] -->|kontrollerer| A
  L[Lex, Allearter, DOF<br/>danske navne] --> A[animals.tree<br/>de udvalgte, skrevet i hånden]
  G[game-icons og egne<br/>silhuetter] --> F[figures/tree.svg]
  N -->|tools/tree/build.py| S[species/*.tree<br/>alle øvrige arter]
  A --> T[Stamtræet i app'en]
  F --> T
  S -->|læses gren for gren| T
  K[Koncepter, fx Dyregrupper] -.->|vej ind, ikke et krav| T
```

| Del | Skrives | Indhold |
|---|---|---|
| `content/tree/animals.tree` | I hånden | Udvalgte grene og dyr med danske navne, uenigheder og hvilken figur de har |
| `content/tree/species/`, `species.index` | Af `tools/tree/build.py`. Ret dem aldrig i hånden | Resten af arterne med videnskabelige navne |
| `content/figures/tree.svg` | I hånden | Silhuetterne, ét `symbol` pr. dyr |

## Model og eksempel

| Begreb | I en konceptgraf | I stamtræet |
|---|---|---|
| Knude | Koncept | Taxon: en gren eller et dyr |
| Kant | `requires`: skal kunnes først | *Hører til*: stammer fra samme gren |
| Vejen ned | Fundamentet | Den gren, dyret hører til |

```text
Felidae | katte | cat
  Panthera | | lion
    Panthera leo | løve | lion
    Panthera tigris | tiger | tiger
```

## Regler

1. Et dyr står under en gren, når NCBI også har det der. `build.py` stopper ved uenighed. Bevidste undtagelser står i `ACCEPTED` med en grund.
2. Mellemliggende grene må udelades. Så bliver træet mindre detaljeret, men ikke forkert.
3. Er forskerne uenige, står grenene ved siden af hinanden, og linjen `?` siger hvorfor og peger på en artikel.
4. `†` er placeret efter fossiler. `‡` er uddød, men placeret efter gener fra resterne.
5. Et videnskabeligt navn er grenens id. Skifter NCBI navn, så ret navnet i `SYNONYMS`, ikke i træet.
6. En gren, der ikke er hele slægten, hedder det, den er: *krybdyr og fugle*, *krebsdyr og insekter*.

## Hvad er udeladt

- Kun arter, som NCBI har et fuldt navn til. Forskerne har beskrevet langt flere dyr, især insekter.
- Underarter, bortset fra tamhund og tamsvin.
- Danske navne på de arter, der ikke er udvalgt. De har kun deres videnskabelige navn.
- Billeder af dyr uden en fri silhuet. De vises med navn alene, så børnene aldrig ser et forkert dyr.

## Kilder

| Hvad | Kilde | Vilkår |
|---|---|---|
| Slægtskab og arter | [NCBI Taxonomy](https://www.ncbi.nlm.nih.gov/taxonomy), via pakken `ncbi-taxon-db` 2026.10.22 | Frit at bruge |
| Danske navne på grupper og pattedyr | [Lex](https://lex.dk) og [Allearter](https://danbif.dk/om-arter.dk/Allearter-Status2016.pdf) | Navne slået op ét for ét |
| Danske navne på fugle | [Dansk Ornitologisk Forening](https://www.dof.dk/images/grupper/navne/dokumenter/FUGLE_050710_DOF.pdf) | De enkelte navne må bruges frit |
| Danske navne på spisefisk og skaldyr | [Fødevarestyrelsens handelsnavne](https://cdn2.gopublic.dk/fvst/Media/639177079749533589/Handelsnavne_2026%20dansk.pdf) | Navne slået op ét for ét |
| Silhuetter | [game-icons.net](https://game-icons.net), Lorc, Delapouite m.fl. | [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/) |
| Butterfly, shark, whale, sponge, comb-jelly og giraffe | Tegnet til Fundament | - |

Ikke alle danske navne er slået op. Resten er almindelige navne, skrevet uden opslag. De mangler især hos krybdyr, padder, dinosaurer, små insekter og enkelte pattedyr.

## Opdater arterne

```bash
pip install -r tools/tree/requirements.txt
python3 tools/tree/build.py
```
