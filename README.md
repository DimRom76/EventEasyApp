# EventEaseApp

EventEaseApp is a Blazor WebAssembly app for managing events and attendee registrations.

## Requirements

- .NET 10 SDK

## Run locally

From the project directory:

```bash
dotnet restore
dotnet run
```

Open the local URL printed by `dotnet run` (the development profile uses `http://localhost:5097`).

To build the project:

```bash
dotnet build
```

## Features

- Browse events, including two sample events loaded at startup.
- Create and edit events.
- View event details and registered attendees.
- Register attendees and mark attendance.

## Routes

| Route | Description |
| --- | --- |
| `/events` | Browse events |
| `/event/new` | Create an event |
| `/event/{id}` | View event details and registrations |
| `/event/edit/{id}` | Edit an event |
| `/event/new-attendee/{id}` | Register an attendee for an event |

## Data storage

Events and registrations are kept in memory by `EventService`. There is no database or backend API, so changes are lost when the application restarts or the page is reloaded.
