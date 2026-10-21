# Local database setup — CMS

How to restore `CMS-0-4-20260917.bacpac` into a local SQL Server and point the
CMS solution at it.

---

## What's in this bacpac

| | |
|---|---|
| Database name | `CMS-0-4` |
| Exported from | Azure SQL (`Microsoft SQL Azure`, schema provider `SqlAzureV12`) |
| Exported on | 2026-09-17 09:32 (+08:00), DacFx 162.3.566.1 |
| Collation | `SQL_Latin1_General_CP1_CI_AS` |
| Contents | 149 tables, 13 views, 3 stored procedures, 1 DML trigger, 168 indexes, 114 FKs |
| Data included | Yes (~4.2 MB compressed) |
| Latest applied migration | `20260901075242_AddStudentImageUrl` |

Because it came from Azure SQL V12, the target instance must be **SQL Server 2016
or newer**. SQL Server Express is fine.

---

## Prerequisites

- SQL Server — **already installed on this machine**: SQL Server 2025 (17.0.1000.7)
  Standard Developer Edition, running as a **default instance**, so the server name is
  `localhost` (equivalently `.` or the machine name `2022079117476`). There is no
  named instance, which is why `.\SQLEXPRESS` fails with error 26.
- SSMS 18+ **or** the `SqlPackage` CLI
- The `.bacpac` file on this machine

---

## Step 1 — Create the `readonlylogin` login FIRST

**Do not skip this.** The bacpac contains a server-level login (`readonlylogin`)
and a database user (`readonlyuser`) mapped to it. Azure SQL allowed that; a local
instance does not have the login, so the import fails partway through with:

```
Error SQL72014: Framework Microsoft SqlClient Data Provider: Msg 15007 ...
Error SQL72045: Script execution error. The executed script:
CREATE USER [readonlyuser] FOR LOGIN [readonlylogin];
```

Create the login on your local instance before importing. In SSMS, connect to the
instance, open a **New Query** against `master`, and run:

```sql
USE master;
GO
CREATE LOGIN [readonlylogin] WITH PASSWORD = 'ChooseAStrongPassword!23';
GO
```

The password does not need to match the original — nothing in the CMS code uses
this login. It exists only so the import's `CREATE USER ... FOR LOGIN` succeeds.

---

## Step 2 — Import the bacpac

### Option A — SSMS (simplest)

1. Connect to your local instance in Object Explorer.
2. Right-click the **Databases** node → **Import Data-tier Application…**
3. **Import Settings** → Import from local disk → browse to the `.bacpac`.
4. **Database Settings** → set **New database name** to `CMS-0-4`.
5. Next → Finish. Expect 5–15 minutes.

> Import always creates a **new** database. It cannot import into an existing one.
> If `CMS-0-4` already exists, drop or rename it first.

### Option B — SqlPackage CLI

```powershell
SqlPackage /Action:Import `
  /SourceFile:"C:\path\to\CMS-0-4-20260917.bacpac" `
  /TargetServerName:"localhost" `
  /TargetDatabaseName:"CMS-0-4" `
  /TargetTrustServerCertificate:True
```

---

## Step 3 — Verify the import

```sql
USE [CMS-0-4];

-- should return 149
SELECT COUNT(*) AS Tables FROM sys.tables;

-- should return 20260901075242_AddStudentImageUrl
SELECT TOP 1 MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId DESC;

-- should list SystemAdmin, Registry, Student, Finance, Facility, ... (24+ rows)
SELECT Name FROM AspNetRoles ORDER BY Name;

SELECT COUNT(*) AS Users FROM AspNetUsers;
```

Roles and users come across with the data, so you can sign in with existing
accounts and the 162 role-gated pages will work. **No manual role seeding is
needed** — unlike a from-scratch `Update-Database`, which would leave
`AspNetRoles` empty.

---

## Step 4 — Point the app at it (VS Code / command line)

There is no Visual Studio on this machine, so secrets go in via the CLI. The
`UserSecretsId` is already declared in `CMSWeb_Server.csproj`, so these commands
work as-is. Run them from the solution folder:

