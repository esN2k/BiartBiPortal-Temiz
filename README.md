# BiartBiPortal

A small web portal for publishing reports inside a company. I built it as an internship assignment. It is a prototype and has not been used in production.

## What it does

- Users sign in and read published reports. They can filter by category and search in titles and summaries.
- Admins add, edit and publish reports, and manage the categories.
- A report can belong to more than one category.

Reports are written as text in the admin pages. The portal does not connect to a data warehouse or draw charts.

The interface is in Turkish.

## Built with

ASP.NET Core MVC (.NET 8), Entity Framework Core, ASP.NET Core Identity for sign-in and the Admin/User roles, SQLite.

## Running it

You need the .NET 8 SDK and the EF Core command line tool (`dotnet tool install --global dotnet-ef`).

```bash
dotnet restore
dotnet ef database update
dotnet run
```

The migrations create the SQLite database with two test accounts and three sample categories. The test accounts are for local use only. Remove them from `Models/VeritabaniContext.cs` before putting the portal on a server.
