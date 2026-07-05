# EventEase

A Blazor Server application for managing events, registrations, and attendance — built as part of the "Blazor for Front-End Development" course, using Microsoft Copilot to assist with component generation, debugging, and feature development.

## Features

- **Event Card component** (`Shared/EventCard.razor`) — foundational component with two-way data binding for event fields.
- **Routing** — pages for Home (`/`), Registration (`/register`), Attendance Tracker (`/attendance`), and My Registrations (`/my-registrations`), managed via `NavMenu.razor`.
- **Registration Form** — built with `EditForm`, `DataAnnotationsValidator`, and per-field validation (required fields, email format, phone format, seat range limits).
- **State management** — a scoped `EventSessionState` service tracks each user's registrations for their session.
- **Attendance Tracker** — check attendees in per event, with capacity limits enforced.

See [COPILOT_SUMMARY.md](./COPILOT_SUMMARY.md) for a full breakdown of how Copilot assisted at each development stage.

## Running the project

```bash
dotnet restore
dotnet run
```

Then open the URL shown in the console (typically `https://localhost:5001` or similar).

## Project Structure

```
EventEase/
├── Pages/              # Routable pages (Index, Register, AttendanceTracker, MyRegistrations, _Host)
├── Shared/              # Layout and reusable components (MainLayout, NavMenu, EventCard)
├── Models/              # EventItem and Registration data models
├── Services/            # EventService (data) and EventSessionState (session state)
├── wwwroot/css/         # Site styling
├── App.razor            # Router configuration
├── Program.cs           # App startup and DI configuration
└── COPILOT_SUMMARY.md   # Summary of Copilot's role in development
```
