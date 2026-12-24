# TravelChamp

TravelChamp is a C# / ASP.NET Core Blazor Server application for managing
trips, departures, reservations, guides, clients, and administrators. The
database is PostgreSQL and application data access uses EF Core and LINQ.

## Prerequisites

- Windows 10/11
- .NET SDK 11
- PostgreSQL 19 or another compatible PostgreSQL version
- EF Core CLI:

  ```powershell
  dotnet tool install --global dotnet-ef --version 11.0.1
  ```

- Optional: PostgreSQL command-line tools (`psql`)

## Clone and restore

```powershell
git clone git@github.com:escacarlos/TravelChamp.git
cd TravelChamp
dotnet restore TravelChamp.slnx
```

## Configure PostgreSQL

Create the `travelchamp` database, for example with pgAdmin or `psql`:

```sql
CREATE DATABASE travelchamp;
```

Configure these as user environment variables in Windows, then fully restart
VS Code or the terminal used to run the application:

- `TRAVELCHAMP_PG_PASSWORD` - PostgreSQL password (**required**)
- `TRAVELCHAMP_PG_USER` - PostgreSQL role, default `postgres`
- `TRAVELCHAMP_PG_DATABASE` - database name, default `travelchamp`
- `TRAVELCHAMP_PG_HOST` - host, default `localhost`
- `TRAVELCHAMP_PG_PORT` - port, default `5432`

Example for a persistent user variable in PowerShell:

```powershell
[Environment]::SetEnvironmentVariable(
    "TRAVELCHAMP_PG_PASSWORD",
    "<password>",
    "User")
```

Do not commit passwords or put them in `appsettings*.json`.

You can configure variables for the current process instead:

```powershell
$env:TRAVELCHAMP_PG_PASSWORD = "<password>"
$env:TRAVELCHAMP_PG_USER = "postgres"
$env:TRAVELCHAMP_PG_DATABASE = "travelchamp"
```

## Apply EF migrations

```powershell
dotnet ef database update `
  --project src/TravelChamp.Web/TravelChamp.Web.csproj `
  --startup-project src/TravelChamp.Web/TravelChamp.Web.csproj `
  --context TravelChampDbContext
```

The application also creates Identity roles on startup.

## Bootstrap administrator

The bootstrap variables are optional and are used to create or promote the
initial administrator account:

- `TRAVELCHAMP_BOOTSTRAP_ADMIN_EMAIL`
- `TRAVELCHAMP_BOOTSTRAP_ADMIN_PASSWORD`

Set both variables for the process or persistently for the user, restart the
application, and open `/Account/Login`. The bootstrap account is not a special
runtime login path: it is a normal ASP.NET Core Identity account.

When the variables are set, startup:

1. Creates the account if it does not exist.
2. Assigns the `Administrator` role if it is missing.

Additional administrators can be represented by additional Identity accounts
assigned the `Administrator` role. After bootstrap, remove the variables or
leave them set; the presence of the variables can ensure that the named account
remains in the Administrator role. Do not remove only the password from the
running process and assume VS Code will update it; restart the environment.

Use a strong bootstrap password that meets the configured password policy.
For the default policy, it must contain at least 10 characters and include:

- an uppercase letter
- a lowercase letter
- a digit
- a non-alphanumeric character

For example, use a newly generated unique password rather than a legacy
course password. Do not paste it into committed files or screenshots.

Optional development role accounts can be linked to seeded domain profiles:

- `TRAVELCHAMP_DEV_CLIENT_EMAIL`
- `TRAVELCHAMP_DEV_CLIENT_PASSWORD`
- `TRAVELCHAMP_DEV_GUIDE_EMAIL`
- `TRAVELCHAMP_DEV_GUIDE_PASSWORD`

Set each email/password pair before startup. The seeder assigns the
corresponding `Client` or `Guide` role and links it to the first seeded
domain profile. These variables are intended for local development and
portfolio demonstrations, not production bootstrap.

On an empty application database, startup creates a small sample data set:
carriers, buses, guides, clients, trips, departures, and one reservation.
Remove or replace this behavior before a production import.

## Run the application

```powershell
dotnet run --project src/TravelChamp.Web/TravelChamp.Web.csproj
```

Open the URL printed by `dotnet run`, or usually `https://localhost:<port>`.

## PostgreSQL learning SQL

[database/travelchamp_postgresql_learning.sql](database/travelchamp_postgresql_learning.sql)
contains:

- PostgreSQL adaptations of table creation and legacy seed data in the
  `travelchamp_learning` schema.
- PostgreSQL-specific examples for quoted EF identifiers, a view, and a
  PL/pgSQL procedure.

EF Core's normal application migration creates the `travelchamp` schema and
tables. The learning schema is intentionally separate so the file can be
studied and executed without replacing EF-managed application objects.

Example execution (after creating an empty or disposable learning database):

```powershell
& "C:\Program Files\PostgreSQL\19\bin\psql.exe" `
  -X -w -h localhost -p 5432 -U postgres -d travelchamp `
  -f database/travelchamp_postgresql_learning.sql
```

The procedure example is for learning. Application archiving is implemented in
C# as much as possible.

## Project structure

```text
src/TravelChamp.Web/
  Components/   Blazor components and layouts
  Data/         EF Core DbContext, Identity user, seeding
  Domain/       application entities
  Migrations/   EF Core migrations
  Pages/        Razor Pages such as login/logout
database/       PostgreSQL learning SQL
```
