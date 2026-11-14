# GymManager

Namizna aplikacija za upravljanje fitnes centra (člani, članarine, vadbe, obiski, QR vstop, prijava s telefonom).
Šolski projekt pri predmetu **Programiranje 2**.

## Tehnologije

- C#, Windows Forms, .NET Framework 4.8
- SQLite (`System.Data.SQLite.Core`) – baza `gymmanager.db` se ustvari samodejno poleg `.exe`
- BCrypt.Net-Next – hashiranje gesel

## Zagon

1. Odpri `GymManager.sln` v Visual Studiu.
2. Build → Build Solution (NuGet paketi se prenesejo samodejno).
3. Zaženi s F5.

## Testni računi

Ustvarijo se samodejno ob prvem zagonu:

| Vloga | E-mail | Geslo |
|---|---|---|
| Administrator | `admin@gym.si` | `admin123` |
| Receptor | `recepcija@gym.si` | `recepcija123` |
| Član | `clan@gym.si` | `clan123` |

## Funkcije

- **Začetna stran za goste:** uvod s fotografijo, o nas, ponudba, cenik članarin iz baze, urnik tega tedna, kontakt. Besedila ureja admin (slovensko in angleško).
- **Registracija novega člana:** ob izbiri članarine se ustvari član in članarina s statusom „Čaka na plačilo“ (v eni transakciji).
- **Prijava** z e-mailom in geslom (BCrypt), vloge admin / receptor / član.
- **Glavno okno** s stranskim menijem, ki se prilagodi vlogi (pravice se preverijo tudi ob kliku).
- Temna in svetla tema, preklop slovenščina / angleščina.

_(dopolnjujem po fazah)_

## Posnetki zaslona

_(prostor za posnetke)_
