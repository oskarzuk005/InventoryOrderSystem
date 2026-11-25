# 📦 Inventory & Order Management System

A full-stack inventory and order management system built with **.NET 10**, **Entity Framework Core**, and **PostgreSQL**, structured according to **Clean Architecture** principles.

## 🚀 Key Features

- **Clean Architecture**: Strict separation of concerns across `Domain`, `Application`, `Infrastructure`, `API`, and `Tests`.
- **Transactional Order Processing**: Atomic database transactions ensure stock levels are safely deducted upon order creation and restored upon cancellation.
- **Role-Based JWT Authentication**:
  - `Admin`: Full access, including adding new products to the inventory.
  - `Client`: Browsing product catalog, placing orders, and cancelling active orders.
- **Web Management Dashboard**: Lightweight, responsive UI served directly from `wwwroot` (HTML + Tailwind CSS + Vanilla JS) alongside interactive **Swagger UI**.
- **Automated Testing & CI**: Unit tests powered by **xUnit** + EF Core InMemory and automated build/test pipelines via **GitHub Actions**.

## 🛠️ Tech Stack

- **Backend**: C#, .NET 10, ASP.NET Core Web API
- **Database & ORM**: PostgreSQL 17, Entity Framework Core (Npgsql)
- **Security**: JWT Bearer Authentication, BCrypt password hashing
- **Frontend**: HTML5, Tailwind CSS, JavaScript (`fetch` API)
- **DevOps & Testing**: Docker / Docker Compose, xUnit, GitHub Actions

## ⚙️ Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) (or OrbStack on macOS)

### Run Locally

1. **Clone the repository**
   ```bash
   git clone [https://github.com/oskarzuk005/InventoryOrderSystem.git](https://github.com/oskarzuk005/InventoryOrderSystem.git)
   cd InventoryOrderSystem