# Smart Power Grid Monitoring & Billing System

An enterprise-grade **ASP.NET Core MVC** web application built on **.NET 10** designed to manage electricity consumers, smart meter readings, automated billing cycles, outage reporting, and regulatory compliance analytics.

---

## Key Features

* **Role-Based Access Control (RBAC):** Powered by **ASP.NET Core Identity** with dedicated portals and permissions for:
  * **Admin:** Full grid oversight, consumer/meter management, revenue auditing, and compliance reports.
  * **Consumer:** Self-service portal to view assigned meters, track kWh usage, pay bills, and report outages.
  * **Meter Reader:** Field access to log and verify consumer meter readings.
  * **Billing Officer:** Manages billing cycles, consumption verification, and payment statuses.
  * **Service Engineer:** Monitors reported grid failures and updates restoration progress.
* **Executive Telemetry Dashboard:** Real-time overview of total consumers, active meters, pending invoices, active outages, and certified revenue (using `decimal` precision for financial accuracy).
* **5 Core Operational Modules:**
  1. Consumer Registration & Meter Management
  2. Consumption Monitoring & Reading Entry
  3. Billing & Payment Processing
  4. Outage Reporting & Service Restoration
  5. Analytics & Regulatory Compliance Reporting

---

## Architecture & Design Patterns

The application follows a decoupled **5-Layered Architecture**:
1. **UI Layer (Views):** Responsive Razor views styled with **Bootstrap 5**.
2. **Controller Layer:** Thin controllers managing HTTP requests, routing, and authorization policies.
3. **Component / Model Layer:** Domain entities (`Consumer`, `Meter`, `MeterReading`, `Bill`, `Outage`, `Payment`, `ComplianceReport`) and ViewModels.
4. **Data Access Layer (DAL):** Implements the **Repository Pattern** and **Dependency Injection (DI)** with **Entity Framework Core** to abstract database logic away from controllers.
5. **Data Layer:** SQL Server database managed via **Code-First Migrations**.

---

## Tech Stack

* **Platform:** .NET 10.0
* **Framework:** ASP.NET Core MVC
* **Language:** C#
* **ORM:** Entity Framework Core (Code-First)
* **Database:** SQL Server
* **Security:** ASP.NET Core Identity
* **Frontend:** HTML5, CSS3, Bootstrap 5, Bootstrap Icons

---

