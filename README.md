# StayHolm

StayHolm is a short-term rental application developed as **My Akademi Project 3**, with a MongoDB-oriented data model for properties, categories, users, reservations, and reviews.

> Project status: the ASP.NET Core MVC foundation, domain entities, DTOs, and service contracts are in place. MongoDB persistence and application workflows are the next milestones.

## Tech stack

- .NET 10
- ASP.NET Core MVC
- C#
- MongoDB-oriented domain design

## Domain model

- **Houses** — listings with location, capacity, pricing, amenities, images, and availability metadata
- **Categories** — property classification
- **App users** — profile, contact, and role information
- **Reservations** — booking status and date ranges
- **Reviews** — guest feedback and ratings

## Solution structure

```text
.
|-- Stayholm.slnx
`-- Stayholm/
    |-- Controllers/
    |-- Dtos/
    |-- Entities/
    |-- Services/
    |-- Settings/
    |-- Views/
    `-- Stayholm.csproj
```

## Run locally

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

```bash
git clone https://github.com/poyrazavsever/stayholm.git
cd stayholm
dotnet restore
dotnet run --project Stayholm/Stayholm.csproj
```

## MongoDB configuration

When persistence is configured, store the MongoDB connection string outside source control—for example, in .NET user secrets or environment variables. The `DatabaseSettings` class provides the configuration shape.

```bash
dotnet user-secrets init --project Stayholm/Stayholm.csproj
```

## Roadmap

- [ ] Add the MongoDB driver and bind `DatabaseSettings`
- [ ] Implement repositories and service operations
- [ ] Build property listing, reservation, and review workflows
- [ ] Add authentication and role-based access
- [ ] Add validation and automated tests

## License

No license has been selected yet. All rights are reserved by the repository owner.
