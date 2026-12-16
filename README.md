# Movie Ticket Booking System

Clean Architecture solution (.NET 10) — API / Core / Infrastructure / Tests — with a React frontend added later.

## Projects
- `MovieTicketBooking.API` — Controllers, Program.cs, DI, JWT, Swagger
- `MovieTicketBooking.Core` — Entities, DTOs, Interfaces (no external dependencies)
- `MovieTicketBooking.Infrastructure` — EF Core DbContext, Repositories, Services
- `MovieTicketBooking.Tests` — xUnit tests

## Setup
1. Update the connection string in `MovieTicketBooking.API/appsettings.json`
2. Set `MovieTicketBooking.API` as the Startup Project
3. Open Package Manager Console, set Default Project to `MovieTicketBooking.Infrastructure`, run:
   `Add-Migration InitialCreate -StartupProject MovieTicketBooking.API`
   `Update-Database -StartupProject MovieTicketBooking.API`
4. Run the API (F5) — Swagger UI opens at `/swagger`