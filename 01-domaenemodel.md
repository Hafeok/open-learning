# Domænemodel

## Helheden

```mermaid
flowchart LR
  subgraph Curriculum
    S[Subject] -->|contains| M[Module]
    M -->|teaches| C[Concept]
    C -->|requires| C
    C -.->|related| C
    C -->|in stage| G[Stage]
    C -->|in strand| R[Strand]
  end
  subgraph Content
    T[TaskTemplate] -->|generates| K[Task]
    K -->|exercises| C
  end
  subgraph Learning
    P[Profile] -->|has goal| C
    P -->|dreams of| D[Dream]
    D -.->|uses, med hvad til| C
    P -->|answers| K
    P -.->|masters, projection| C
  end
```

| Bounded context | Ejer | Lagres som |
|---|---|---|
| Curriculum | Fag, moduler, koncepter, `requires`, `related`, `combines` | RDF, versioneret i git |
| Content | Skabeloner, opgaver, mål (`Dream`), godkendelse | RDF og events |
| Learning | Profiler, svar, mestring, mål | Events, kun lokalt |

## Events

| Event | Data |
|---|---|
| `TaskDrafted` | task, concept, source (human, claude, local-model) |
| `TaskValidated` | task, result |
| `TaskApproved` / `TaskRejected` | task eller template, reason |
| `SubjectLevelSet` | profile, subject, stage |
| `StartLevelSet` | profile, concepts (skrives ikke mere, men gælder stadig) |
| `GoalChosen` | profile, concept |
| `DreamChosen` | profile, dream (det, man vil være) |
| `MarkChosen` | profile, mark (dyr og form) |
| `AnswerFormChosen` | profile, form (tal eller figur) |
| `NumberSizeChosen` | profile, concept, size |
| `TaskAnswered` | profile, task, answer, correct |
| `AttemptCompleted` | profile, task, concept (kun koncepter uden facit). Det, barnet lavede, er ikke med |

## Skabeloner

En skabelon og tallene i den giver altid samme opgave. Derfor er opgavens id skabelonens id og tallene, og to stykker med forskellige tal er to forskellige opgaver.

| Abstrakt | Konkret |
|---|---|
| `TaskTemplate` + tal → `Task` | `dele-lige` + (3, 4) → `dele-lige_3_4`: *Hvad er 12 : 3?* |

## Projektioner

| Projektion | Regel |
|---|---|
| Kendt | Konceptet ligger på et trin under det, forældrene har valgt i faget, eller er valgt enkeltvis før stigerne kom. Alt under et kendt koncept er også kendt (`requires+`) |
| Mestret | Mindst 5 forskellige opgaver besvaret rigtigt for konceptet |
| Mestret den | Tidspunktet for svaret på den 5. forskellige opgave |
| Seneste svar | Barnets sidste svar på hver opgave i et koncept. Dem kan barnet bladre i og lave om |
| Barnets valg | Det nyeste af hver slags valg |
| Prøvet | Mindst 5 færdige forsøg på et koncept uden facit (`f:answer-creation`). Samme opgave tæller hver gang. Var det mestret, før det blev mærket, er det stadig mestret |
| Åbent | Alle direkte `requires` er mestret, prøvet eller kendt |
| Vej til mål | Målet og alt i `requires+`, minus det mestrede, prøvede og kendte. For en drøm: det samme for alle de emner, den bruger |
| Hvad det skal bruges til | Linjen i det valgte mål for emnet. Har det ingen, så linjen for det nærmeste emne, der står på det |
| Mit træ | Alle moduler, sorteret topologisk i lag. Lag 0 kræver intet modul. Ellers er laget ét efter det sidste krav. Fremskridt farver træet, men flytter intet |
| Dybde | Længste vej ned til et koncept uden krav |
| Sidder fast | Forslag: 5 forkerte på et koncept uden en rigtig imellem |

## Konkret eksempel

Barnet vælger målet *Udveksling*. Dets forældre har tidligere valgt *Gange* enkeltvis. Så er *Plus* og *Tælle* også kendt. Vejen består af de øvrige koncepter under målet, og *Dele* er åbent med det samme.

## Regler som SHACL

Stable dependency svarer her til, at grafen er acyklisk. Trin er grupper af koncepter, ligesom pakker er grupper af klasser. Derfor gælder princippet også mellem trin: inden for et fag må et koncept kun kræve noget fra samme eller et lavere trin.

```turtle
@prefix f: <https://example.org/fundament#> .
@prefix sh: <http://www.w3.org/ns/shacl#> .

f:ConceptShape a sh:NodeShape ;
  sh:targetClass f:Concept ;
  sh:property [ sh:path f:label ; sh:minCount 1 ] ;
  sh:property [ sh:path f:subject ; sh:minCount 1 ; sh:maxCount 1 ] ;
  sh:property [ sh:path f:requires ; sh:class f:Concept ] ;
  sh:sparql [
    sh:message "Konceptet kræver sig selv, direkte eller indirekte" ;
    sh:select """
      SELECT $this WHERE {
        $this <https://example.org/fundament#requires>+ $this .
      }""" ] ;
  sh:sparql [
    sh:message "Konceptet kræver noget fra et højere trin i samme fag" ;
    sh:select """
      PREFIX f: <https://example.org/fundament#>
      SELECT $this ?value WHERE {
        $this f:requires ?value ; f:subject ?s ; f:stage/f:order ?a .
        ?value f:subject ?s ; f:stage/f:order ?b .
        FILTER (?b > ?a)
      }""" ] .
```
