# 4-tier refactoring

TechShop now has four layers: **Presentation → Application → Domain ← Infrastructure**.
This document explains the result, the reasons for each change, and the rules that keep it this way.

## Layer diagram

```
            ┌──────────────────────────────────────────────────────────────┐
Presentation│ RestApi   AdminApp (WinFormsApp)   ClientApp   RestApi.Client│
            └───────┬─────────────┬──────────────────┬─────────────────────┘
                    │             │                  │ HTTP only (via RestApi.Client)
                    ▼             ▼                  ▼
            ┌──────────────────────────────┐     ┌─────────┐
Application │ TechShop.Application         │     │ RestApi │
            │ services, DTO mapping        │     └─────────┘
            └──────────────┬───────────────┘
                           ▼
            ┌──────────────────────────────┐
Domain      │ TechShop.Domain              │ ◀── references nothing
            │ entities, rules, repo        │
            │ interfaces, DomainException  │
            └──────────────▲───────────────┘
                           │ implements the interfaces
            ┌──────────────┴───────────────┐
Infrastructure TechShop.Infrastructure     │
            │ EF Core ModelContext,        │
            │ repositories, UnitOfWork,    │
            │ migrations                   │
            └──────────────────────────────┘

Composition roots (RestApi/Program.cs, WinFormsApp/Program.cs) reference
Infrastructure only to call AddInfrastructure().
```

`Models` (the DTOs such as `ProductModel`) is a shared contract project used by Application and the Presentation projects.

## Layers

| Layer | Project(s) | Responsibility | Must not contain | References |
|---|---|---|---|---|
| Presentation | `RestApi`, `WinFormsApp` (AdminApp), `ClientApp`, `RestApi.Client` | HTTP endpoints, UI, request/response shapes, composition root | Business rules, EF Core queries, `new ModelContext()` | RestApi, AdminApp: Application, Infrastructure (composition root only), Models. ClientApp: RestApi.Client, Models. RestApi.Client: Models |
| Application | `TechShop.Application` | Use cases: load entities, call domain rules, save through `IUnitOfWork`, map entities ⇄ DTOs | EF Core, SQL, UI code, business rules themselves | Domain, Models, AutoMapper |
| Domain | `TechShop.Domain` | Entities, business rules (`Product.ReduceStock`, `OrderPlacement`, `ProductPolicy`, `BrandPolicy`), repository interfaces, `DomainException` | Any framework or persistence code | Nothing |
| Infrastructure | `TechShop.Infrastructure` | `ModelContext`, repository and `UnitOfWork` implementations, migrations | Business rules, DTOs | Domain, EF Core packages |

## Order flow: ClientApp to the database

1. **ClientApp** `OrderController` builds an `OrderModel` and calls `IOrderClient` (**RestApi.Client**).
2. `OrderClient` sends `POST /api/order` to **RestApi**.
3. RestApi `OrderController.AddOrder` checks the customer name and calls `IOrderService.Add`.
4. **Application** `OrderService.Add` loads the `Product` through `IUnitOfWork.ProductRepository`, maps the DTO to an `Order` entity, and calls `OrderPlacement.Place(order, product)`.
5. **Domain** `OrderPlacement.Place` checks the customer name and calls `product.ReduceStock(quantity)`. That rejects quantity ≤ 0 and quantity above stock with a `DomainException`.
6. Back in Application, `OrderService` adds the order and calls `UnitOfWork.Save()`.
7. **Infrastructure** `UnitOfWork.Save()` calls `ModelContext.SaveChanges()`, which writes the order and the new stock in one transaction.
8. If step 5 threw, RestApi's `DomainExceptionFilter` returns **400** with the message, and nothing is saved.

## Composition root

Only the start-up code knows every layer. Each layer registers its own parts:

| Method | Project | Registers |
|---|---|---|
| `AddApplication()` | TechShop.Application | AutoMapper (`MappingProfile`), `IBrandService`, `IProductService`, `IOrderService` |
| `AddInfrastructure(connectionString)` | TechShop.Infrastructure | `ModelContext` (SQL Server), `IUnitOfWork`, `IBrandRepository`, `IProductRepository`, `IOrderRepository` |

- **RestApi/Program.cs** reads the `Connection` connection string (it throws if it is missing), then calls `AddInfrastructure` and `AddApplication`. It also registers `DomainExceptionFilter`.
- **WinFormsApp/Program.cs** builds a `ServiceCollection` with `AddInfrastructure(LocalDB string)` and `AddApplication()`, adds `MainForm` as transient, creates **one scope** for the app's lifetime, and runs the `MainForm` resolved from it. `MainForm` receives `IProductService` and `IBrandService` and passes them to `AddItemForm` and `EditItemForm`.

