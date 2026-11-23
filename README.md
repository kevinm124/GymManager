# 🏋️ GymManager

> A desktop application for running a fitness centre – members, memberships, group classes, check-ins with QR codes and sign-in with your phone. Built with C# Windows Forms and SQLite.

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=.net&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

## 📋 About

GymManager is a Windows Forms desktop application for managing a gym: a public start page for visitors, online registration, memberships and payments, a weekly class schedule with bookings, visit tracking and statistics.

Its two special features are a **self-service QR kiosk** at the entrance (members check in and out by showing their QR code to a webcam) and **sign-in with your phone** – scan a QR code on the computer and confirm the sign-in on your phone, similar to Discord or WhatsApp Web.

It was developed as a school project for the **Programming 2** course.

The app has three roles – **admin**, **receptionist** and **member** – and the menu adapts to the signed-in user. The whole interface can be switched between **Slovenian and English** at any time, in a **dark or light** theme.

---

## ✨ Features

### 🌐 For visitors

- 🏠 **Start page** with an intro photo, about us, services, the price list and this week's class schedule – all texts are editable by the admin in both languages
- 📝 **Online registration** – choose a membership and create an account; the membership waits for payment at the reception

### 🙋 For members

- 👤 **My profile** – profile photo, personal details, password change, membership and weight summary
- 🪪 **My membership** – days left with a progress bar, an expiry reminder 3 days before, history, and a **personal QR code** that can be saved as an image or printed as a membership card
- 📅 **Classes** – weekly calendar, book and cancel with one click (capacity rules are enforced)
- ⚖️ **My weight** – weight log with a line chart, change since the start and **BMI** with its category
- 🚪 **My visits** – visits this month compared with last month, average duration and full history

### 🧑‍💼 For receptionists

- 📊 **Dashboard** – active members, who is in the gym now, visits and revenue this month, a 14-day visits chart, today's classes and memberships that are about to expire
- 👥 **Members** – search by name, e-mail or ID, filters by membership status, add and edit members
- 💳 **Memberships** – sell and extend (an extension starts the day after the current one ends), confirm payments of online registrations, automatic expiry
- ✅ **Check-in desk** – find a member (or scan their QR code) and see in big colours whether they may enter; check-in, check-out, people in the gym, visit history
- 🗓️ **Class schedule** – weekly calendar in the style of a booking calendar, overlapping-room checks, booked members list, cancelling classes

### 🛡️ For admins

- 📈 **Statistics** – revenue by month, check-ins by hour of the day and memberships sold by type
- 🧾 **Price list, class types and staff** (there is always at least one admin left)
- ⚙️ **Settings** – gym details, theme, start page language and texts, and **one-click demo data**

### 📷 QR kiosk

- Full-screen kiosk for the computer at the entrance, using any webcam (AForge + ZXing)
- The **same QR code** records the arrival and, later, the departure – *"Welcome, Maja!"* / *"Goodbye, Maja! You were in the gym for 1 h 25 min."*
- The same entry rules as at the reception desk (valid membership, account active, not already inside)
- Works without a camera too: manual entry or a USB barcode scanner
- Protection against reading the same code twice, and exiting the kiosk requires a staff password

### 📱 Sign in with your phone

- The sign-in window shows a QR code with a one-time token that is valid for 2 minutes
- The phone opens a mobile sign-in page served by a small web server built into the app
- **First time:** e-mail and password, with *"Remember this phone"*. **Next time:** just *"Sign in as Ana Novak? – Confirm"*
- Only a SHA-256 hash of the phone token is stored, the cookie is HttpOnly, and a code is blocked after 5 wrong passwords
- Built on `TcpListener`, so it needs no admin rights or extra setup – Windows only asks once to allow it through the firewall

---

## 📸 Screenshots

> All people and data in these screenshots are generated demo data.

