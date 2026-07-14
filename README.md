# 📦 Decoupled Product Inventory System

This project demonstrates a clean, layered approach to data access using the Repository Pattern and Unit of Work Pattern with .NET 10 and C# 14. It shows how business logic can stay decoupled from data persistence concerns while still using EF Core under the hood.

## 🧠 Architectural Goals

- **Separation of concerns:** The application code interacts with abstractions in the Core layer rather than directly depending on EF Core details.
- **Flexible persistence:** The repository contract can support different data providers without changing the surrounding business flow.
- **Transactional consistency:** The Unit of Work pattern groups related changes so they can be saved together.
- **Domain safety:** The inventory model includes validation rules to prevent invalid state, such as negative stock quantities.

## 🏗️ Project Structure

```text
Core/                # Repository and Unit of Work abstractions
Data/                # EF Core context, repository implementation, and Unit of Work
Models/              # Domain entities such as InventoryItem
Program.cs           # Example workflow that exercises the design
```

## 🔧 Key Components

- **IRepository<T>** defines the common data access contract for entities.
- **IUnitOfWork** provides a single place to coordinate persistence operations.
- **InventoryDbContext** serves as the EF Core data context.
- **Repository<T>** implements the repository interface for concrete storage operations.
- **UnitOfWork** wires repositories together and exposes a shared SaveChanges flow.
- **InventoryItem** models an inventory record and enforces business rules.

## ▶️ How It Works

The demo flow in Program.cs performs the following steps:

1. Creates a new EF Core in-memory database context.
2. Adds inventory items through the Unit of Work.
3. Persists them with a single commit operation.
4. Retrieves an item, adjusts its quantity, and saves the update.

## 🛠️ Setup and Run

### Prerequisites

- .NET 10 SDK
- Visual Studio 2026, VS Code, or another C#-compatible editor

### Run the application

```bash
dotnet run
```

## ✨ What This Demonstrates

- Repository abstraction for CRUD-style access
- Unit of Work for coordinated persistence
- Simple domain validation in the model layer
- A practical portfolio example of architectural decoupling

## 📝 Notes

This is a lightweight sample project intended to highlight design patterns clearly rather than represent a full production-grade inventory API.
