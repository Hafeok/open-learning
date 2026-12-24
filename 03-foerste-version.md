# Første version: vejen til udveksling

## Målet

*Hvorfor kører cyklen hurtigere i et højt gear?*

Målet samler matematik (forhold), maskiner (tandhjul) og ord (tand + hjul = tandhjul).

## Kortet

```mermaid
flowchart BT
  subgraph Sprog
    LB[Lyd og bogstav] --> LO[Læse ord]
    LO --> SO[Sammensatte ord]
    SO --> MO[Maskinord]
  end
  subgraph Matematik
    TA[Tælle] --> PL[Plus]
    PL --> MI[Minus]
    PL --> GA[Gange]
    GA --> DE[Dele]
    DE --> FO[Forhold]
  end
  subgraph Fysik
    OM[Omdrejning] --> TH[Tandhjul]
    TH --> UD((Udveksling))
  end
  TA --> OM
  MO --> TH
  FO --> UD
```

Siden er *Lydene i et ord* blevet et krav for *Læse ord*, og sporet *Læse og skrive* er kommet til (beslutning 39-42). Kortet og data her viser den første plan. Graferne i `curriculum/` gælder.

Pilen peger fra fundamentet op til det, der bygger på det. *Minus* er med, men er ikke et krav for målet.

## Samme graf som data

```turtle
@prefix f: <https://example.org/fundament#> .

f:lyd-og-bogstav  a f:Concept ; f:label "Lyd og bogstav"@da  ; f:subject f:Sprog .
f:laese-ord       a f:Concept ; f:label "Læse ord"@da        ; f:subject f:Sprog     ; f:requires f:lyd-og-bogstav .
f:sammensatte-ord a f:Concept ; f:label "Sammensatte ord"@da ; f:subject f:Sprog     ; f:requires f:laese-ord .
f:maskinord       a f:Concept ; f:label "Maskinord"@da       ; f:subject f:Sprog     ; f:requires f:sammensatte-ord .
f:taelle          a f:Concept ; f:label "Tælle"@da           ; f:subject f:Matematik .
f:plus            a f:Concept ; f:label "Plus"@da            ; f:subject f:Matematik ; f:requires f:taelle .
f:minus           a f:Concept ; f:label "Minus"@da           ; f:subject f:Matematik ; f:requires f:plus .
f:gange           a f:Concept ; f:label "Gange"@da           ; f:subject f:Matematik ; f:requires f:plus .
f:dele            a f:Concept ; f:label "Dele"@da            ; f:subject f:Matematik ; f:requires f:gange .
f:forhold         a f:Concept ; f:label "Forhold"@da         ; f:subject f:Matematik ; f:requires f:dele .
f:omdrejning      a f:Concept ; f:label "Omdrejning"@da      ; f:subject f:Fysik     ; f:requires f:taelle .
f:tandhjul        a f:Concept ; f:label "Tandhjul"@da        ; f:subject f:Fysik     ; f:requires f:omdrejning, f:maskinord .
f:udveksling      a f:Concept ; f:label "Udveksling"@da      ; f:subject f:Fysik     ; f:requires f:tandhjul, f:forhold .
```

## Eksempel på et modul: Udveksling

**Står på:** Tandhjul, Forhold

**Forklaring:** To tandhjul griber ind i hinanden. Når det store drejer én gang, må det lille dreje flere gange, for tænderne følges ad.

**Skabelon (beregnelig):** Det store hjul har `a` tænder. Det lille har `b` tænder. Det store drejer 1 gang. Hvor mange gange drejer det lille?

- Facit: `a / b`
- Regel: `a` skal kunne deles med `b`, og `a > b`
- Eksempel: 24 og 8 tænder giver 3 omgange

## Med i første version

- Profiler uden adgangskode, hver med et startniveau. Der er én fra start, og forældrene tilføjer flere
- Kort og valg af mål
- 13 moduler med mindst 8 opgaver hver, så man kan fejle og stadig nå 5
- Mindst to rumlige opgaver i *Omdrejning*, *Tandhjul* og *Udveksling*, gerne med klodser
- Et trin ned til fundamentet fra hver opgave
- Forældresiden: mestrede koncepter og hvor de sidder fast

## Ikke med endnu

- Generering med lokal model
- Kemi, historie og geografi
- Redigering af grafen i browseren

## Første skridt

1. Afklar spørgsmål B i `02-beslutninger.md`.
2. Læg grafen ovenfor i Varve, og beregn dybde og "vej til mål".
3. Byg ét modul helt færdigt: *Sammensatte ord*. Lad børn prøve det.
4. Ret modulkontrakten efter det, og skriv så de næste.
