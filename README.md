# Shelf — ASP.NET Core MVC

A C# ASP.NET Core 8 MVC app for a small book catalog. It uses controllers, Razor views, and Entity Framework Core with SQLite.

## Features

- Home dashboard with catalog stats and featured titles
- Full CRUD for books (create, edit, details, delete)
- Search by title, author, or ISBN, plus genre filter
- Copy-count availability and model validation
- Sample data seeded on first run

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Run

```bash
dotnet restore
dotnet run --project MvcApp/MvcApp.csproj --urls http://localhost:5201
```

Open http://localhost:5201. The SQLite file `MvcApp/library.db` is created automatically.

## Project layout

```
MvcApp/
  Controllers/     Home and Books controllers
  Models/          Book entity and error view model
  Data/            EF Core context and seed data
  Views/           Razor views and shared layout
  wwwroot/         CSS, JS, and static assets
```
