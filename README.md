# APBD-Cw2-s33262

## Opis projektu
Projekt przedstawia konsolową aplikację w C#, która obsługuje uczelnianą wypożyczalnię sprzętu.
System pozwala dodawać użytkowników i sprzęt, wypożyczać sprzęt, zwracać go, oznaczać jako niedostępny oraz generować prosty raport podsumowujący stan wypożyczalni.

## Funkcjonalności
Aplikacja obsługuje:
- dodawanie użytkowników do systemu,
- dodawanie różnych typów sprzętu,
- wyświetlanie całej listy sprzętu,
- wyświetlanie wyłącznie sprzętu dostępnego,
- wypożyczanie sprzętu użytkownikowi,
- zwrot sprzętu wraz z naliczeniem kary za opóźnienie,
- oznaczanie sprzętu jako niedostępnego,
- wyświetlanie aktywnych wypożyczeń użytkownika,
- wyświetlanie przeterminowanych wypożyczeń,
- generowanie raportu końcowego.

## Struktura projektu
Projekt został podzielony na:
- `Enums` – typy wyliczeniowe,
- `Models` – klasy domenowe,
- `Services` – logika biznesowa,
- `Program.cs` – scenariusz demonstracyjny.

## Najważniejsze klasy
### Models
- `Equipment` – abstrakcyjna klasa bazowa dla sprzętu,
- `Laptop`, `Projector`, `Camera` – konkretne typy sprzętu,
- `User` – abstrakcyjna klasa bazowa użytkownika,
- `Student`, `Employee` – typy użytkowników,
- `Rental` – klasa opisująca wypożyczenie.

### Services
- `RentalService` – odpowiada za operacje biznesowe, limity i kary.

## Decyzje projektowe
Kod został rozdzielony na model domenowy, logikę biznesową i warstwę demonstracyjną.
Dzięki temu `Program.cs` nie zawiera całej logiki aplikacji, a jedynie pokazuje przykładowy scenariusz działania.

Zastosowałem klasy abstrakcyjne `Equipment` i `User`, ponieważ różne typy sprzętu i użytkowników mają część danych wspólnych.
Pozwala to uniknąć duplikacji kodu i lepiej odzwierciedla model domeny.

Reguły biznesowe, takie jak limity wypożyczeń i naliczanie kary, zostały umieszczone w `RentalService` w jednym miejscu.
Dzięki temu są czytelne i łatwe do zmiany.

## Kohezja, coupling i odpowiedzialności klas
Każda klasa ma jedno główne zadanie:
- klasy z `Models` opisują dane,
- `RentalService` wykonuje operacje na danych,
- `Program.cs` uruchamia scenariusz demonstracyjny.

Ograniczenie coupling widać w tym, że logika wypożyczania nie została rozproszona po wielu plikach, tylko znajduje się w serwisie.
Dzięki temu zmiana zasad biznesowych nie wymaga poprawiania całego projektu.

## Instrukcja uruchomienia
### Rider
1. Otwórz solution `APBD-Cw2-s33262.sln` w Riderze.
2. Ustaw projekt jako uruchamiany.
3. Kliknij `Run`.

### Konsola
```bash
dotnet run