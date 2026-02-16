# Stavový vzor v softwaru pro kávovar

## Proè je použit stavový vzor (State Pattern)?

Stavový vzor umožòuje objektu mìnit své chování podle aktuálního vnitøního stavu, aniž by bylo nutné používat složité vìtvení (if-else nebo switch). Každý stav je reprezentován samostatnou tøídou, která definuje konkrétní chování pro daný stav.

## K èemu slouží v tomto projektu?

V softwaru pro moderní kávovar se hlavní tlaèítko chová rùznì podle toho, co kávovar právì dìlá:
- **Èekání:** tlaèítko spustí nabídku nápojù.
- **Mletí kávy:** tlaèítko proces okamžitì zruší.
- **Nalévání horké vody:** tlaèítko je neaktivní kvùli bezpeènosti.

Díky stavovému vzoru je logika pro jednotlivé situace pøehlednì oddìlena do samostatných tøíd. Hlavní tøída kávovaru pouze deleguje stisk tlaèítka na aktuální stavový objekt. To zjednodušuje kód, usnadòuje údržbu a rozšiøování (napøíklad o nové stavy).

## Výhody tohoto pøístupu

- **Pøehlednost:** Každý stav má vlastní tøídu s jasnì definovaným chováním.
- **Snadná rozšiøitelnost:** Pøidání nového stavu znamená vytvoøení nové tøídy bez zásahu do stávající logiky.
- **Bezpeènost:** Minimalizuje riziko chyb zpùsobených složitým vìtvením.