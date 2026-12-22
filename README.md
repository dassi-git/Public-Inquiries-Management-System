# Public Inquiries Management System

A small full-stack app for a customer-support desk: incoming inquiries are listed newest first, and each one moves through the statuses New → In Treatment → Closed.

![The inquiry list, with a button that moves an inquiry to In Treatment](docs/inquiries.png)

## Features

- List all inquiries, newest first
- Update an inquiry's status. The server accepts only the three allowed statuses, ignoring letter case, and stores the canonical spelling
- A clear error for an invalid status (`400`) or an inquiry that doesn't exist (`404`)

## API

| Method | Route | Description |
|---|---|---|
| GET | `/api/Appeals` | All inquiries, newest first |
| PUT | `/api/Appeals/{id}/status` | Change the status: `{ "status": "In Treatment" }` |

## Run it

Requirements: .NET 9 SDK, SQL Server LocalDB, Node.js and the Angular CLI.

```bash
# Server: https://localhost:7096
cd WebApplication1
dotnet ef database update
dotnet run --launch-profile https

# Client: http://localhost:4200
cd appeals-client
npm install
ng serve
```

## Tech stack

ASP.NET Core 9 Web API · Entity Framework Core (SQL Server, migrations) · Angular 21 (standalone components)
