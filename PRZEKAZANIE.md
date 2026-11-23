### PRZEKAZANIE.md

```markdown
# Przekazanie projektu – Rybak

## 1. Informacje o projekcie

- Nazwa zespołu: Rybak
- Repozytorium: https://github.com/Prak2025X/csharp-collab-game
- Język programowania: C#
- TargetFramework: `net10.0`
- Lider pierwszej integracji: Prak2025X

## 2. Aktualny stan projektu

Gra tekstowa obsługuje poruszanie się pomiędzy czterema pokojami oraz wykonywanie zadań niezbędnych do ukończenia rozgrywki.

Zaimplementowane funkcjonalności:

- Poruszanie się pomiędzy pokojami.
- Wyświetlanie mapy.
- Wyświetlanie pomocy i opisów.
- Sprawdzanie statusu gry.
- Zbieranie karty dostępu.
- Zbieranie bezpiecznika.
- Naprawianie zasilania.
- System energii.
- Warunki zwycięstwa i przegranej.
- Zapamiętywanie odkrytych pomieszczeń.
- Wyświetlanie liczby odkrytych pomieszczeń.
- Resetowanie stanu gry.

## 3. Wyniki testowania

Przeprowadzono 28 prób odbiorowych opisanych w pliku `TESTY.md`.

Wszystkie zapisane próby zakończyły się zgodnie z oczekiwaniami.

Sprawdzono między innymi:

- Poprawność poruszania się.
- Reakcję na nieprawidłowe ruchy.
- Zbieranie przedmiotów.
- Naprawę zasilania.
- Zużywanie energii.
- Warunki zwycięstwa.
- Warunki przegranej.
- Resetowanie gry.
- Zapamiętywanie odkrytych pomieszczeń.
- Obsługę komend po zakończeniu gry.
- Obsługę wielkości liter i spacji.

## 4. Droga do zwycięstwa

Sprawdzona sekwencja komend pozwalająca wygrać:

```text
start
karta
prawo
bezpiecznik
prawo
napraw
prawo
wyjdz