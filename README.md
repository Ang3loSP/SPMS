# Smart Parking Management System (SPMS)

A C# console application for managing CBD parking slot reservations.
Built as part of the NQF Level 5 Software Development Life Cycle Formative Assessment 1.

**Developer:** Angelo Puza  
**Institution:** Academic Institute of Excellence (AIE)  
**Lecturer:** Brendon Magwagwa  
**Framework:** .NET 8 Console Application

---

## What It Does

SPMS replaces a manual, paper-based parking management process used by a South African municipality.
It gives registered users the ability to view available slots, make reservations & cancel them.
Administrators can monitor all active reservations & reset any slot's status.

All six functional requirements are implemented:

| FR | Description |
|---|---|
| FR1 | User authentication — login with username & password |
| FR2 | View all parking slots & their current status |
| FR3 | Reserve a free slot / cancel an active reservation |
| FR4 | Slot state transitions enforced (Free → Reserved → Free / Occupied → Free) |
| FR5 | Administrator oversight — view all reservations & reset any slot |
| FR6 | Real-time consistency — every change reflects immediately in the slot list |

---

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 (Community edition is free) **or** any terminal with the `dotnet` CLI

---

## Project Structure

```
SPMS_SourceCode/
├── SPMS.sln                          # Visual Studio solution file
└── SPMS/
    ├── SPMS.csproj                   # Project file — targets net8.0
    ├── Program.cs                    # Entry point & dependency composition
    │
    ├── Models/
    │   ├── SlotStatus.cs             # Enum: Free | Reserved | Occupied
    │   ├── UserRole.cs               # Enum: RegisteredUser | Administrator
    │   ├── User.cs                   # User entity
    │   ├── ParkingSlot.cs            # Parking slot entity
    │   └── Reservation.cs            # Reservation entity
    │
    ├── Repositories/
    │   ├── IUserRepository.cs        # User repository interface
    │   ├── ISlotRepository.cs        # Slot repository interface
    │   ├── IReservationRepository.cs # Reservation repository interface
    │   ├── InMemoryUserRepository.cs # In-memory implementation (seeded with 2 users)
    │   ├── InMemorySlotRepository.cs # In-memory implementation (seeded with 8 slots)
    │   └── InMemoryReservationRepository.cs
    │
    ├── Services/
    │   ├── UserService.cs            # FR1: ValidateLogin()
    │   ├── SlotService.cs            # FR2 & FR4: GetAllSlots(), UpdateStatus(), AdminResetSlot()
    │   └── ReservationService.cs     # FR3 & FR5: CreateReservation(), CancelReservation()
    │
    └── Views/
        ├── ConsoleHelper.cs          # Shared helpers: PrintError, TryReadInt, Confirm, Pause
        ├── LoginView.cs              # Login prompt with password masking
        ├── SlotView.cs               # Slot list, reserve & cancel flows
        ├── AdminView.cs              # Admin panel: view all reservations & reset slots
        └── MainMenuView.cs           # Routes menu choices; enforces role gate for admin
```

---

## Architecture

The application follows a three-layer console architecture:

```
┌─────────────────────────────────┐
│        Presentation Layer        │  Views/ — console menus & user prompts
├─────────────────────────────────┤
│       Business Logic Layer       │  Services/ — FR rules & state transitions
├─────────────────────────────────┤
│          Data Layer              │  Repositories/ — in-memory List<T> stores
└─────────────────────────────────┘
```

Each layer only talks to the one below it.
Services accept repository **interfaces**, so the in-memory stores can be swapped for
a database-backed implementation (e.g. EF Core + PostgreSQL) without touching the layers above.

---

## How to Run

### Option A — Visual Studio 2022

1. Open Visual Studio 2022
2. Click **Open a project or solution**
3. Select `SPMS.sln`
4. Press **Ctrl + Shift + B** to build
5. Press **Ctrl + F5** to run (keeps the console window open after exit)

### Option B — Terminal / Command Prompt

```bash
cd SPMS_SourceCode
dotnet build
dotnet run --project SPMS
```

---

## Default Accounts

These accounts are seeded in `InMemoryUserRepository.cs` at startup:

| Username | Password | Role |
|---|---|---|
| `angelo` | `pass123` | RegisteredUser |
| `admin` | `admin123` | Administrator |

> **Note:** Passwords are stored as plain text for this prototype.
> A BCrypt upgrade is documented in `Upgrade_Documentation.docx`.

---

## Seeded Parking Slots

Eight bays are seeded in `InMemorySlotRepository.cs` at startup:

| Slot ID | Location | Status |
|---|---|---|
| 1 | Bay A, Zone 1 | Free |
| 2 | Bay B, Zone 1 | Free |
| 3 | Bay C, Zone 1 | Occupied |
| 4 | Bay D, Zone 1 | Free |
| 5 | Bay A, Zone 2 | Reserved |
| 6 | Bay B, Zone 2 | Free |
| 7 | Bay C, Zone 2 | Free |
| 8 | Bay D, Zone 2 | Occupied |

---

## Slot State Transitions

Valid transitions enforced by `SlotService.UpdateStatus()`:

```
Free  ──────────► Reserved   (user makes a reservation)
Reserved  ──────► Free       (user cancels / admin resets)
Occupied  ──────► Free       (admin resets only)
```

All other transitions throw `InvalidOperationException` — they are never silently ignored.
`AdminResetSlot()` bypasses the guard intentionally & is the only method that can free an Occupied slot.

---

## Known Limitations

- **No persistent storage** — all data is lost when the application exits.
  Persistent storage via EF Core + PostgreSQL is documented as Upgrade 1 in `Upgrade_Documentation.docx`.
- **Single session** — one user at a time. Multi-user concurrency is out of scope for this version.
- **Plain-text passwords** — BCrypt hashing is documented as Upgrade 2 in `Upgrade_Documentation.docx`.

---

## Secure Coding Practices Applied

- All `Console.ReadLine()` calls are null/empty guarded before any service method is called
- Password input is masked with `*` using `Console.ReadKey(intercept: true)`
- Passwords are never displayed or included in exception messages
- Role-based access control: the Admin Panel is not rendered for `RegisteredUser` accounts & the handler independently rejects direct access
- Ownership check on cancellation: a user cannot cancel another user's reservation
- No hard-coded credentials in logic — seeded account data lives in the repository constructor only
- `int.TryParse` used everywhere a numeric input is expected — no unhandled format exceptions

---

## Documentation

All SDLC documentation is in the parent submission folder:

| Folder | Contents |
|---|---|
| `01_Planning_Analysis/` | User requirements, research summary, initial design, risk assessment, project scope |
| `02_Feasibility_Strategy/` | Feasibility report, cost estimate, compliance doc, Gantt chart, technical assessment |
| `03_Design_Modelling/` | UML report, HLD, LLD, usability testing summary, diagram PNGs |
| `04_Implementation_Testing/` | This source code, implementation report, test cases, debugging & bug report |
| `05_Maintenance/` | Bug-fixing report, upgrade documentation, feature addition report |

---

## Licence

.NET 8 runtime & SDK — MIT Licence.  
All other code — produced for academic assessment purposes only.
