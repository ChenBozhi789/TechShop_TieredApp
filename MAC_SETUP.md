# Running TechShop on macOS

LocalDB and Windows Forms only work on Windows. On a Mac you can run the web
parts of the solution against SQL Server in Docker.

| Project | macOS |
|---|---|
| `RestApi`, `ClientApp`, `ConsoleApp2`, `BusinessTester`, `BlazorApp` | Yes |
| `WinFormsApp` (AdminApp), `DALTester`, `BusinessLayerTESTER`, `PresentationLayer` | No (Windows only) |

## One-time setup

1. **Install the .NET 8 SDK** (macOS Arm64) from
   https://dotnet.microsoft.com/download/dotnet/8.0. Install the .NET 9 SDK too if
   you want to run `BlazorApp`. Check that it worked with `dotnet --list-sdks`.
2. **Install Docker Desktop** (or OrbStack). On Apple Silicon, turn on
   *Use Rosetta for x86_64/amd64 emulation* in Docker's settings.
3. **Start SQL Server** from the repository root:
   ```bash
   docker compose up -d
   ```
4. **Restore the EF Core tool** (it's pinned in `dotnet-tools.json`):
   ```bash
   dotnet tool restore
   ```
5. **Create the database** (tables come from `TechShop.Infrastructure/Migrations`):
   ```bash
   ConnectionStrings__Connection="Server=localhost,1433;Database=ComputerStoreDB;User Id=sa;Password=TechShop_Dev123!;TrustServerCertificate=True;" \
     dotnet ef database update --project TechShop.Infrastructure --startup-project RestApi
   ```

## Running

Start the API with the Mac launch profile. It uses the Docker database and opens Swagger:

```bash
dotnet run --project RestApi --launch-profile RestApi-Mac
```

Then, in a second terminal, start the website (it calls the API at http://localhost:5159):

```bash
dotnet run --project ClientApp --launch-profile http
```

In Rider, choose the **RestApi-Mac** run configuration.

The Windows profiles and `appsettings.json` (LocalDB) are unchanged, so Windows
development still works as before.

## Notes

- The database password `TechShop_Dev123!` is only for the local Docker
  container. If you change it, change it in `docker-compose.yml` (or set
  `MSSQL_SA_PASSWORD`) and in the `RestApi-Mac` profile in
  `RestApi/Properties/launchSettings.json`.
- The database starts empty. Add brands and products through Swagger first.
- `docker compose down -v` deletes the container and all its data.
- Without the .NET 8 runtime you can still try it on .NET 10 by setting
  `DOTNET_ROLL_FORWARD=Major`, but installing .NET 8 is the proper fix.
