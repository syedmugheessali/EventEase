# EventEase

EventEase is a responsive event-management application built with ASP.NET Core Blazor Server, C#, Entity Framework Core, and SQLite. It began as a component and form-validation exercise and now persists real event and registration records with end-to-end CRUD workflows.

![EventEase event dashboard](docs/eventease-dashboard.webp)

## Features

- Create, read, update, search, and delete event records.
- Persist events, registrations, and attendance in a real SQLite database.
- Register attendees with DataAnnotations validation, duplicate protection, and capacity checks.
- Track attendance without allowing check-ins beyond capacity.
- Review and cancel registrations made in the current browser session.
- Confirm destructive event and registration actions.
- Show clear loading, empty, success, and error states.
- Use responsive tables, forms, navigation, touch targets, and visible keyboard focus.

## Technology

- .NET 8 and ASP.NET Core Blazor Server
- C# and Razor components
- Entity Framework Core 8
- SQLite
- CSS without a UI framework

## Run locally

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```powershell
cd EventEase/EventEase
dotnet restore
dotnet run
```

Open the URL printed by ASP.NET Core. The application creates `Data/eventease.db` automatically on first run. The database starts empty so every displayed record is genuine user-entered data.

## Database configuration

The safe local default is `Data Source=Data/eventease.db`. For another SQLite location, set the environment variable below before starting the app:

```env
EVENTEASE_CONNECTION_STRING=Data Source=C:/secure/path/eventease.db
```

`.env.example` contains the variable name only. Database files and local `.env` files are ignored by Git. No credentials or service secrets are required for SQLite.

The schema contains:

- `Events`: event details, capacity, and attendance count.
- `Registrations`: attendee details linked to an event by foreign key.
- A unique index on event and normalized email behavior to prevent duplicate registrations.
- Cascade deletion so an explicitly deleted event also removes its registrations.

## Deployment

Publish with the .NET CLI:

```powershell
dotnet publish EventEase/EventEase/EventEase.csproj -c Release -o publish
```

Deploy the `publish` output to a host that supports persistent storage for SQLite, such as Azure App Service with a mounted data path. Set `EVENTEASE_CONNECTION_STRING` in the host dashboard to that persistent location, enable HTTPS, and do not commit the production database.

This project does not currently have a verified public deployment URL.

## Source layout

```text
EventEase/EventEase/
├── Data/                 # EF Core database context; runtime database is ignored
├── Models/               # Validated event and registration entities
├── Pages/                # Event CRUD, registration, attendance, and session views
├── Services/             # Async database operations and session state
├── Shared/               # Layout, navigation, and reusable event card
└── wwwroot/css/          # Responsive interface styles
```