<table>
  <tr>
    <td align="center">
      <img src="screenshots/landing.png" width="400" />
      <br />
      <sub><b>🏠 Start page for visitors</b></sub>
    </td>
    <td align="center">
      <img src="screenshots/landing-pricing.png" width="400" />
      <br />
      <sub><b>💶 Price list from the database</b></sub>
    </td>
  </tr>
  <tr>
    <td align="center">
      <img src="screenshots/login.png" width="250" />
      <br />
      <sub><b>🔐 Sign in</b></sub>
    </td>
    <td align="center">
      <img src="screenshots/phone-login-qr.png" width="250" />
      <br />
      <sub><b>📱 Sign in with your phone</b></sub>
    </td>
  </tr>
</table>

<img src="screenshots/dashboard.png" width="100%" />
<p align="center"><sub><b>Dashboard – key numbers, visits chart, today's classes and expiring memberships</b></sub></p>

<img src="screenshots/kiosk.png" width="100%" />
<p align="center"><sub><b>QR kiosk at the entrance</b></sub></p>

<img src="screenshots/check-in.png" width="100%" />
<p align="center"><sub><b>Check-in desk – entry status, people in the gym and kiosk mode</b></sub></p>

<img src="screenshots/schedule.png" width="100%" />
<p align="center"><sub><b>Weekly class schedule with bookings</b></sub></p>

<img src="screenshots/members.png" width="100%" />
<p align="center"><sub><b>Members with membership status</b></sub></p>

<img src="screenshots/memberships.png" width="100%" />
<p align="center"><sub><b>Memberships – sales, extensions and payments</b></sub></p>

<img src="screenshots/statistics.png" width="100%" />
<p align="center"><sub><b>Statistics for the admin</b></sub></p>

<table>
  <tr>
    <td align="center">
      <img src="screenshots/member-profile.png" width="400" />
      <br />
      <sub><b>👤 Member profile</b></sub>
    </td>
    <td align="center">
      <img src="screenshots/member-membership-qr.png" width="400" />
      <br />
      <sub><b>🪪 Membership and personal QR code</b></sub>
    </td>
  </tr>
  <tr>
    <td align="center">
      <img src="screenshots/member-classes.png" width="400" />
      <br />
      <sub><b>📅 Booking classes</b></sub>
    </td>
    <td align="center">
      <img src="screenshots/member-weight.png" width="400" />
      <br />
      <sub><b>⚖️ Weight log with BMI</b></sub>
    </td>
  </tr>
</table>

<img src="screenshots/settings.png" width="100%" />
<p align="center"><sub><b>Settings – gym details, theme, start page texts and demo data</b></sub></p>

<img src="screenshots/dashboard-light.png" width="100%" />
<p align="center"><sub><b>Light theme</b></sub></p>

---

## 🛠️ Tech Stack

| Technology | Purpose |
|------------|---------|
| **C#** | Programming language |
| **.NET Framework 4.8** | Runtime |
| **Windows Forms** | GUI framework (custom dark/light theme, every form editable in the Designer) |
| **SQLite** (`System.Data.SQLite.Core`) | Local database |
| **BCrypt.Net-Next** | Password hashing |
| **QRCoder** | Generating QR codes |
| **ZXing.Net** | Reading QR codes from the webcam |
| **AForge.Video.DirectShow** | Webcam capture for the kiosk |
| **DataVisualization Charts** | Charts on the dashboard, statistics and weight log |
| **TcpListener** (built into .NET) | Small web server for signing in with a phone |

## 📁 Project Structure

```
GymManager/
├── Obrazci/          # Forms and UserControls (every screen has a .Designer.cs)
├── Baza/             # Database connection, schema and SQL queries
│   └── PovezavaBaze.cs
├── Modeli/           # Data models
├── Kontrole/         # Custom controls – rounded card, buttons, weekly calendar
├── Pomocniki/        # Helpers – theme, translations, session, permissions, rules,
│                     #           QR codes, web server, phone sign-in, demo data
├── Slike/            # Start page images (profile photos are stored here at runtime)
└── screenshots/      # README screenshots
```

