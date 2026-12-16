# GymManager

A desktop application for running a fitness centre: members, memberships and payments, group classes, check-ins with QR codes and signing in with a phone. Built with C# Windows Forms and SQLite.

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_Framework_4.8-512BD4?style=for-the-badge&logo=.net&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

## About

GymManager covers the whole daily routine of a gym in one program. Visitors see a start page with the gym's offer, price list and class schedule and can register on their own. Receptionists sell and extend memberships, confirm payments and check members in and out. Members see their membership, book group classes and keep a weight log. The admin manages staff, prices, class types and settings and follows the business in a statistics view.

Two features go beyond a typical school project:

- **QR kiosk.** Every member has a personal QR code. A full-screen kiosk at the entrance reads it with a webcam and records the arrival or the departure on its own.
- **Signing in with a phone.** The sign-in window shows a QR code; the user scans it with a phone and confirms the sign-in there, similar to Discord or WhatsApp Web.

The app has three roles (admin, receptionist and member), and the menu adapts to the signed-in user. The interface can be switched between Slovenian and English at any time and comes in a dark and a light theme.

The project was developed for the Programming 2 course.

## Features

### Visitors
- Start page with an intro, about us, services, the price list and this week's class schedule. All texts are editable by the admin in both languages.
- Online registration: the visitor picks a membership and creates an account; the membership waits for payment at the reception.

### Members
- **My profile:** profile photo, personal details, password change, a summary of the membership and the current weight.
- **My membership:** days left with a progress bar, a reminder 3 days before expiry, history, and a personal QR code that can be saved as an image or printed as a membership card.
- **Classes:** weekly calendar; booking and cancelling with one click. A class cannot be overbooked.
- **My weight:** weight log with a line chart, the change since the start and the BMI with its category.
- **My visits:** visits this month compared with last month, average duration and the full history.

### Receptionists
- **Dashboard:** active members, who is in the gym now, visits and revenue this month, a 14-day visits chart, today's classes and memberships that are about to expire.
- **Members:** search by name, e-mail or ID, filters by membership status, adding and editing members. A member with payments can only be deactivated, not deleted.
- **Memberships:** selling and extending (an extension starts the day after the current membership ends and is possible only in the last 7 days), confirming payments of online registrations, automatic expiry.
- **Check-in desk:** find a member or scan their QR code and see in large colours whether they may enter; check-in, check-out, people currently in the gym and the visit history.
- **Class schedule:** weekly calendar, a check that a room is not double-booked, the list of booked members, cancelling classes.

### Admins
- **Statistics:** revenue by month, check-ins by hour of the day and memberships sold by type.
- **Price list, class types and staff.** There is always at least one active admin left.
- **Settings:** gym details, theme, start page language and texts, and one-click demo data.

### QR kiosk
- Full-screen kiosk for a computer at the entrance, using any webcam.
- The same QR code records the arrival and, at least two minutes later, the departure ("Goodbye, Maja! You were in the gym for 1 h 25 min.").
- The same entry rules as at the reception desk: an active account, a valid membership and not already inside.
- Works without a camera as well, with manual entry or a USB barcode scanner.
- The same code is ignored for five seconds, so it is not read twice, and leaving the kiosk requires a staff password.

### Signing in with a phone
- The sign-in window shows a QR code with a one-time token that is valid for two minutes.
- The phone opens a mobile sign-in page served by a small web server built into the app.
- The first time, the user enters the e-mail and password and can choose to remember the phone. Next time the phone only asks "Sign in as Ana Novak?" with a Confirm button.
- Only a SHA-256 hash of the phone token is stored, the cookie is HttpOnly, and a code stops working after five wrong passwords.
- The server is built on `TcpListener`, so it needs no admin rights or extra setup. Windows only asks once to allow the app through the firewall.

## Screenshots

All people and data in the screenshots are generated demo data.

<table>
  <tr>
    <td align="center">
      <img src="screenshots/landing.png" width="400" />
      <br />
      <sub><b>Start page for visitors</b></sub>
    </td>
    <td align="center">
      <img src="screenshots/landing-pricing.png" width="400" />
      <br />
      <sub><b>Price list from the database</b></sub>
    </td>
  </tr>
  <tr>
    <td align="center">
      <img src="screenshots/login.png" width="250" />
      <br />
      <sub><b>Sign in</b></sub>
    </td>
    <td align="center">
      <img src="screenshots/phone-login-qr.png" width="250" />
      <br />
      <sub><b>Sign in with a phone</b></sub>
    </td>
  </tr>
</table>

<img src="screenshots/dashboard.png" width="100%" />
<p align="center"><sub><b>Dashboard: key numbers, visits chart, today's classes and expiring memberships</b></sub></p>

<img src="screenshots/kiosk.png" width="100%" />
<p align="center"><sub><b>QR kiosk at the entrance</b></sub></p>

<img src="screenshots/check-in.png" width="100%" />
<p align="center"><sub><b>Check-in desk: entry status, people in the gym and kiosk mode</b></sub></p>

<img src="screenshots/schedule.png" width="100%" />
<p align="center"><sub><b>Weekly class schedule with bookings</b></sub></p>

<img src="screenshots/members.png" width="100%" />
<p align="center"><sub><b>Members with their membership status</b></sub></p>

<img src="screenshots/memberships.png" width="100%" />
<p align="center"><sub><b>Memberships: sales, extensions and payments</b></sub></p>

<img src="screenshots/statistics.png" width="100%" />
<p align="center"><sub><b>Statistics for the admin</b></sub></p>

