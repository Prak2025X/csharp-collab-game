# Gra tekstowa – Rybak

## Opis projektu

Projekt przedstawia tekstową grę konsolową napisaną w języku C#. Gracz porusza się pomiędzy czterema pomieszczeniami, zbiera przedmioty i wykonuje zadania potrzebne do uruchomienia zasilania oraz ukończenia gry.

Celem gry jest zdobycie karty, odnalezienie bezpiecznika, naprawienie zasilania i dotarcie do wyjścia, zanim skończy się energia.

## Funkcjonalności

- Poruszanie się pomiędzy czterema pokojami.
- Wyświetlanie mapy pomieszczeń.
- Sprawdzanie opisu aktualnego pokoju.
- Wyświetlanie statusu gry.
- Zbieranie karty dostępu.
- Zbieranie bezpiecznika.
- Naprawianie zasilania.
- System energii ograniczający liczbę ruchów.
- Możliwość wygrania lub przegrania gry.
- Zapamiętywanie odkrytych pomieszczeń.
- Wyświetlanie liczby odkrytych pomieszczeń.
- Możliwość rozpoczęcia nowej gry.
- Obsługa komend niezależnie od wielkości liter i skrajnych spacji.

## Sterowanie

| Komenda | Działanie |
|---|---|
| `start` | Rozpoczęcie lub zresetowanie gry |
| `lewo` | Ruch w lewo |
| `prawo` | Ruch w prawo |
| `gora` | Ruch w górę |
| `karta` | Podniesienie karty |
| `bezpiecznik` | Podniesienie bezpiecznika |
| `napraw` | Naprawienie zasilania |
| `wyjdz` | Próba opuszczenia budynku |
| `mapa` | Wyświetlenie mapy |
| `pomoc` | Wyświetlenie dostępnych komend |
| `opis` | Wyświetlenie opisu pomieszczenia |
| `status` | Wyświetlenie aktualnego stanu gry |
| `odkrycia` | Wyświetlenie odkrytych pomieszczeń |
| `koniec` | Zakończenie aplikacji |

## Zasady gry

- Gracz rozpoczyna rozgrywkę w recepcji.
- Każdy ruch może zużywać energię.
- Gracz musi zdobyć kartę dostępu i bezpiecznik.
- Następnie musi naprawić zasilanie.
- Po wykonaniu wymaganych czynności może spróbować opuścić budynek.
- Jeśli energia spadnie do zera, gracz przegrywa.
- Po zakończeniu gry można rozpocząć nową rozgrywkę.

## Technologie

- Język programowania: C#
- Platforma: .NET 10
- TargetFramework: `net10.0`

## Repozytorium

https://github.com/Prak2025X/csharp-collab-game

## Uruchomienie projektu

Wymagany jest zainstalowany .NET 10 SDK.

1. Sklonuj repozytorium:

```bash
git clone git@github.com:Prak2025X/csharp-collab-game.git