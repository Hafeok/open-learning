# Matematik til og med 9. klasse

185 koncepter og 363 afhængigheder. Kilden er `matematik.ttl`. Denne fil er et kort over den.

Tal og figurer herunder dækker de 122 koncepter fra skolens mål. De 63 koncepter uden for dem står i [Ud over skolens mål](#ud-over-skolens-mål).

## Helheden

Rækker er trin, kolonner er spor. Tallet er antal koncepter.

| Trin | Tal | Algebra | Geometri | Måling | Data og chance |
|---|---|---|---|---|---|
| 5 · Modeller |  | 3 | 1 |  | 2 |
| 4 · Sammenhænge | 1 | 5 | 3 | 1 | 2 |
| 3 · Algebra og formler | 2 | 9 |  | 4 |  |
| 2 · Talområder og forhold | 18 |  | 8 | 6 | 10 |
| 1 · Regnearter | 14 | 3 | 7 | 3 | 4 |
| 0 · Tal og former | 5 | 1 | 4 | 2 | 3 |

- **Trin** er rygraden. Et koncept må aldrig kræve noget fra et højere trin.
- **Spor** er emnet. Afhængigheder må gerne gå på tværs af spor.
- **Klassetrin** (3, 6, 9) er cirka-metadata til forældre. Det må aldrig spærre for et barn eller vises for det.

## Det bærende fundament

Koncepter, som flest andre står på, direkte eller indirekte:

| Koncept | Bærer |
|---|---|
| Tælle | 113 |
| Plus | 99 |
| Gange | 78 |
| Minus | 65 |
| Dele | 63 |
| Større og mindre | 57 |
| Positionssystem | 51 |
| Plus og minus med store tal | 36 |

**En af de længste veje:** Tælle → Plus → Gange → Bytte om og samle → Variable → Udtryk med variable → Formler → Funktioner → Ligefrem proportionalitet → Lineære funktioner → Eksponentiel vækst → Renters rente, lån og opsparing

## Spor: Tal

Stiplede bokse er fundament fra andre spor.

```mermaid
flowchart BT
  subgraph s0["0 · Tal og former"]
    n_taelle["Tælle"]
    n_sammenligne_tal["Større og mindre"]
    n_tallinje["Tallinjen"]
    n_positionssystem["Positionssystem"]
    n_store_tal["Tusind og million"]
  end
  subgraph s1["1 · Regnearter"]
    n_plus["Plus"]
    n_minus["Minus"]
    n_gange["Gange"]
    n_dele["Dele"]
    n_dele_i_bidder["Dele i bidder"]
    n_plus_og_minus["Plus og minus sammen"]
    n_plus_og_gange["Plus og gange sammen"]
    n_plus_minus_gange["Plus, minus og gange sammen"]
    n_regne_store_tal["Plus og minus med store tal"]
    n_gange_store_tal["Gange og dele store tal"]
    n_gange_med_ti["Gange med 10, 100 og 1000"]
    n_afrunding["Afrunding og overslag"]
    n_rest["Dele med rest"]
    n_regneraekkefoelge["Regnearternes rækkefølge"]
  end
  subgraph s2["2 · Talområder og forhold"]
    n_broeker["Brøker"]
    n_ligevaerdige_broeker["Forlænge og forkorte"]
    n_plus_broeker["Plus og minus med brøker"]
    n_gange_broeker["Gange og dele med brøker"]
    n_decimaltal["Decimaltal"]
    n_regne_decimaltal["Regne med decimaltal"]
    n_negative_tal["Negative tal"]
    n_regne_negative_tal["Regne med negative tal"]
    n_forhold["Forhold"]
    n_procent["Procent"]
    n_broek_decimal_procent["Brøk, decimaltal og procent"]
    n_procent_aendring["Procentvis ændring"]
    n_penge["Penge og budget"]
    n_rente["Rente"]
    n_primtal["Primtal og faktorer"]
    n_potenser["Potenser"]
    n_potenser_af_ti["Potenser af ti"]
    n_kvadratrod["Kvadratrod"]
  end
  subgraph s3["3 · Algebra og formler"]
    n_potensregler["Potensregler"]
    n_tierpotenser["Meget store og små tal"]
  end
  subgraph s4["4 · Sammenhænge"]
    n_irrationelle_tal["Irrationelle og reelle tal"]
  end
  n_pi(["Pi og cirklens omkreds"]):::ext
  n_udtryk(["Udtryk med variable"]):::ext
  n_taelle --> n_sammenligne_tal
  n_sammenligne_tal --> n_tallinje
  n_taelle --> n_positionssystem
  n_positionssystem --> n_store_tal
  n_sammenligne_tal --> n_store_tal
  n_taelle --> n_plus
  n_plus --> n_minus
  n_plus --> n_gange
  n_gange --> n_dele
  n_dele --> n_dele_i_bidder
  n_minus --> n_plus_og_minus
  n_gange --> n_plus_og_gange
  n_plus_og_minus --> n_plus_minus_gange
  n_plus_og_gange --> n_plus_minus_gange
  n_positionssystem --> n_regne_store_tal
  n_minus --> n_regne_store_tal
  n_store_tal --> n_gange_med_ti
  n_gange --> n_gange_med_ti
  n_regne_store_tal --> n_gange_store_tal
  n_gange_med_ti --> n_gange_store_tal
  n_dele_i_bidder --> n_gange_store_tal
  n_rest --> n_gange_store_tal
  n_regne_store_tal --> n_afrunding
  n_tallinje --> n_afrunding
  n_dele --> n_rest
  n_minus --> n_regneraekkefoelge
  n_dele --> n_regneraekkefoelge
  n_dele --> n_broeker
  n_minus --> n_broeker
  n_tallinje --> n_broeker
  n_broeker --> n_ligevaerdige_broeker
  n_ligevaerdige_broeker --> n_plus_broeker
  n_ligevaerdige_broeker --> n_gange_broeker
  n_broeker --> n_decimaltal
  n_positionssystem --> n_decimaltal
  n_decimaltal --> n_regne_decimaltal
  n_gange_store_tal --> n_regne_decimaltal
  n_minus --> n_negative_tal
  n_tallinje --> n_negative_tal
  n_negative_tal --> n_regne_negative_tal
  n_dele --> n_regne_negative_tal
  n_dele --> n_forhold
  n_decimaltal --> n_procent
  n_ligevaerdige_broeker --> n_procent
  n_gange_med_ti --> n_procent
  n_procent --> n_broek_decimal_procent
  n_regne_decimaltal --> n_broek_decimal_procent
  n_procent --> n_procent_aendring
  n_regne_decimaltal --> n_procent_aendring
  n_regne_decimaltal --> n_penge
  n_procent_aendring --> n_rente
  n_rest --> n_primtal
  n_gange --> n_potenser
  n_potenser --> n_kvadratrod
  n_afrunding --> n_kvadratrod
  n_potenser --> n_potensregler
  n_udtryk --> n_potensregler
  n_regne_negative_tal --> n_potensregler
  n_potensregler --> n_tierpotenser
  n_decimaltal --> n_tierpotenser
  n_potenser --> n_potenser_af_ti
  n_gange_med_ti --> n_potenser_af_ti
  n_potenser_af_ti --> n_tierpotenser
  n_kvadratrod --> n_irrationelle_tal
  n_pi --> n_irrationelle_tal
  n_broek_decimal_procent --> n_irrationelle_tal
  classDef ext stroke-dasharray: 4 3
```

| Trin | Koncept | Jeg kan … | Kræver | Kl. |
|---|---|---|---|---|
| 0 | Tælle | tælle en mængde og sige, hvor mange der er | - | 3 |
| 0 | Større og mindre | afgøre, hvilket af to tal der er størst | Tælle | 3 |
| 0 | Tallinjen | placere tal på en linje | Større og mindre | 3 |
| 0 | Positionssystem | forklare, hvad hvert ciffer i 352 er værd | Tælle | 3 |
| 0 | Tusind og million | læse, skrive og sammenligne tal op til en million | Positionssystem, Større og mindre | 6 |
| 1 | Plus | lægge to mængder sammen | Tælle | 3 |
| 1 | Minus | finde forskellen og se minus som det omvendte af plus | Plus | 3 |
| 1 | Gange | se gange som gentaget plus | Plus | 3 |
| 1 | Dele | dele lige og se dele som det omvendte af gange | Gange | 3 |
| 1 | Dele i bidder | dele et stort tal ved at dele det i nemme bidder | Dele | 6 |
| 1 | Plus og minus sammen | regne 9 − 4 + 3 fra venstre mod højre | Minus | 3 |
| 1 | Plus og gange sammen | regne 2 + 3 · 4 og forklare, hvorfor gange kommer først | Gange | 9 |
| 1 | Plus, minus og gange sammen | regne 20 − 3 · 4 + 5 | Plus og minus sammen, Plus og gange sammen | 9 |
| 1 | Plus og minus med store tal | regne med flercifrede tal | Positionssystem, Minus | 3 |
| 1 | Gange og dele store tal | gange og dele flercifrede tal | Plus og minus med store tal, Gange med 10, 100 og 1000, Dele i bidder, Dele med rest | 6 |
| 1 | Gange med 10, 100 og 1000 | gange med 10, 100 og 1000 og forklare, hvor nullerne kommer fra | Tusind og million, Gange | 6 |
| 1 | Afrunding og overslag | vurdere, om et resultat kan passe | Plus og minus med store tal, Tallinjen | 6 |
| 1 | Dele med rest | finde resten, når noget ikke går op | Dele | 6 |
| 1 | Regnearternes rækkefølge | regne 2 + 12 : 3 · 2 rigtigt | Minus, Dele | 9 |
| 2 | Brøker | vise en brøk som en del af en helhed | Dele, Minus, Tallinjen | 6 |
| 2 | Forlænge og forkorte | vise, at 1/2 og 2/4 er lige store | Brøker | 6 |
| 2 | Plus og minus med brøker | finde fællesnævner og regne | Forlænge og forkorte | 6 |
| 2 | Gange og dele med brøker | gange og dele med brøker | Forlænge og forkorte | 9 |
| 2 | Decimaltal | se 0,7 som syv tiendedele | Brøker, Positionssystem | 6 |
| 2 | Regne med decimaltal | bruge de fire regnearter på decimaltal | Decimaltal, Gange og dele store tal | 6 |
| 2 | Negative tal | placere og sammenligne tal under nul | Minus, Tallinjen | 6 |
| 2 | Regne med negative tal | bruge de fire regnearter på negative tal | Negative tal, Dele | 9 |
| 2 | Forhold | sammenligne to størrelser som fx 3:1 | Dele | 9 |
| 2 | Procent | se procent som hundrededele og finde 25 % af noget | Decimaltal, Forlænge og forkorte, Gange med 10, 100 og 1000 | 6 |
| 2 | Brøk, decimaltal og procent | skifte frit mellem de tre skrivemåder | Procent, Regne med decimaltal | 9 |
| 2 | Procentvis ændring | lægge procent til og trække procent fra | Procent, Regne med decimaltal | 9 |
| 2 | Penge og budget | lave et enkelt budget | Regne med decimaltal | 6 |
| 2 | Rente | beregne rente for ét år | Procentvis ændring | 9 |
| 2 | Primtal og faktorer | opløse et tal i primfaktorer | Dele med rest | 9 |
| 2 | Potenser | se 2⁵ som gentaget gange | Gange | 6 |
| 2 | Potenser af ti | skrive en million som 10⁶ | Potenser, Gange med 10, 100 og 1000 | 9 |
| 2 | Kvadratrod | finde siden i et kvadrat, når arealet er kendt | Potenser, Afrunding og overslag | 9 |
| 3 | Potensregler | gange og dividere potenser med samme grundtal | Potenser, Udtryk med variable, Regne med negative tal | 9 |
| 3 | Meget store og små tal | skrive tal med tierpotenser | Potensregler, Decimaltal, Potenser af ti | 9 |
| 4 | Irrationelle og reelle tal | forklare, hvorfor nogle tal ikke kan skrives som brøk | Kvadratrod, Pi og cirklens omkreds, Brøk, decimaltal og procent | 9 |

## Spor: Algebra

Stiplede bokse er fundament fra andre spor.

```mermaid
flowchart BT
  subgraph s0["0 · Tal og former"]
    n_moenstre["Mønstre"]
  end
  subgraph s1["1 · Regnearter"]
    n_talfoelger["Talfølger"]
    n_lighedstegn["Lighedstegnet"]
    n_regneregler["Bytte om og samle"]
  end
  subgraph s3["3 · Algebra og formler"]
    n_ubekendte["Ubekendte"]
    n_variable["Variable"]
    n_udtryk["Udtryk med variable"]
    n_formler["Formler"]
    n_parenteser["Gange ind i parenteser"]
    n_faktorisere["Sætte uden for parentes"]
    n_ligninger["Ligninger"]
    n_uligheder["Uligheder"]
    n_grafer["Grafer"]
  end
  subgraph s4["4 · Sammenhænge"]
    n_funktioner["Funktioner"]
    n_proportionalitet["Ligefrem proportionalitet"]
    n_omvendt_proportionalitet["Omvendt proportionalitet"]
    n_lineaere_funktioner["Lineære funktioner"]
    n_ligningssystemer["To ligninger med to ubekendte"]
  end
  subgraph s5["5 · Modeller"]
    n_andengradsfunktioner["Parabler"]
    n_eksponentiel_vaekst["Eksponentiel vækst"]
    n_renters_rente["Renters rente, lån og opsparing"]
  end
  n_tallinje(["Tallinjen"]):::ext
  n_dele(["Dele"]):::ext
  n_forhold(["Forhold"]):::ext
  n_gange(["Gange"]):::ext
  n_koordinatsystem(["Koordinatsystemet"]):::ext
  n_minus(["Minus"]):::ext
  n_plus(["Plus"]):::ext
  n_plus_og_minus(["Plus og minus sammen"]):::ext
  n_potenser(["Potenser"]):::ext
  n_primtal(["Primtal og faktorer"]):::ext
  n_procent_aendring(["Procentvis ændring"]):::ext
  n_regne_negative_tal(["Regne med negative tal"]):::ext
  n_regneraekkefoelge(["Regnearternes rækkefølge"]):::ext
  n_rente(["Rente"]):::ext
  n_sammenligne_tal(["Større og mindre"]):::ext
  n_taelle(["Tælle"]):::ext
  n_taelle --> n_moenstre
  n_moenstre --> n_talfoelger
  n_minus --> n_talfoelger
  n_plus --> n_lighedstegn
  n_sammenligne_tal --> n_lighedstegn
  n_gange --> n_regneregler
  n_lighedstegn --> n_ubekendte
  n_minus --> n_ubekendte
  n_dele --> n_ubekendte
  n_regneregler --> n_variable
  n_lighedstegn --> n_variable
  n_talfoelger --> n_variable
  n_variable --> n_udtryk
  n_regneraekkefoelge --> n_udtryk
  n_plus_og_minus --> n_udtryk
  n_udtryk --> n_formler
  n_udtryk --> n_parenteser
  n_regne_negative_tal --> n_parenteser
  n_parenteser --> n_faktorisere
  n_primtal --> n_faktorisere
  n_ubekendte --> n_ligninger
  n_ligninger --> n_uligheder
  n_tallinje --> n_uligheder
  n_koordinatsystem --> n_grafer
  n_variable --> n_grafer
  n_grafer --> n_funktioner
  n_formler --> n_funktioner
  n_funktioner --> n_proportionalitet
  n_forhold --> n_proportionalitet
  n_regne_negative_tal --> n_proportionalitet
  n_proportionalitet --> n_omvendt_proportionalitet
  n_proportionalitet --> n_lineaere_funktioner
  n_lineaere_funktioner --> n_ligningssystemer
  n_ligninger --> n_ligningssystemer
  n_lineaere_funktioner --> n_andengradsfunktioner
  n_potenser --> n_andengradsfunktioner
  n_lineaere_funktioner --> n_eksponentiel_vaekst
  n_procent_aendring --> n_eksponentiel_vaekst
  n_potenser --> n_eksponentiel_vaekst
  n_rente --> n_renters_rente
  n_eksponentiel_vaekst --> n_renters_rente
  classDef ext stroke-dasharray: 4 3
```

| Trin | Koncept | Jeg kan … | Kræver | Kl. |
|---|---|---|---|---|
| 0 | Mønstre | fortsætte et mønster og sige reglen | Tælle | 3 |
| 1 | Talfølger | finde reglen i 3, 6, 9, 12 | Mønstre, Minus | 3 |
| 1 | Lighedstegnet | se = som balance, ikke som "nu kommer svaret" | Plus, Større og mindre | 3 |
| 1 | Bytte om og samle | bruge, at 3 · 5 = 5 · 3 | Gange | 3 |
| 3 | Ubekendte | finde det manglende tal i 3 · ? = 12 | Lighedstegnet, Minus, Dele | 6 |
| 3 | Variable | bruge et bogstav om et tal, der kan ændre sig | Bytte om og samle, Lighedstegnet, Talfølger | 6 |
| 3 | Udtryk med variable | samle led som 2a + 3a | Variable, Regnearternes rækkefølge, Plus og minus sammen | 9 |
| 3 | Formler | sætte tal ind i en formel | Udtryk med variable | 9 |
| 3 | Gange ind i parenteser | omskrive 3(a + 2) | Udtryk med variable, Regne med negative tal | 9 |
| 3 | Sætte uden for parentes | omskrive 3a + 6 til 3(a + 2) | Gange ind i parenteser, Primtal og faktorer | 9 |
| 3 | Ligninger | løse 2x + 3 = 11 og begrunde hvert trin | Ubekendte | 9 |
| 3 | Uligheder | løse 2x < 10 og vise løsningen på tallinjen | Ligninger, Tallinjen | 9 |
| 3 | Grafer | aflæse og tegne en sammenhæng | Koordinatsystemet, Variable | 6 |
| 4 | Funktioner | se en funktion som en regel fra input til output | Grafer, Formler | 9 |
| 4 | Ligefrem proportionalitet | genkende y = ax | Funktioner, Forhold, Regne med negative tal | 9 |
| 4 | Omvendt proportionalitet | genkende, at x · y er konstant | Ligefrem proportionalitet | 9 |
| 4 | Lineære funktioner | forklare a og b i y = ax + b | Ligefrem proportionalitet | 9 |
| 4 | To ligninger med to ubekendte | finde skæringspunktet mellem to linjer | Lineære funktioner, Ligninger | 9 |
| 5 | Parabler | undersøge grafen for y = x² | Lineære funktioner, Potenser | 9 |
| 5 | Eksponentiel vækst | sammenligne fast tilvækst med fast procent | Lineære funktioner, Procentvis ændring, Potenser | 9 |
| 5 | Renters rente, lån og opsparing | beregne opsparing og lån over flere år | Rente, Eksponentiel vækst | 9 |

## Spor: Geometri

Stiplede bokse er fundament fra andre spor.

```mermaid
flowchart BT
  subgraph s0["0 · Tal og former"]
    n_plane_figurer["Plane figurer"]
    n_rumlige_figurer["Rumlige figurer"]
    n_spejling["Spejling og symmetri"]
    n_placering["Placering i gitter"]
  end
  subgraph s1["1 · Regnearter"]
    n_vinkler["Vinkler"]
    n_maale_vinkler["Måle vinkler"]
    n_linjer["Parallelle og vinkelrette linjer"]
    n_polygoner["Polygoner"]
    n_flytninger["Flytninger"]
    n_cirkel["Cirklen"]
    n_polyedre["Polyedre og cylindre"]
  end
  subgraph s2["2 · Talområder og forhold"]
    n_koordinatsystem["Koordinatsystemet"]
    n_vinkler_ved_linjer["Vinkler ved linjer"]
    n_vinkelsum["Vinkelsum"]
    n_linjer_i_trekanter["Linjer i trekanter"]
    n_linjer_i_cirkler["Linjer i cirkler"]
    n_konstruktion["Præcise konstruktioner"]
    n_tegne_rum["Tegne rum på papir"]
    n_kongruens["Kongruens"]
  end
  subgraph s4["4 · Sammenhænge"]
    n_ligedannethed["Ligedannethed"]
    n_pythagoras["Pythagoras"]
    n_afstand["Afstand mellem punkter"]
  end
  subgraph s5["5 · Modeller"]
    n_trigonometri["Trigonometri"]
  end
  n_areal_figurer(["Areal af trekanter og firkanter"]):::ext
  n_forhold(["Forhold"]):::ext
  n_kvadratrod(["Kvadratrod"]):::ext
  n_laengde(["Måle længde"]):::ext
  n_omdrejning(["Omdrejning"]):::ext
  n_ligninger(["Ligninger"]):::ext
  n_negative_tal(["Negative tal"]):::ext
  n_regne_store_tal(["Plus og minus med store tal"]):::ext
  n_dele_i_bidder(["Dele i bidder"]):::ext
  n_taelle(["Tælle"]):::ext
  n_plane_figurer --> n_rumlige_figurer
  n_taelle --> n_placering
  n_taelle --> n_plane_figurer
  n_plane_figurer --> n_vinkler
  n_omdrejning --> n_vinkler
  n_vinkler --> n_maale_vinkler
  n_regne_store_tal --> n_maale_vinkler
  n_dele_i_bidder --> n_maale_vinkler
  n_vinkler --> n_linjer
  n_linjer --> n_polygoner
  n_maale_vinkler --> n_polygoner
  n_spejling --> n_flytninger
  n_maale_vinkler --> n_flytninger
  n_laengde --> n_cirkel
  n_plane_figurer --> n_cirkel
  n_rumlige_figurer --> n_polyedre
  n_polygoner --> n_polyedre
  n_cirkel --> n_polyedre
  n_placering --> n_koordinatsystem
  n_negative_tal --> n_koordinatsystem
  n_linjer --> n_vinkler_ved_linjer
  n_maale_vinkler --> n_vinkler_ved_linjer
  n_polygoner --> n_vinkelsum
  n_vinkler_ved_linjer --> n_vinkelsum
  n_polygoner --> n_linjer_i_trekanter
  n_cirkel --> n_linjer_i_cirkler
  n_linjer --> n_linjer_i_cirkler
  n_linjer_i_trekanter --> n_konstruktion
  n_linjer_i_cirkler --> n_konstruktion
  n_polyedre --> n_tegne_rum
  n_flytninger --> n_kongruens
  n_polygoner --> n_kongruens
  n_forhold --> n_ligedannethed
  n_vinkelsum --> n_ligedannethed
  n_kongruens --> n_ligedannethed
  n_ligninger --> n_ligedannethed
  n_kvadratrod --> n_pythagoras
  n_areal_figurer --> n_pythagoras
  n_ligninger --> n_pythagoras
  n_pythagoras --> n_afstand
  n_koordinatsystem --> n_afstand
  n_pythagoras --> n_trigonometri
  n_ligedannethed --> n_trigonometri
  classDef ext stroke-dasharray: 4 3
```

| Trin | Koncept | Jeg kan … | Kræver | Kl. |
|---|---|---|---|---|
| 0 | Plane figurer | genkende figurer på sider og hjørner | Tælle | 3 |
| 0 | Rumlige figurer | genkende kasse, kugle og cylinder | Plane figurer | 3 |
| 0 | Spejling og symmetri | lave et spejlbillede og finde symmetriakser | - | 3 |
| 0 | Placering i gitter | finde et felt som B3 | Tælle | 3 |
| 1 | Vinkler | kende spids, ret og stump vinkel | Plane figurer, Omdrejning (fysik) | 6 |
| 1 | Måle vinkler | måle og tegne vinkler i grader | Vinkler, Plus og minus med store tal, Dele i bidder | 6 |
| 1 | Parallelle og vinkelrette linjer | genkende og tegne dem | Vinkler | 6 |
| 1 | Polygoner | sortere trekanter og firkanter efter egenskaber | Parallelle og vinkelrette linjer, Måle vinkler | 6 |
| 1 | Flytninger | spejle, parallelforskyde og dreje en figur | Spejling og symmetri, Måle vinkler | 6 |
| 1 | Cirklen | bruge centrum, radius og diameter | Måle længde, Plane figurer | 6 |
| 1 | Polyedre og cylindre | beskrive flader, kanter og hjørner | Rumlige figurer, Polygoner, Cirklen | 6 |
| 2 | Koordinatsystemet | afsætte punkter i alle fire kvadranter | Placering i gitter, Negative tal | 6 |
| 2 | Vinkler ved linjer | bruge topvinkler og ensliggende vinkler | Parallelle og vinkelrette linjer, Måle vinkler | 9 |
| 2 | Vinkelsum | begrunde, at en trekant har 180 grader | Polygoner, Vinkler ved linjer | 9 |
| 2 | Linjer i trekanter | tegne højde, median og vinkelhalveringslinje | Polygoner | 9 |
| 2 | Linjer i cirkler | kende korde og tangent | Cirklen, Parallelle og vinkelrette linjer | 9 |
| 2 | Præcise konstruktioner | konstruere en figur ud fra givne mål | Linjer i trekanter, Linjer i cirkler | 9 |
| 2 | Tegne rum på papir | tegne en kasse isometrisk og i perspektiv | Polyedre og cylindre | 9 |
| 2 | Kongruens | afgøre, om to figurer er helt ens | Flytninger, Polygoner | 9 |
| 4 | Ligedannethed | finde en ukendt side med skalafaktor | Forhold, Vinkelsum, Kongruens, Ligninger | 9 |
| 4 | Pythagoras | finde en side i en retvinklet trekant | Kvadratrod, Areal af trekanter og firkanter, Ligninger | 9 |
| 4 | Afstand mellem punkter | beregne afstanden i et koordinatsystem | Pythagoras, Koordinatsystemet | 9 |
| 5 | Trigonometri | bruge sinus, cosinus og tangens i retvinklede trekanter | Pythagoras, Ligedannethed | 9 |

## Spor: Måling

Stiplede bokse er fundament fra andre spor.

```mermaid
flowchart BT
  subgraph s0["0 · Tal og former"]
    n_laengde["Måle længde"]
    n_vaegt["Måle vægt"]
  end
  subgraph s1["1 · Regnearter"]
    n_tid["Klokken og tid"]
    n_omkreds["Omkreds"]
    n_areal["Areal med tern"]
    n_praefikser["Kilo, centi og milli"]
  end
  subgraph s2["2 · Talområder og forhold"]
    n_areal_figurer["Areal af trekanter og firkanter"]
    n_rumfang_kasse["Rumfang af kasser"]
    n_pi["Pi og cirklens omkreds"]
    n_enheder["Omregne enheder"]
    n_maalestok["Målestoksforhold"]
    n_sammensatte_enheder["Sammensatte enheder"]
  end
  subgraph s3["3 · Algebra og formler"]
    n_cirkel_areal["Cirklens areal"]
    n_overfladeareal["Overfladeareal"]
    n_rumfang_prisme["Rumfang af prismer og cylindre"]
    n_rumfang_spids["Rumfang af kegler, pyramider og kugler"]
  end
  subgraph s4["4 · Sammenhænge"]
    n_skalering["Længde-, areal- og rumfangsforhold"]
  end
  n_cirkel(["Cirklen"]):::ext
  n_dele(["Dele"]):::ext
  n_forhold(["Forhold"]):::ext
  n_formler(["Formler"]):::ext
  n_gange(["Gange"]):::ext
  n_gange_med_ti(["Gange med 10, 100 og 1000"]):::ext
  n_gange_broeker(["Gange og dele med brøker"]):::ext
  n_ligedannethed(["Ligedannethed"]):::ext
  n_minus(["Minus"]):::ext
  n_plane_figurer(["Plane figurer"]):::ext
  n_plus(["Plus"]):::ext
  n_polyedre(["Polyedre og cylindre"]):::ext
  n_polygoner(["Polygoner"]):::ext
  n_potenser(["Potenser"]):::ext
  n_regne_decimaltal(["Regne med decimaltal"]):::ext
  n_rumlige_figurer(["Rumlige figurer"]):::ext
  n_taelle(["Tælle"]):::ext
  n_taelle --> n_laengde
  n_sammenligne_tal(["Større og mindre"]):::ext
  n_sammenligne_tal --> n_vaegt
  n_gange --> n_tid
  n_minus --> n_tid
  n_laengde --> n_omkreds
  n_plus --> n_omkreds
  n_plane_figurer --> n_omkreds
  n_laengde --> n_areal
  n_gange --> n_areal
  n_plane_figurer --> n_areal
  n_areal --> n_areal_figurer
  n_polygoner --> n_areal_figurer
  n_areal --> n_rumfang_kasse
  n_rumlige_figurer --> n_rumfang_kasse
  n_cirkel --> n_pi
  n_omkreds --> n_pi
  n_regne_decimaltal --> n_pi
  n_laengde --> n_praefikser
  n_vaegt --> n_praefikser
  n_gange_med_ti --> n_praefikser
  n_dele --> n_praefikser
  n_praefikser --> n_enheder
  n_regne_decimaltal --> n_enheder
  n_rumfang_kasse --> n_enheder
  n_forhold --> n_maalestok
  n_enheder --> n_maalestok
  n_enheder --> n_sammensatte_enheder
  n_forhold --> n_sammensatte_enheder
  n_tid --> n_sammensatte_enheder
  n_pi --> n_cirkel_areal
  n_areal_figurer --> n_cirkel_areal
  n_potenser --> n_cirkel_areal
  n_formler --> n_cirkel_areal
  n_cirkel_areal --> n_overfladeareal
  n_polyedre --> n_overfladeareal
  n_cirkel_areal --> n_rumfang_prisme
  n_rumfang_kasse --> n_rumfang_prisme
  n_polyedre --> n_rumfang_prisme
  n_rumfang_prisme --> n_rumfang_spids
  n_gange_broeker --> n_rumfang_spids
  n_ligedannethed --> n_skalering
  n_rumfang_prisme --> n_skalering
  classDef ext stroke-dasharray: 4 3
```

| Trin | Koncept | Jeg kan … | Kræver | Kl. |
|---|---|---|---|---|
| 0 | Måle længde | måle med cm og m | Tælle | 3 |
| 0 | Måle vægt | veje med g og kg | Større og mindre | 3 |
| 1 | Klokken og tid | aflæse uret og finde, hvor lang tid der er gået | Gange, Minus | 3 |
| 1 | Omkreds | måle hele vejen rundt om en figur | Måle længde, Plus, Plane figurer | 3 |
| 1 | Areal med tern | tælle og beregne tern i et rektangel | Måle længde, Gange, Plane figurer | 3 |
| 1 | Kilo, centi og milli | bruge kilo, centi og milli foran alle enheder og regne om mellem dem | Måle længde, Måle vægt, Gange med 10, 100 og 1000, Dele | 6 |
| 2 | Areal af trekanter og firkanter | forklare, at en trekant er et halvt parallelogram | Areal med tern, Polygoner | 6 |
| 2 | Rumfang af kasser | tælle og beregne terninger i en kasse | Areal med tern, Rumlige figurer | 6 |
| 2 | Pi og cirklens omkreds | finde pi ved at måle runde ting | Cirklen, Omkreds, Regne med decimaltal | 6 |
| 2 | Omregne enheder | omregne mm, km, m² og liter | Kilo, centi og milli, Regne med decimaltal, Rumfang af kasser | 9 |
| 2 | Målestoksforhold | bruge 1:100 på en tegning | Forhold, Omregne enheder | 9 |
| 2 | Sammensatte enheder | regne med km/t og kr./kg | Omregne enheder, Forhold, Klokken og tid | 9 |
| 3 | Cirklens areal | forklare og bruge πr² | Pi og cirklens omkreds, Areal af trekanter og firkanter, Potenser, Formler | 9 |
| 3 | Overfladeareal | folde en figur ud og finde arealet | Cirklens areal, Polyedre og cylindre | 9 |
| 3 | Rumfang af prismer og cylindre | bruge grundflade gange højde | Cirklens areal, Rumfang af kasser, Polyedre og cylindre | 9 |
| 3 | Rumfang af kegler, pyramider og kugler | bruge formlerne og sammenligne med prismer og cylindre | Rumfang af prismer og cylindre, Gange og dele med brøker | 9 |
| 4 | Længde-, areal- og rumfangsforhold | forklare, hvorfor dobbelt længde giver otte gange rumfang | Ligedannethed, Rumfang af prismer og cylindre | 9 |

## Spor: Data og chance

Stiplede bokse er fundament fra andre spor.

```mermaid
flowchart BT
  subgraph s0["0 · Tal og former"]
    n_sortere_data["Sortere og tælle data"]
    n_tabel_diagram["Tabeller og søjlediagrammer"]
    n_chance["Chance"]
  end
  subgraph s1["1 · Regnearter"]
    n_chance_forsoeg["Chanceforsøg"]
    n_undersoegelse["Egen undersøgelse"]
    n_median["Median, typetal og variationsbredde"]
    n_middeltal["Gennemsnit"]
  end
  subgraph s2["2 · Talområder og forhold"]
    n_frekvens["Hyppighed og frekvens"]
    n_cirkeldiagram["Cirkeldiagram"]
    n_simulering["Simulere chance"]
    n_boksplot["Kvartiler og boksplot"]
    n_grupperede_data["Grupperede data"]
    n_sumkurve["Sumkurver"]
    n_stikproever["Stikprøver"]
    n_udfaldsrum["Udfald og sandsynlighed"]
    n_kombinatorik["Tælle kombinationer"]
    n_teori_og_forsoeg["Teori mod forsøg"]
  end
  subgraph s4["4 · Sammenhænge"]
    n_punktdiagram["Sammenhæng mellem datasæt"]
    n_kritisk_statistik["Kritisk blik på statistik"]
  end
  subgraph s5["5 · Modeller"]
    n_sammensat_chance["Sammensat sandsynlighed"]
    n_chancemodeller["Sandsynlighedsmodeller"]
  end
  n_broeker(["Brøker"]):::ext
  n_ligevaerdige_broeker(["Forlænge og forkorte"]):::ext
  n_cirkel(["Cirklen"]):::ext
  n_dele(["Dele"]):::ext
  n_dele(["Dele"]):::ext
  n_gange(["Gange"]):::ext
  n_gange_broeker(["Gange og dele med brøker"]):::ext
  n_koordinatsystem(["Koordinatsystemet"]):::ext
  n_lineaere_funktioner(["Lineære funktioner"]):::ext
  n_maale_vinkler(["Måle vinkler"]):::ext
  n_minus(["Minus"]):::ext
  n_procent(["Procent"]):::ext
  n_sammenligne_tal(["Større og mindre"]):::ext
  n_taelle(["Tælle"]):::ext
  n_tallinje(["Tallinjen"]):::ext
  n_taelle --> n_sortere_data
  n_sortere_data --> n_tabel_diagram
  n_tallinje --> n_tabel_diagram
  n_sammenligne_tal --> n_chance
  n_chance --> n_chance_forsoeg
  n_minus --> n_chance_forsoeg
  n_dele --> n_chance_forsoeg
  n_tabel_diagram --> n_chance_forsoeg
  n_tabel_diagram --> n_undersoegelse
  n_tabel_diagram --> n_median
  n_minus --> n_median
  n_tabel_diagram --> n_middeltal
  n_dele --> n_middeltal
  n_procent --> n_frekvens
  n_tabel_diagram --> n_frekvens
  n_frekvens --> n_cirkeldiagram
  n_cirkel --> n_cirkeldiagram
  n_maale_vinkler --> n_cirkeldiagram
  n_frekvens --> n_simulering
  n_chance_forsoeg --> n_simulering
  n_median --> n_boksplot
  n_broeker --> n_boksplot
  n_frekvens --> n_grupperede_data
  n_grupperede_data --> n_sumkurve
  n_koordinatsystem --> n_sumkurve
  n_undersoegelse --> n_stikproever
  n_simulering --> n_stikproever
  n_lineaere_funktioner --> n_punktdiagram
  n_middeltal --> n_punktdiagram
  n_stikproever --> n_kritisk_statistik
  n_punktdiagram --> n_kritisk_statistik
  n_boksplot --> n_kritisk_statistik
  n_cirkeldiagram --> n_kritisk_statistik
  n_chance_forsoeg --> n_udfaldsrum
  n_ligevaerdige_broeker --> n_udfaldsrum
  n_gange --> n_kombinatorik
  n_minus --> n_kombinatorik
  n_udfaldsrum --> n_teori_og_forsoeg
  n_simulering --> n_teori_og_forsoeg
  n_udfaldsrum --> n_sammensat_chance
  n_kombinatorik --> n_sammensat_chance
  n_gange_broeker --> n_sammensat_chance
  n_sammensat_chance --> n_chancemodeller
  n_teori_og_forsoeg --> n_chancemodeller
  classDef ext stroke-dasharray: 4 3
```

| Trin | Koncept | Jeg kan … | Kræver | Kl. |
|---|---|---|---|---|
| 0 | Sortere og tælle data | sortere ting i grupper og tælle dem | Tælle | 3 |
| 0 | Tabeller og søjlediagrammer | vise data og aflæse dem igen | Sortere og tælle data, Tallinjen | 3 |
| 0 | Chance | sige, hvad der er mest og mindst sandsynligt | Større og mindre | 3 |
| 1 | Chanceforsøg | slå med en terning og notere resultatet | Chance, Tabeller og søjlediagrammer, Minus, Dele | 3 |
| 1 | Egen undersøgelse | stille et spørgsmål og samle data om det | Tabeller og søjlediagrammer | 6 |
| 1 | Median, typetal og variationsbredde | beskrive et datasæt med få tal | Tabeller og søjlediagrammer, Minus | 6 |
| 1 | Gennemsnit | forklare gennemsnit som at dele lige | Tabeller og søjlediagrammer, Dele | 6 |
| 2 | Hyppighed og frekvens | vise en andel i procent | Procent, Tabeller og søjlediagrammer | 6 |
| 2 | Cirkeldiagram | omsætte procent til vinkler | Hyppighed og frekvens, Cirklen, Måle vinkler | 6 |
| 2 | Simulere chance | se frekvensen falde til ro efter mange forsøg | Hyppighed og frekvens, Chanceforsøg | 6 |
| 2 | Kvartiler og boksplot | sammenligne to datasæt | Median, typetal og variationsbredde, Brøker | 9 |
| 2 | Grupperede data | inddele data i intervaller og tegne histogram | Hyppighed og frekvens | 9 |
| 2 | Sumkurver | aflæse kvartiler på en sumkurve | Grupperede data, Koordinatsystemet | 9 |
| 2 | Stikprøver | vurdere, om en stikprøve er repræsentativ | Egen undersøgelse, Simulere chance | 9 |
| 2 | Udfald og sandsynlighed | beregne gunstige ud af mulige | Chanceforsøg, Forlænge og forkorte | 9 |
| 2 | Tælle kombinationer | bruge tælletræ og gangeprincip | Gange, Minus | 9 |
| 2 | Teori mod forsøg | sammenligne beregnet og målt sandsynlighed | Udfald og sandsynlighed, Simulere chance | 9 |
| 4 | Sammenhæng mellem datasæt | tegne punkter og vurdere en tendens | Lineære funktioner, Gennemsnit | 9 |
| 4 | Kritisk blik på statistik | afsløre misvisende grafer og skelne sammenhæng fra årsag | Stikprøver, Sammenhæng mellem datasæt, Kvartiler og boksplot, Cirkeldiagram | 9 |
| 5 | Sammensat sandsynlighed | beregne chancen for to seksere i træk | Udfald og sandsynlighed, Tælle kombinationer, Gange og dele med brøker | 9 |
| 5 | Sandsynlighedsmodeller | bygge en model og afprøve den | Sammensat sandsynlighed, Teori mod forsøg | 9 |

## Koblinger

En kobling lærer ikke noget nyt fra sig. Den viser, hvad der bliver muligt, når kendte ting mødes (K1-K6 i `11-indholdsspecifikation.md`).

```mermaid
flowchart BT
  pat[Potenser af ti] --> st([Store tal i hovedet])
  d[Dele] --> st
  g[Gange] --> st
  gmt["Gange med 10, 100 og 1000"] --> sv([Smarte veje i gange])
  pmg["Plus, minus og gange sammen"] --> sv
  d --> sv
  pot[Potenser] --> eg([Gange som i det gamle Egypten])
  pog[Plus og gange sammen] --> eg
  m[Minus] --> eg
```

De næste syv, et trin op eller til siden:

```mermaid
flowchart BT
  fo[Forhold] --> sk([Mål med skygger])
  la[Måle længde] --> sk
  ub[Ubekendte] --> sk
  ls[Lys og skygge] --> sk
  li[Ligninger] --> le([Lav din egen ligning])
  rr[Regnearternes rækkefølge] --> le
  db[Dele i bidder] --> le
  re[Dele med rest] --> um([Urets matematik])
  kt[Klokken og tid] --> um
  px[Kilo, centi og milli] --> mm([Fra milligram til megaton])
  mv[Måle vægt] --> mm
  pt[Potenser af ti] --> mm
  tn[Million, milliard, billion] --> mm
  gg[En googol] --> sa([Tæl alt sandet])
  sh([Store tal i hovedet]) --> sa
  px --> sa
  sy[Spejling og symmetri] --> sp([Spejl på tallinjen])
  tl[Tallinjen] --> sp
  mi[Minus] --> sp
  de[Dele] --> sp
  sd[Sortere og tælle data] --> tt([To terninger])
  pl[Plus] --> tt
  ga[Gange] --> tt
  ud[Udtryk med variable] --> tr([Hvorfor virker tricket?])
  ne[Regne med negative tal] --> tr
  fm[Formler] --> te([To termometre])
  ne --> te
  mt[Måle temperatur] --> te
  lf[Lineære funktioner] --> tm([To målinger])
  tf[Talfølger] --> tm
  ne --> tm
  mt --> tm
  lb[Labyrinter] --> ta([Tårnet i hjørnet])
  st[Tænke flere træk frem] --> ta
  cf[Chanceforsøg] --> op([Det opdigtede møntkast])
  ko[Tælle kombinationer] --> op
  rl[Riddere og løgnere] --> ka([Kryds mulighederne af])
  td[Tabeller og søjlediagrammer] --> ka
  ko --> ka
```

To, der sætter former, areal og rumfang sammen:

```mermaid
flowchart BT
  ta[Samle former] --> sf([Skæve figurer på tern])
  ar[Areal med tern] --> sf
  ln[Parallelle og vinkelrette linjer] --> sf
  mu[Minus] --> sf
  dl[Dele] --> sf
  rk[Rumfang af kasser] --> ds([Dobbelt så stor])
  ar --> ds
  po[Potenser] --> ds
```

Og to, der sætter vinkler, målestok og sandsynlighed sammen:

```mermaid
flowchart BT
  mv[Måle vinkler] --> ma([Mål det, du ikke kan nå])
  ms[Målestoksforhold] --> ma
  en[Omregne enheder] --> ma
  fh[Forhold] --> ma
  sc[Sammensat sandsynlighed] --> ff([Samme fødselsdag])
  us[Udfald og sandsynlighed] --> ff
  ko[Tælle kombinationer] --> ff
  bd[Brøk, decimaltal og procent] --> ff
```

| Kobling | Nemmere bliver | Eksempel |
|---|---|---|
| Smarte veje i gange | svære gangestykker i hovedet | 7 · 99 = 700 − 7 |
| Store tal i hovedet | stykker med mange nuller | 3.000.000 · 20.000 = 6 · 10¹⁰ |
| Gange som i det gamle Egypten | gange uden gangetabeller | 13 · 24 = 192 + 96 + 24 |
| Mål med skygger | at måle det, man ikke kan nå | Skygge 3 gange så lang som pinden: 18 : 3 = 6 meter |
| Lav din egen ligning | at forstå ligninger, fordi man selv bygger dem | x = 8 bliver til 4x + 3 = 35 |
| Urets matematik | at regne med store tal, når kun resten tæller | 2²⁰ ender på 6 |
| Fra milligram til megaton | at skifte enhed uden at gange sig igennem | 1 ton = 10⁹ milligram |
| Tæl alt sandet | at tælle det, ingen kan tælle | 1 km³ = 10¹⁸ sandkorn på 1 mm |
| Spejl på tallinjen | minus, midten af to tal og lange plusstykker | 1 + 2 + … + 1000 = 500.500 |
| Hvorfor virker tricket? | at vide, at noget passer for alle tal, uden at prøve dem | Tænk på et tal … nu har du 1 |
| To termometre | at regne om med det samme i stedet for trin for trin | −40 celsius = −40 fahrenheit |
| To målinger | at kende hele linjen, når man kun har målt to steder | Luft: 273 ved 0 grader og 373 ved 100. Linjen rammer 0 ved −273 |
| To terninger | at se, hvad der sker oftest, før man kaster | 7 på 6 af 36 måder |
| Tårnet i hjørnet | at vide, hvem der vinder, uden at tænke mange træk frem | Fra F4 går tårnet til D4 |
| Det opdigtede møntkast | at kende forskel på ægte og opdigtede tal | 40 kast uden 3 i træk: 3 ud af 10.000 rækker |
| Kryds mulighederne af | at løse gåder uden at få en god idé først | 2 folk giver 4 rækker, og 1 er tilbage |
| Skæve figurer på tern | areal af figurer uden en eneste lige kant | Ramme 25 − hjørner 12 = 13 tern |
| Dobbelt så stor | at forudsige, hvad der sker, når noget forstørres | 10 gange så lang, 100 gange så stor flade, 1000 gange så tung |
| Mål det, du ikke kan nå | at måle det, man ikke kan komme hen til | 40 meter væk og 35 grader op: 5,6 centimeter på en tegning i 1:500 = 28 meter |
| Samme fødselsdag | at finde en chance uden at skrive alle udfald op | 23 personer: 1 − 0,493 = 50,7 procent |

Alle koncepter i matematik, som har et modul, indgår nu i mindst én kobling. Testen `Maths_with_a_module_is_put_together_with_the_rest` fejler, når et nyt modul ikke gør.

## Ud over skolens mål

Nyt spor: *Logik og strategi*. Nyt trin øverst: *Beviser og uendelighed*. Mange af dem kræver næsten intet, så et barn kan gå til dem med det samme.

| Trin | Koncept | Står på |
|---|---|---|
| 0 · Tal og former | Vind hver gang | Større og mindre |
| 0 · Tal og former | Labyrinter | Placering i gitter, Større og mindre |
| 0 · Tal og former | Riddere og løgnere | Større og mindre |
| 0 · Tal og former | Samle former | Plane figurer |
| 1 · Regnearter | Magiske kvadrater | Talfølger |
| 1 · Regnearter | Trekanttal og kvadrattal | Talfølger, Gange |
| 1 · Regnearter | Kaninernes tal | Talfølger |
| 1 · Regnearter | Broerne i Königsberg | Mønstre |
| 1 · Regnearter | Fire farver er nok | Broerne i Königsberg |
| 1 · Regnearter | Mønstre, der dækker gulvet | Polygoner, Flytninger |
| 1 · Regnearter | Foldning | Spejling og symmetri, Vinkler |
| 1 · Regnearter | Skæve figurer på tern | Samle former, Areal med tern, Parallelle og vinkelrette linjer, Minus, Dele |
| 1 · Regnearter | Gemte klodser | Rumlige figurer, Gange |
| 1 · Regnearter | Tænke flere træk frem | Placering i gitter, Vind hver gang |
| 1 · Regnearter | Og, eller, ikke | Riddere og løgnere, Tabeller og søjlediagrammer |
| 1 · Regnearter | Tal på andre måder | Positionssystem, Gange |
| 2 · Talområder og forhold | Million, milliard, billion | Potenser af ti |
| 2 · Talområder og forhold | En googol | Potenser af ti |
| 2 · Talområder og forhold | Dobbelt så stor | Rumfang af kasser, Potenser |
| 2 · Talområder og forhold | Urets matematik | Dele med rest, Klokken og tid |
| 2 · Talområder og forhold | Tricks med delelighed | Primtal og faktorer, Positionssystem |
| 2 · Talområder og forhold | Papiret med kun én side | Foldning |
| 2 · Talområder og forhold | Hjørner, kanter og flader | Polyedre og cylindre |
| 2 · Talområder og forhold | De fem perfekte legemer | Polyedre og cylindre, Vinkelsum |
| 2 · Talområder og forhold | Spil med to vindere | Vind hver gang, Tabeller og søjlediagrammer |
| 2 · Talområder og forhold | Den korteste vej | Broerne i Königsberg, Plus |
| 2 · Talområder og forhold | Der må være to ens | Dele med rest |
| 2 · Talområder og forhold | Vælg den nemmeste form | Brøk, decimaltal og procent, Gange og dele med brøker |
| 2 · Talområder og forhold | Mål det, du ikke kan nå | Måle vinkler, Målestoksforhold |
| 2 · Talområder og forhold | Pascals trekant | Tælle kombinationer, Talfølger |
| 3 · Algebra og formler | Hvorfor virker tricket? | Udtryk med variable, Regne med negative tal |
| 3 · Algebra og formler | Læg 1 til 100 sammen | Formler, Trekanttal og kvadrattal |
| 4 · Sammenhænge | Det gyldne snit | Kaninernes tal, Forhold |
| 4 · Sammenhænge | Fraktaler | Polygoner, Potenser |
| 5 · Modeller | Andengradsligninger | Parabler, Sætte uden for parentes |
| 5 · Modeller | Kan spillet betale sig? | Sammensat sandsynlighed, Gennemsnit |
| 5 · Modeller | Samme fødselsdag | Sammensat sandsynlighed, Brøk, decimaltal og procent |
| 5 · Modeller | Den fjerde dimension | Koordinatsystemet, Rumlige figurer |
| 5 · Modeller | Hvor stejl er kurven lige her? | Parabler, Grafer over bevægelse |
| 6 · Beviser og uendelighed | Et bevis | Og, eller, ikke, Plus |
| 6 · Beviser og uendelighed | Ét modeksempel er nok | Et bevis |
| 6 · Beviser og uendelighed | Bevis ved modstrid | Et bevis |
| 6 · Beviser og uendelighed | Der er altid et primtal mere | Bevis ved modstrid, Primtal og faktorer |
| 6 · Beviser og uendelighed | Tallet, der ikke er en brøk | Bevis ved modstrid, Irrationelle og reelle tal, Pythagoras |
| 6 · Beviser og uendelighed | Bevis for Pythagoras | Et bevis, Pythagoras, Gange ind i parenteser |
| 6 · Beviser og uendelighed | Dominobeviset | Et bevis, Trekanttal og kvadrattal |
| 6 · Beviser og uendelighed | Hilberts hotel | Talfølger |
| 6 · Beviser og uendelighed | En halv plus en kvart plus | Hilberts hotel, Brøker |
| 6 · Beviser og uendelighed | Større end uendelig | Hilberts hotel, Decimaltal, Bevis ved modstrid |
| 6 · Beviser og uendelighed | Symmetriens regning | Flytninger, Urets matematik |
| 6 · Beviser og uendelighed | Et tal, der ganget med sig selv giver minus 1 | Andengradsligninger, Flytninger |

## Dækning af Fælles Mål

Sammenholdt med Undervisningsministeriets Fælles Mål for matematik (maj 2024).

| Klassetrin | Emne | Koncepter |
|---|---|---|
| Efter 3. | Titalssystem, de fire regningsarter | Positionssystem, Plus, Minus, Gange, Dele |
| Efter 3. | Mønstre, sammenhænge mellem regningsarter | Mønstre, Talfølger, Bytte om og samle |
| Efter 3. | Figurer, symmetri, gitter | Plane figurer, Rumlige figurer, Spejling og symmetri, Placering i gitter |
| Efter 3. | Længde, tid, vægt, omkreds, areal | Måle længde, Klokken og tid, Måle vægt, Omkreds, Areal med tern |
| Efter 3. | Tabeller, diagrammer, chance | Sortere og tælle data, Tabeller og søjlediagrammer, Chance, Chanceforsøg |
| Efter 6. | Brøker, decimaltal, negative tal, procent, potenser, pi | Brøker, Decimaltal, Negative tal, Procent, Potenser, Pi og cirklens omkreds |
| Efter 6. | Hverdagsøkonomi | Penge og budget |
| Efter 6. | Lighedstegn, variable, uformelle ligninger | Lighedstegnet, Variable, Ubekendte |
| Efter 6. | Polygoner, vinkler, linjer, flytninger, koordinatsystem | Polygoner, Vinkler, Parallelle og vinkelrette linjer, Flytninger, Koordinatsystemet |
| Efter 6. | Areal, rumfang, polyedre, cylindre, cirkler | Areal af trekanter og firkanter, Rumfang af kasser, Polyedre og cylindre, Cirklen |
| Efter 6. | Frekvens, deskriptorer, simulering | Hyppighed og frekvens, Median, typetal og variationsbredde, Gennemsnit, Simulere chance |
| Efter 9. | Regningsarternes hierarki, reelle tal, rødder | Regnearternes rækkefølge, Irrationelle og reelle tal, Kvadratrod |
| Efter 9. | Procentuel vækst, rente, lån, opsparing | Procentvis ændring, Rente, Renters rente, lån og opsparing |
| Efter 9. | Ligninger, uligheder, ligningssystemer, omskrivning | Ligninger, Uligheder, To ligninger med to ubekendte, Gange ind i parenteser, Sætte uden for parentes |
| Efter 9. | Lineære og ikke-lineære funktioner | Lineære funktioner, Parabler, Eksponentiel vækst |
| Efter 9. | Ligedannethed, konstruktion, rumlig tegning | Ligedannethed, Præcise konstruktioner, Tegne rum på papir |
| Efter 9. | Pythagoras, trigonometri, afstande | Pythagoras, Trigonometri, Afstand mellem punkter |
| Efter 9. | Enheder, formler for areal og rumfang, skalering | Omregne enheder, Cirklens areal, Rumfang af prismer og cylindre, Længde-, areal- og rumfangsforhold |
| Efter 9. | Stikprøver, sammenhæng mellem data, kritisk vurdering | Stikprøver, Sammenhæng mellem datasæt, Kritisk blik på statistik |
| Efter 9. | Udfaldsrum, tællemåder, sammensat sandsynlighed, modeller | Udfald og sandsynlighed, Tælle kombinationer, Sammensat sandsynlighed, Sandsynlighedsmodeller |

**Bevidst udeladt som koncepter:**

- Regneark, geometriprogrammer og CAS. Det er værktøjer.
- Problemløsning, modellering og ræsonnement. Det er måder at arbejde på og hører til i opgavetyperne.

**Efter 9. klasse:** Andengradsligninger, kvadratsætninger og sinus- og cosinusrelationer kan bygges direkte ovenpå.

Kilder: [Fælles Mål](https://www.uvm.dk/-/media/filer/uvm/udd/folke/pdf24/maj/240513-faellesmaal-matematik.pdf) og [andet udkast til ny fagplan, juni 2026](https://uvm.dk/media/115b23fj/260624-fagplan-for-matematik-juni-2026.pdf)