## Changes and why

| Commit | Change | Why |
|---|---|---|
| 1 | Removed `BusinessLayer → DataAccessLayer` reference and the `Microsoft.EntityFrameworkCore`/`DataAccessLayer` usings. Removed ClientApp's unused `BusinessLayer`/`DataAccessLayer` references. | Application must depend only on Domain abstractions. ClientApp only talks to the API. |
| 2 | `AddApplication()` and `AddInfrastructure()` replace `RegisterServices`, `RegisterDbContext` and `RegisterRepositories`. AdminApp gets DI; its forms take service interfaces. | One entry point per layer. AdminApp no longer builds `ModelContext`, `UnitOfWork` or `MapperConfiguration` itself, so it does not depend on Infrastructure types. |
| 3 | Renamed `BusinessLayer` → `TechShop.Application`, `DataAccessLayer` → `TechShop.Infrastructure` (`Models/` → `Repositories/`). AdminApp namespaces → `AdminApp` / `AdminApp.Forms`. | Project names now say which layer they are. AdminApp avoids a `TechShop.*` namespace because `TechShop.Application` would shadow `System.Windows.Forms.Application.Run`. |
| 4 | Added the empty `MoveEntitiesToDomain` migration. | Refreshes the EF model snapshot to the `TechShop.Domain.Entities` type names. Up() and Down() are empty, so the schema does not change. |
| 5 | Added `RestApi/Filters/DomainExceptionFilter.cs`, registered globally. | A broken business rule is a client error, not a server crash. |
| 6 | This document, README link, status note in `REFACTOR_GUIDE.md`. | Record the design and the rules. |

## Behaviour changes

- **Domain errors return 400 instead of 500.** Any `DomainException` (for example "Not enough stock available.", "The customer name cannot be left blank.", "Quantity must be at least 1.") becomes `400 Bad Request` with the message as the body.
- **Quantity ≤ 0 is rejected.** `Product.ReduceStock` throws `DomainException("Quantity must be at least 1.")`, so an order can no longer add stock by using a negative quantity.

## Verification

Run on Windows on 2026-11-30:

- `dotnet build WinFormsApp.sln`: 0 errors, after every commit (AdminApp included).
- `dotnet ef migrations add MoveEntitiesToDomain`: Up() and Down() empty.
- `dotnet ef database update --project TechShop.Infrastructure --startup-project RestApi`: applied. The local database already had the `InitialCreate` tables but an empty `__EFMigrationsHistory`; after checking that its columns matched `InitialCreate`, the `InitialCreate` row was inserted into the history table and the update was run again.
- RestApi via Swagger:
  - `GET /api/brand` → 200
  - `GET /api/product` → 200
  - `POST /api/order` with quantity 201 for a product with stock 200 → **400 "Not enough stock available."**; stock unchanged, no order saved.
- AdminApp (list, filter, sort, add laptop, add desktop, edit, delete) needs a manual check.

## Rules to keep it 4-tier

1. `TechShop.Domain` has **no** project or package references.
2. `TechShop.Application` references only Domain, Models and AutoMapper. No `using Microsoft.EntityFrameworkCore;`, no `using TechShop.Infrastructure...`.
3. Business rules go in Domain (entity methods or domain services) and throw `DomainException`. Application services only orchestrate.
4. Infrastructure implements Domain interfaces. It holds no rules and no DTOs.
5. Presentation talks to Application **interfaces** (`IProductService`, …). Only `Program.cs` may reference Infrastructure, and only to call `AddInfrastructure`.
6. ClientApp (and any other remote client) goes through `RestApi.Client`, never directly to Application or Infrastructure.
7. New services or repositories are registered in their layer's `AddApplication` / `AddInfrastructure`, not in `Program.cs`.
8. A rename or move of an entity needs a new migration; check that Up() and Down() are what you expect.

## Next steps

- **Old projects outside the solution are broken.** `BusinessTester`, `BusinessLayerTESTER` and `DALTester` still reference the removed `BusinessLayer`/`DataAccessLayer` projects. `PresentationLayer` is an old copy of the admin forms that does not build (it targets `net8.0` without Windows Forms). Decide whether to delete them (ask the owner first) or rewrite them.
- **Add a xUnit test project** (for example `TechShop.Domain.Tests`) to the solution. Start with `Product.ReduceStock`, `OrderPlacement`, `ProductPolicy` and `BrandPolicy`. They need no database. Then add Application tests with fake repositories.
- Move the AdminApp connection string from `Program.cs` into configuration.
- Map other expected errors (for example "Product not found") to 404 instead of 500.
