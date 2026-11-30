# Refactor guide: 3-tier → 4-layer DDD

> **Status: done.** This refactoring is finished. `BusinessLayer` is now `TechShop.Application` and `DataAccessLayer` is now `TechShop.Infrastructure`. See [4_TIER_REFACTORING.md](4_TIER_REFACTORING.md) for the final design. The rest of this guide is kept as history.

This guide turns TechShop's `BusinessLayer` into the four DDD layers:

```
Interface ──▶ Application ──▶ Domain ◀── Infrastructure
(RestApi)     (services)      (rules)     (DataAccessLayer)
```

It works in **two phases**:

- **Phase 1** changes only `BusinessLayer` plus one new project. RestApi, AdminApp and DataAccessLayer need almost no changes.
- **Phase 2** moves the entities into the Domain, so the Domain truly "owns" the rules. This is the step that touches DataAccessLayer, but it only moves files. No database logic changes.

You can stop after Phase 1 and still have a working, clearer project.

---

## Golden rules for every step

1. **One small step, one commit.** If something breaks, you only lose one step.
2. **Change structure, not behaviour.** After each step the app must do exactly what it did before.
3. **After every step, run the check list** in [Checking your work](#checking-your-work).
4. **Build on Windows.** AdminApp targets `net8.0-windows` and needs the Windows SDK. The database uses LocalDB.

---

## Step 0: Prepare

1. **Commit what you have now.** `refactor` already has uncommitted changes in `ModelContext.cs`, `ProductRepository.cs`, `UnitOfWork.cs`, `README.md` and RestApi files. Commit them on their own first, so the refactor starts from a clean point.
2. **Record a baseline.** Run RestApi and open Swagger (`/swagger`). Write down what these return:
   - `GET /api/product`
   - `GET /api/product/{id}` for one laptop and one desktop
   - `GET /api/brand`
   - `POST /api/order` with a valid order, and with a quantity larger than the stock
3. **Note what AdminApp can do:** list products, add a laptop, add a desktop, edit, delete. You will repeat these after each step.

---

# Phase 1: Split BusinessLayer (Data tier untouched)

### The idea

- `BusinessLayer` **becomes your Application layer.** It keeps its name for now, which means RestApi and AdminApp need **no changes**. You can rename it at the very end.
- **A new** `TechShop.Domain` **project** holds the business rules.

Target references at the end of Phase 1:

```
RestApi, AdminApp ──▶ BusinessLayer (Application) ──▶ TechShop.Domain ──▶ DataAccessLayer
```

> **Correction to an earlier suggestion.** In Phase 1 the entities (`Product`, `Order`, …) still live in DataAccessLayer, so you can't add methods like `product.ReduceStock()` to them yet. Phase 1 therefore puts the rules in **domain services**: small classes in the Domain project that work on the entities. Phase 2 moves the rules into the entities themselves.
>
> `Domain → DataAccessLayer` is a **temporary** reference. It is removed in Phase 2.

## Step 1: Create the Domain project

1. Add a new **Class Library**, `TechShop.Domain`, targeting `net8.0`. Add it to `WinFormsApp.sln`.
2. Give `TechShop.Domain` one project reference: `DataAccessLayer`.
3. Give `BusinessLayer` a project reference to `TechShop.Domain`.
4. Create folders: `Exceptions/` and `Services/`.

**Check:** the solution builds. Nothing else changed.

## Step 2: Add a domain exception

`TechShop.Domain/Exceptions/DomainException.cs`:

```csharp
namespace TechShop.Domain.Exceptions;

// Thrown when a business rule is broken (e.g. "not enough stock").
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
```

This is safe for callers:

- AdminApp's forms already `catch (Exception ex)`, so they still show the message.
- RestApi currently doesn't catch `ArgumentException` either, so the API's behaviour doesn't change.

## Step 3: Move the rules into domain services, one at a time

Find every business rule in the services and move it, **one rule per commit**.

### Where each rule goes

| Rule in the code today | Found in | New home |
|---|---|---|
| Product name can't be blank | `ProductService.AddLaptop`, `AddDesktop`, `UpdateProduct` | `ProductPolicy.EnsureValidName` |
| Brand name can't be empty | `BrandService.Add` | `BrandPolicy.EnsureValidName` |
| Customer name can't be blank | `OrderService.Add` | `OrderPlacement.Place` |
| Product must exist when ordering | `OrderService.Add` | stays in Application (it's a "load" step) |
| Not enough stock / reduce stock | `OrderService.Add` | `OrderPlacement.Place` |

### Example 1: `TechShop.Domain/Services/ProductPolicy.cs`

```csharp
using TechShop.Domain.Exceptions;

namespace TechShop.Domain.Services;

public static class ProductPolicy
{
    public static void EnsureValidName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("The product name cannot be left blank.");
    }
}
```

### Example 2: `TechShop.Domain/Services/OrderPlacement.cs`

```csharp
using DataAccessLayer.Models;          // temporary: entities still live here in Phase 1
using TechShop.Domain.Exceptions;

namespace TechShop.Domain.Services;

public static class OrderPlacement
{
    // Applies the ordering rules and changes the product's stock.
    public static void Place(Order order, Product product)
    {
        if (string.IsNullOrWhiteSpace(order.CustomerName))
            throw new DomainException("The customer name cannot be left blank.");

        if (order.Quantity <= 0)
            throw new DomainException("Quantity must be at least 1.");

        if (product.StockQuantity < order.Quantity)
            throw new DomainException("Not enough stock available.");

        product.StockQuantity -= order.Quantity;
    }
}
```

> The `Quantity <= 0` check is **new behaviour**. Today, a zero or negative quantity is accepted and would *increase* the stock. Add it in its own commit, so it's clear it's a deliberate fix and not part of the restructuring.
>
> `Order.Amount` is never calculated by the server today. Calculating it as `product.Price * quantity` would be a good domain rule, but it is also a behaviour change, so do it as a separate commit or leave it for later.

## Step 4: Make the services thin (pure Application code)

After Step 3, each service method should read like a recipe: **load → ask the domain → save → map**.

`OrderService.Add` after:

```csharp
public int Add(OrderModel orderModel)
{
    var product = UnitOfWork.ProductRepository.Get(orderModel.ProductID)
                  ?? throw new InvalidOperationException("Product not found.");

    var order = _mapper.Map<Order>(orderModel);
    OrderPlacement.Place(order, product);      // domain rules

    UnitOfWork.OrderRepository.Add(order);
    UnitOfWork.Save();                         // application decides when to save

    return order.OrderID;
}
```

`ProductService.AddLaptop` after:

```csharp
public void AddLaptop(LaptopModel laptopModel)
{
    ProductPolicy.EnsureValidName(laptopModel.Name);

    var entity = _mapper.Map<Laptop>(laptopModel);   // use the shared mapper
    entity.LastModifiedDate = DateTime.Now;

    UnitOfWork.ProductRepository.Add(entity);
    UnitOfWork.Save();
}
```

This also fixes an inconsistency: `AddLaptop` used to build its own throw-away `MapperConfiguration`. Now it uses `_mapper` like every other method.

**Checklist for a thin Application method:**

- no `if` that checks a business rule (those call the Domain),
- no EF Core code,
- takes DTOs in and gives DTOs or ids out,
- calls `UnitOfWork.Save()` once at the end.

## Step 5: Stop entities leaking out of the Application layer

`IOrderService.Add` returns an `Order` **entity** to RestApi. That crosses a boundary.

1. Change `IOrderService.Add` to return `int`, as in Step 4.
2. Make one small change in `RestApi/Controllers/OrderController.cs`:
   ```csharp
    var orderId = _orderService.Add(model);
    return Ok(orderId);
   ```

    Also remove `using DataAccessLayer.Models;` from that controller.

This is the **only** Interface-layer change in Phase 1. `RestApi.Client` and ClientApp don't change, because the API still returns the order id.

The controller's own `CustomerName` check can stay for now; it gives a nicer `400 Bad Request`. Later you can replace it with an exception filter that turns any `DomainException` into a 400.

### End of Phase 1

The project now has a real Application/Domain split. Check the dependency table at the end of this guide; every "Phase 1" row should match.

---

# Phase 2: Domain owns the entities (dependency inversion)

### The idea

Move the entities and repository **interfaces** out of DataAccessLayer into Domain, then flip the reference so that DataAccessLayer depends on Domain.

```
Before:  Domain ──▶ DataAccessLayer
After:   Domain ◀── DataAccessLayer   (Domain references nothing)
```

## Step 6: Move the entities

1. Create `TechShop.Domain/Entities/`.
2. Move `Brand.cs`, `Product.cs`, `Laptop.cs`, `Desktop.cs` and `Order.cs` from `DataAccessLayer/Models/` into it.
3. Change their namespace to `TechShop.Domain.Entities`.

## Step 7: Move the repository interfaces

1. Create `TechShop.Domain/Repositories/`.
2. Move `IBrandRepository.cs`, `IProductRepository.cs`, `IOrderRepository.cs` and `IUnitOfWork.cs` into it.
3. Change their namespace to `TechShop.Domain.Repositories`.

The **implementations** (`BrandRepository`, `ProductRepository`, `OrderRepository`, `Repository`, `UnitOfWork`) and `ModelContext` **stay** in DataAccessLayer.

## Step 8: Flip the references

1. `TechShop.Domain`**:** remove its reference to `DataAccessLayer`. It should now have **no** project references and **no** NuGet packages.
2. `DataAccessLayer`**:** add a reference to `TechShop.Domain`.
3. `BusinessLayer`**:** keep its references to `TechShop.Domain` and `DataAccessLayer` for now.
   - AdminApp references only BusinessLayer, yet `MainForm.cs` creates `ModelContext` and `UnitOfWork`. It gets DataAccessLayer *through* BusinessLayer.
   - To remove `BusinessLayer → DataAccessLayer` later, first add a direct `AdminApp → DataAccessLayer` reference. Then delete the unused `using DataAccessLayer...` lines in `BusinessLayer/ServiceProviderExtension.cs`.
4. **Fix the** `using` **lines** the compiler complains about:
   - `ModelContext.cs`, the repository classes and `UnitOfWork.cs` need `using TechShop.Domain.Entities;` and `using TechShop.Domain.Repositories;`.
   - The services and `MappingProfile.cs` need the same.
   - The RestApi controllers have `using DataAccessLayer.Models;` lines that they mostly no longer need. Remove the unused ones.
   - Remove the `using DataAccessLayer.Models;` line from `OrderPlacement.cs`.

> **Watch out in AdminApp.** Its forms are in namespace `DataAccessLayer.Models.Admin_App.Forms`, so they "see" `UnitOfWork` without a `using`. `UnitOfWork` stays in `DataAccessLayer.Models`, so this keeps working. If you ever move `UnitOfWork`, add a `using` to `MainForm.cs`.

## Step 9: Check that the database is unchanged

Moving classes between namespaces doesn't change any tables, because:

- the table and column setup in `ModelContext.OnModelCreating` hasn't changed,
- the discriminator values `"Laptop"` and `"Desktop"` are set explicitly.

EF's migration snapshot does store class names, though. To confirm, run this from the solution folder:

```bash
dotnet ef migrations add MoveEntitiesToDomain --project DataAccessLayer --startup-project RestApi
```

Open the new migration:

- If `Up()` and `Down()` are **empty**, keep it, because it updates the snapshot.
- If they contain table changes, **stop and remove it** with `dotnet ef migrations remove`. Something other than namespaces changed.

## Step 10: Move the rules into the entities

Now that the entities live in Domain, the rules from Step 3 can become methods on the entities themselves. Do this one at a time.

```csharp
// TechShop.Domain/Entities/Product.cs
public void ReduceStock(int quantity)
{
    if (quantity <= 0) throw new DomainException("Quantity must be at least 1.");
    if (StockQuantity < quantity) throw new DomainException("Not enough stock available.");
    StockQuantity -= quantity;
}
```

`OrderPlacement.Place` then becomes shorter: it checks the customer name and calls `product.ReduceStock(order.Quantity)`.

> **Keep the public setters for now.** AutoMapper and EF Core both need them. Making setters `private` is a later, optional step that also needs AutoMapper and EF configuration changes.

## Step 11: Optional tidy-up

- Rename `BusinessLayer` to `TechShop.Application` and `DataAccessLayer` to `TechShop.Infrastructure`. This changes `using` lines and `.csproj` references in RestApi and AdminApp, so do it as one separate commit.
- Remove the unused references `ClientApp → BusinessLayer` and `ClientApp → DataAccessLayer`. ClientApp only talks to the API.
- Make repository classes `internal` where possible.
- The tester projects (`BusinessTester`, `BusinessLayerTESTER`, `DALTester`) are not in the solution and will break after Phase 2. Update or delete them.

---

## Checking your work

Run this after **every** step:

1. The solution builds with no new warnings about missing types.
2. **RestApi via Swagger:** the same results as your Step 0 baseline.
3. **Ordering too much stock** still fails, and stock still decreases after a valid order.
4. **AdminApp:** list, add laptop, add desktop, edit, delete all still work.
5. **ClientApp:** the product page and checkout still work.

## Dependency table: "done" looks like this

| Project | Phase 1 references | Phase 2 references |
|---|---|---|
| `TechShop.Domain` | DataAccessLayer (temporary) | **nothing** |
| `BusinessLayer` (Application) | Domain, DataAccessLayer, Models, AutoMapper | Domain, Models, AutoMapper (+ DataAccessLayer until AdminApp references it directly) |
| `DataAccessLayer` (Infrastructure) | EF Core packages only | Domain, EF Core |
| `RestApi` | BusinessLayer, DataAccessLayer, Models | unchanged (DataAccessLayer only used in `Program.cs`) |
| `AdminApp` | BusinessLayer | unchanged |

**Boundary rule to remember:** only DTOs cross the line between Interface and Application. Entities never leave the Application layer, and the Domain never sees EF Core, AutoMapper or DTOs.