```
cd "C:\Users\siti-sarah.sihar\Desktop\GAS Projects\CMS_Intern_2608"

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Data Source=localhost;Initial Catalog=CMS-0-4;Integrated Security=True;Encrypt=True;TrustServerCertificate=True" --project CMSWeb_Server

dotnet user-secrets set "ConnectionStrings:AzureConnectionString" "UseDevelopmentStorage=true" --project CMSWeb_Server

dotnet user-secrets set "Authentication:Google:ClientId" "PASTE_CLIENT_ID" --project CMSWeb_Server

dotnet user-secrets set "Authentication:Google:ClientSecret" "PASTE_CLIENT_SECRET" --project CMSWeb_Server

dotnet user-secrets set "SystemSettings:SeedDatabase" "FALSE" --project CMSWeb_Server
```

Check them back with:

```
dotnet user-secrets list --project CMSWeb_Server
```

Notes:

- `Data Source` — `localhost` is the default instance on this machine. The machine
  name `2022079117476` works too. It must match what you imported into.
- **The Google keys are not optional.** `Program.cs` assigns `googleOptions.ClientId`
  with no null fallback, so the app throws
  `ArgumentException: The 'ClientId' option must be provided` at startup without them.
- Secrets are stored per-user outside the repo, at
  `%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json`. Nothing is
  written into the source tree.

---

## Step 5 — Run

One time, so HTTPS works:

```
dotnet dev-certs https --trust
```

Start Azurite in its own terminal and leave it running:

```
azurite --location "C:\azurite" --silent
```

Then run the web app:

```
dotnet run --project CMSWeb_Server
```

It reads `Properties/launchSettings.json`, so it comes up on
`https://localhost:7220` with `ASPNETCORE_ENVIRONMENT=Development`. Ctrl+C stops it.
Sign in with an account from the restored database.

You do **not** need to unload `CMS_Mobiles` when running this way —
`dotnet run --project` builds only CMSWeb_Server and its dependencies, so the
net8.0 MAUI project is never touched. (`dotnet build CMS-0.1.sln` *would* fail on it.)

Do not run **CMS_Functions** locally — two of its timer functions fire every 2 and
5 minutes and send real email.

### Debugging in VS Code

Install the **C# Dev Kit** extension. It will offer to generate `.vscode/launch.json`
and `tasks.json` for CMSWeb_Server; accept, then F5 attaches the debugger with
breakpoints working.

### If the build behaves oddly

This machine has both SDK 6.0.428 and 10.0.400, and `dotnet` picks the newest by
default. If you hit unexplained build errors, pin the SDK with a `global.json`
beside `CMS-0.1.sln`:

```json
{ "sdk": { "version": "6.0.428", "rollForward": "latestPatch" } }
```

---

## Do NOT run `Update-Database` against this database

The restored database is already at the code's latest migration. Leave
`SystemSettings:SeedDatabase` at `FALSE` so `DbInitializer` never calls
`Database.Migrate()`.

There is a quirk worth knowing about. The repo has **302** migration files but
`__EFMigrationsHistory` has **298** rows. The four unrecorded ones are:

- `20240610_AddSSISurveyAnswerAndStudent`
- `20240610_UpdateSSISurveyAnswer_AddRankAndComment`
- `20260204000000_AddStudentEmployment`
- `20260210000000_AddTuitionFee`

These were hand-written and are missing both the `[Migration("...")]` attribute and
their `.Designer.cs` files, so **EF Core does not discover them as migrations at
all**. They will not show up as pending and will not be applied. Their tables
(`SSISurveyAnswers`, `SSISurveyStudents`, `StudentEmployments`, `TuitionFees`) are
already present in the restored database.

So nothing is broken today — but the schema those four files describe is only in
the database because someone ran it by hand. A fresh `dotnet ef database update`
on an empty database would produce a schema **missing those four tables**, and the
app would fail at runtime. Worth fixing deliberately at some point by regenerating
them as proper migrations.

---

## Troubleshooting

| Symptom | Cause / fix |
|---|---|
| `Could not import package ... login 'readonlylogin' does not exist` | Step 1 was skipped. Drop the partially-created database, create the login, re-import. |
| `Unsupported and/or invalid target version` | Target instance is older than SQL Server 2016. |
| `The 'ClientId' option must be provided` on startup | Google auth keys missing from user secrets (Step 4). |
| Login page works, but every module page says access denied | Check `AspNetUserRoles` — your account has no role row. |
| Files/photos fail to load or upload | Azurite is not running, or `AzureConnectionString` is missing. |
| `error 26 - Error Locating Server/Instance Specified` | You used `.\SQLEXPRESS`. This machine runs a **default** instance — use `localhost` (or `2022079117476`), with no backslash suffix. |
| Want to confirm the engine is up | `sqlcmd -S localhost -No -E` then `select @@Version` + `go`. |
