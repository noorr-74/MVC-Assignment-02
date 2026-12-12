# E-commerce MVC

ASP.NET Core MVC (.NET 10) with EF Core, built step by step across the course sessions.
Domain: **categories** and the **products** inside them.

## Session 1: MVC fundamentals

- Controllers, Razor views and tag helpers (`asp-for`, `asp-action`, `asp-validation-for`)
- Full CRUD screens for **Categories** and **Products** (list, details, create, edit, delete with confirmation)
- Model binding and validation with data annotations (server side + jQuery unobtrusive validation)
- `TempData` success/error alerts shown in the shared layout, post/redirect/get after every write
- Anti-forgery tokens on every POST
- EF Core + SQLite, async everywhere

### Run

```bash
cd src/EcommerceMvc.PL
dotnet run --urls http://localhost:5206
```

## Session 2: Three-layer architecture, repositories and services

The solution is now split into three projects:

| Project | Responsibility |
|---|---|
| `EcommerceMvc.DAL` | Entities, `AppDbContext`, migrations, seeding, **repositories** (`IGenericRepository<T>`, category/product repositories) and the **Unit of Work** |
| `EcommerceMvc.BLL` | Business rules in **services** (`ICategoryService`, `IProductService`), e.g. unique category names, no deleting a category that still has products |
| `EcommerceMvc.PL` | Presentation: controllers, views, `Program.cs` |

Dependencies point one way: `PL -> BLL -> DAL`. Controllers never touch `DbContext`; each layer registers itself
with `AddDataAccess()` / `AddBusinessLogic()`.

Also new: real EF Core migrations (applied on startup) and first-run demo data.
