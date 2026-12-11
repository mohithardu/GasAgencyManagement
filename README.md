# Gas Agency Management System (VB.NET + MySQL)

A desktop **Gas Agency Management System** developed in **VB.NET (Windows Forms)** with **MySQL** using a clean three-tier architecture (`Models`, `DAL`, `BLL`, and `Forms`).

## Key Modules
- **Dashboard & Navigation** (`Dashboard.vb`, `Form1.vb`) — Central workspace for managing daily agency operations.
- **Customer Management** (`CustomerForm.vb`, `CustomerService.vb`, `CustomerDAL.vb`) — Create, update, search, and validate customer profiles.
- **Cylinder Stock Management** (`CylinderForm.vb`, `CylinderService.vb`, `CylinderDAL.vb`) — Track Domestic, Commercial, and Portable LPG cylinder inventory.
- **Bookings & Billing** (`BookingForm.vb`, `BillingForm.vb`, `BookingService.vb`, `BillingService.vb`) — Manage cylinder bookings, delivery tracking, and invoice generation.
- **Reports** (`ReportsForm.vb`) — Operational and billing summaries backed by MySQL.

## Tech Stack
- **Language / UI:** VB.NET (Windows Forms, Visual Studio)
- **Database:** MySQL (`MySql.Data` connector; schema reference in `Notes/createtable.md`)
- **Architecture:** 3-Tier (`Models` → `DAL` → `BLL` → `UI Forms`)

## Author
**Mohit Kumar** — BCA, D.A.V. College, Abohar (Panjab University)  
GitHub: [@mohithardu](https://github.com/mohithardu) · Email: `mohithardu0001@gmail.com`