<table>
  <tr>
    <td align="center">
      <img src="screenshots/member-profile.png" width="400" />
      <br />
      <sub><b>Member profile</b></sub>
    </td>
    <td align="center">
      <img src="screenshots/member-membership-qr.png" width="400" />
      <br />
      <sub><b>Membership and personal QR code</b></sub>
    </td>
  </tr>
  <tr>
    <td align="center">
      <img src="screenshots/member-classes.png" width="400" />
      <br />
      <sub><b>Booking classes</b></sub>
    </td>
    <td align="center">
      <img src="screenshots/member-weight.png" width="400" />
      <br />
      <sub><b>Weight log with BMI</b></sub>
    </td>
  </tr>
</table>

<img src="screenshots/settings.png" width="100%" />
<p align="center"><sub><b>Settings: gym details, theme, start page texts and demo data</b></sub></p>

<img src="screenshots/dashboard-light.png" width="100%" />
<p align="center"><sub><b>Light theme</b></sub></p>

## Tech stack

| Technology | Purpose |
|------------|---------|
| C# | Programming language |
| .NET Framework 4.8 | Runtime |
| Windows Forms | User interface (own dark and light theme, every form editable in the Designer) |
| SQLite (`System.Data.SQLite.Core`) | Local database |
| BCrypt.Net-Next | Password hashing |
| QRCoder | Creating QR codes |
| ZXing.Net | Reading QR codes from the webcam |
| AForge.Video.DirectShow | Webcam capture for the kiosk |
| DataVisualization Charts | Charts on the dashboard, in the statistics and in the weight log |
| TcpListener (built into .NET) | Small web server for signing in with a phone |

## Project structure

```
GymManager/
├── Obrazci/          Forms and UserControls (every screen has its .Designer.cs)
├── Baza/             Database connection, schema and SQL queries
├── Modeli/           Data models
├── Kontrole/         Custom controls: rounded card, buttons, weekly calendar
├── Pomocniki/        Helpers: theme, translations, session, permissions, business rules,
│                     QR codes, web server, phone sign-in, demo data
├── Slike/            Start page images (profile photos are stored here at runtime)
└── screenshots/      Screenshots for this README
```

Business rules live in their own classes (for example `ClanarinePravila`, `PrijavaNaVadbo` and `Vstop`), so every form uses the same rules. The entry rule, for instance, is shared by the reception desk and the kiosk.

## Database

The SQLite database `gymmanager.db` is created automatically next to the executable on the first start.

| Table | Contents |
|-------|----------|
| `uporabniki` | Users (admins, receptionists and members) with role, password hash, profile photo and personal QR code |
| `vrste_clanarin` | Membership types (price list) |
| `clanarine` | Memberships: awaiting payment, active, expired or cancelled |
| `placila` | Payments |
| `vrste_vadb` | Class types with colour and duration |
| `termini_vadb` | Scheduled classes: trainer, room, capacity |
| `prijave_vadbe` | Class bookings |
| `obiski` | Visits: check-in and check-out |
| `teza_vnosi` | Members' weight log |
| `prijavni_zetoni` | One-time tokens for signing in with a phone |
| `naprave` | Remembered phones (only a hash of the token is stored) |
| `nastavitve` | Settings and the start page texts in both languages |

All queries use parameters, foreign keys are enforced, and operations that change several tables at once (registration, selling a membership, booking a class, demo data) run in a transaction.

## Getting started

### Requirements

- Windows 10 or 11
- Visual Studio 2022 or newer (the Community edition is enough) with the *.NET desktop development* workload
- .NET Framework 4.8

### Running from source

1. Clone the repository:
   ```bash
   git clone https://github.com/kevinm124/GymManager.git
   ```
2. Open `GymManager.sln` in Visual Studio.
3. Press `F5`. NuGet packages are restored automatically.

### Running on another computer

No installation is needed. Copy the whole `bin\Debug` (or `bin\Release`) folder, including the `x64`, `x86` and `Slike` folders, to a location you can write to (for example *Documents*, not *Program Files*) and run `GymManager.exe`.

### Default accounts

| Role | E-mail | Password |
|------|--------|----------|
| Admin | `admin@gym.si` | `admin123` |
| Receptionist | `recepcija@gym.si` | `recepcija123` |
| Member | `clan@gym.si` | `clan123` |

**Demo data:** *Settings → Demo data* adds 26 members with six months of memberships and payments, around 400 visits, two weeks of classes with bookings and a weight log for the test member. All demo members use the password `demo123` (for example `luka.kovac@demo.si`).

### Signing in with a phone

- The phone and the computer must be on the same network. For a presentation, a mobile hotspot works best, because school and public Wi-Fi networks often block connections between devices.
- The first time, Windows asks whether to allow the app through the firewall. Allow it for private and public networks.
- The connection is plain HTTP because it stays inside the local network. A real product would use HTTPS and a server in the cloud.

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE.txt) file for details.

## Author

**Kevin Markoja**

- School: Ekonomska šola Murska Sobota, Višja strokovna šola
- Programme: Informatika in računalništvo
- Course: Programming 2

## Acknowledgments

- **Claude Code** for assistance with the more advanced features (QR kiosk, phone sign-in, charts)
- **System.Data.SQLite** for the database engine
- **BCrypt.Net-Next** for password hashing
- **QRCoder** and **ZXing.Net** for creating and reading QR codes
- **AForge.NET** for webcam capture

Code identifiers are in Slovenian, as required by the school project.
