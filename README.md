# Sports Equipment Rental System (C# / Windows Forms / EF Core)

![C#](https://img.shields.io/badge/C%23-7.3-239120?style=flat-square&logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF_Core-3.1-512BD4?style=flat-square)
![SQLite](https://img.shields.io/badge/SQLite-Local_DB-003B57?style=flat-square&logo=sqlite&logoColor=white)

A desktop management application built with **C#**, **Windows Forms (.NET Framework 4.7.2)**, **Entity Framework Core**, and **SQLite** for managing sports equipment rentals, inventory availability, role-based user workflows, payments, notifications, and administrative reports.

---

## Key Features

- **Role-Based Access Control (RBAC):**
  - **Administrator (`FrmMain`):** Full dashboard with live KPIs (total clients, inventory items, rentals, revenue) and CRUD management across users, clients, equipment, rentals, payments, notifications, and reports.
  - **Staff (`FrmStaffMain`):** Operational management for equipment stock, client records, rental approvals/returns, and payment tracking.
  - **Client (`FrmClientMain`):** Self-service registration, category-based equipment filtering, rental request submission, personal rental/payment history, and user notifications.
- **Automated Inventory & Rental Lifecycle:**
  - Tracks multi-stage rental statuses: *Pending (`În așteptare`)*, *Approved (`Aprobată`)*, *Active (`Activă`)*, *Returned (`Returnată`)*, and *Cancelled (`Anulată`)*.
  - Automatically reserves and restores available equipment stock (`StocDisponibil` vs. `StocTotal`) based on rental state transitions and computes total rental costs from daily rates, duration, and quantity.
- **Code-First Relational Persistence (EF Core + SQLite):**
  - Uses `AppDbContext` with Entity Framework Core migrations and automatic database initialization/seeding (`inchirieri_sportive.db`) on first launch.
  - 7 normalized entities: `Utilizatori`, `Clienti`, `Echipamente`, `Inchirieri`, `Plati`, `Notificari`, and `Rapoarte`.

---

## Project Structure

```text
sports-equipment-rental/
├── ProiectInchirieriSportive.slnx
└── ProiectInchirieriSportive/
    ├── Program.cs                  # Entry point, SQLite init & DB auto-creation
    ├── Data/
    │   └── AppDbContext.cs         # EF Core DbContext, SQLite config & seed data
    ├── Models/                     # Domain entities (7 relational tables)
    │   ├── Utilizator.cs
    │   ├── Client.cs
    │   ├── Echipament.cs
    │   ├── Inchiriere.cs
    │   ├── Plata.cs
    │   ├── Notificare.cs
    │   └── Raport.cs
    ├── Migrations/                 # EF Core schema migrations
    └── Forms/                      # Role-specific dashboards & CRUD forms
```

---

## Getting Started

1. Open `ProiectInchirieriSportive.slnx` (or `ProiectInchirieriSportive/ProiectInchirieriSportive.csproj`) in **Visual Studio** on Windows.
2. Restore NuGet packages (`Build -> Restore NuGet Packages`).
3. Build and run (`F5`). On first startup, `EnsureCreated()` initializes `inchirieri_sportive.db` with demo equipment and default accounts:
   - **Administrator:** `admin` / `admin`
   - **Staff:** `angajat` / `1234`
   - Or register a new **Client** account directly from the login screen.

> **Security Note:** Passwords in the seeded demo accounts are stored in plaintext strictly for local academic demonstration purposes; production deployments should use salted password hashing (e.g., BCrypt/PBKDF2).
