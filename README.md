# OfferHub – Full Stack Demo Application

**OfferHub** is a full-stack demo application designed to demonstrate clean backend architecture, REST API development, and frontend integration using modern technologies.
The project reflects real-world enterprise scenarios such as managing offers and suppliers, layered architecture, data validation, and API-driven frontend communication.

---

## Tech Stack

### Backend:
- C# / ASP.NET Core Web API
- Entity Framework Core (Code First, Migrations)
- MS SQL Server
- AutoMapper
- SOLID principles
- Repository & Service patterns

### Frontend:
- Angular (standalone)
- TypeScript
- Bootstrap 5
- HTML/CSS

## Architecture Overview

The solution follows a clean, layered architecture:

OfferHub.API        – Web API (Controllers, Middleware, Swagger)
OfferHub.BLL        – Business logic & services
OfferHub.DAL        – Data access layer (EF Core, repositories)
OfferHub.Domain     – Domain entities
OfferHub.DTO        – Data Transfer Objects
OfferHub.Shared     – Shared responses, base classes
OfferHub.UI         – Angular frontend application

This separation ensures maintainability, testability, and scalability.

## Key Features

- CRUD operations for Offers and Suppliers
- RESTful API with clear request/response models
- Data validation and structured error handling
- Entity Framework Core migrations
- Angular frontend consuming backend APIs
- Clean separation of concerns (API / BLL / DAL)

## Project Goals

This project was built to:
- Demonstrate backend design and clean architecture principles
- Show practical experience with ASP.NET Core Web API and Angular
- Reflect real-world business logic rather than academic examples
- Serve as a technical portfolio project
