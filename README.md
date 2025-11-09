# AuditMiddlewareSample

ASP.NET Core Web API sample demonstrating:
- Global audit logging middleware capturing all requests/responses
- Audit action filter to capture before/after snapshots for Create/Update/Delete
- JWT authentication (placeholder configuration)
- EF Core using SQL Server LocalDB to store AuditLogs
- Background AuditService that batches writes to the database

## How to run (Windows with LocalDB)

1. Ensure .NET SDK is installed (6.0 / 7.0 / 8.0).
2. Ensure SQL Server LocalDB instance is available: `(localdb)\MSSQLLocalDB`.
3. Open a terminal in this folder and run:
   ```bash
   dotnet restore
   dotnet build
   dotnet run --project ./src/AuditMiddlewareSample
   ```
4. The sample API will run on `https://localhost:7243` (Kestrel port may vary).

## Notes
- The provided connection string in `appsettings.Development.json` points to LocalDB and to an `AuditDb` database.
- EF Core migrations are not included; a SQL script `sql/create_audit_table.sql` is provided to create the `AuditLogs` table manually.
- For demo purposes, JWT authentication is minimally configured; replace `Jwt:Issuer`/`Jwt:Key` with your values.
- This is an MVP: review redaction and PII handling before using in production.