## 🗄️ Database Schema

The SQLite database (`gymmanager.db`) is created automatically next to the executable on first launch.

- `uporabniki` — Users (admins, receptionists and members) with roles, profile photo and personal QR code
- `vrste_clanarin` — Membership types (price list)
- `clanarine` — Memberships with status *awaiting payment / active / expired / cancelled*
- `placila` — Payments
- `vrste_vadb` — Class types (with colour and duration)
- `termini_vadb` — Scheduled classes (trainer, room, capacity)
- `prijave_vadbe` — Class bookings
- `obiski` — Visits (check-in and check-out)
- `teza_vnosi` — Members' weight log
- `prijavni_zetoni` — One-time tokens for signing in with a phone
- `naprave` — Remembered phones (only a hash of the token is stored)
- `nastavitve` — Settings and the start page texts in both languages

## 🚀 Getting Started

### Prerequisites

- Visual Studio 2022 or newer (Community Edition is fine) with the *.NET desktop development* workload
- .NET Framework 4.8
- Windows 10/11

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/kevinm124/GymManager.git
   ```

2. **Open the solution**
   - Open `GymManager.sln` in Visual Studio

3. **Build and run**
   - Press `F5` – NuGet packages are restored automatically

### Running on another computer

No installation is needed: copy the whole `bin\Debug` (or `bin\Release`) folder – including the `x64` and `x86` folders and the `Slike` folder – to a location you can write to (for example *Documents*, not *Program Files*) and run `GymManager.exe`.

### Default Login

| Role | E-mail | Password |
|---|---|---|
| Admin | `admin@gym.si` | `admin123` |
| Receptionist | `recepcija@gym.si` | `recepcija123` |
| Member | `clan@gym.si` | `clan123` |

**Demo data:** in *Settings → Demo data* the app adds 26 members with six months of memberships and payments, around 400 visits, two weeks of classes with bookings and a weight log for the test member. All demo members use the password `demo123` (for example `luka.kovac@demo.si`).

### Signing in with a phone

- The phone and the computer must be on the **same network** – for a presentation, a mobile hotspot works best (school Wi-Fi often blocks connections between devices)
- The first time, Windows asks whether to allow the app through the firewall – allow it for **private and public** networks
- The connection is plain HTTP because it stays inside the local network; a real product would use HTTPS and a cloud server

## 🎓 Learning Outcomes

Through this project, I gained hands-on experience with:

- Object-oriented programming in C# and event-driven Windows Forms development
- Designing a relational SQLite database, SQL queries with `JOIN`, `GROUP BY` and aggregate functions
- Transactions for operations that must succeed or fail as a whole (registration, class booking, demo data)
- Business rules – membership extensions, class capacity, entry rules
- Password security with BCrypt and secure random tokens
- Generating and reading QR codes and working with a webcam
- Networking basics – writing a minimal HTTP server with `TcpListener`, cookies and the local network
- Threads and safely updating the UI from a background thread
- Charts, custom-drawn controls, theming and multi-language support
- Working with AI tools for development assistance

## 📝 License

This project is licensed under the MIT License — see the [LICENSE](LICENSE.txt) file for details.

## 👤 Author

**Kevin Markoja**

- School: Ekonomska šola Murska Sobota, Višja strokovna šola
- Program: Informatika in računalništvo
- Course: Programming 2

## 🙏 Acknowledgments

- **Claude AI** — For assistance with the more advanced features (QR kiosk, phone sign-in, charts)
- **System.Data.SQLite** — For the database engine
- **BCrypt.Net-Next** — For password hashing
- **QRCoder** and **ZXing.Net** — For creating and reading QR codes
- **AForge.NET** — For webcam capture

> Code identifiers are in Slovenian, as required by the school project.

---

⭐ If you found this project helpful or interesting, consider giving it a star!
