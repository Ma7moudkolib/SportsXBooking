<p align="center">
  <img src="Frontend/public/SportsXBookingLogo.png" alt="SportsXBooking Logo" width="600">
</p>

<h3 align="center">Connecting Sports. Simplifying Bookings.</h3>

<p align="center">
  A full-stack platform for booking and managing sports playgrounds — connecting facility owners with athletes through real-time availability, automated pricing, and role-based dashboards.
</p>

<p align="center">
  <a href="https://sports-x-booking.vercel.app">Live Demo</a> ·
  <a href="#getting-started">Getting Started</a> ·
  <a href="#architecture">Architecture</a>
</p>

---

## Overview

Booking a sports venue — football, padel, or tennis — is often done through phone calls or messaging apps with no real-time availability, no transparent pricing, and no way for owners to manage their facilities at scale.

**SportsXBooking** solves this with a complete multi-role platform: players discover and book venues with validated time slots, owners manage their playgrounds and track performance through analytics, and admins oversee the entire ecosystem.

---

## Features

### Player
- Browse and search playgrounds by sport type and city
- View playground details, reviews, and average ratings
- Book available time slots with automatic price calculation
- Manage personal bookings and cancel when needed
- View payment history per booking

### Owner
- Create and manage playgrounds with image uploads
- View incoming bookings with filters (by playground, status, date)
- Confirm or reject bookings
- Access analytics dashboard — revenue, cancellation rate, per-playground performance, and monthly trends

### Admin
- Manage all platform users (list and delete)
- Full access to playground and booking management
- Role-based access control across the platform

---

## Project Workflow

1. **Player** discovers playgrounds via the gallery (filterable by sport and city), views details and available time slots, and creates a booking.
2. **Backend** validates time-slot availability (overlap check), calculates the total price based on duration and hourly rate, and stores the booking with `Pending` status.
3. **Owner** receives the booking in their dashboard, reviews the details, and confirms or rejects it.
4. **Owner** monitors performance through an analytics dashboard showing revenue, booking counts, cancellation rates, and per-playground statistics.
5. **Admin** manages users and maintains platform integrity through role-based access control.

---

## Tech Stack

| Layer | Technologies |
|-------|-------------|
| **Frontend** | Angular 21, Angular Signals, RxJS, TypeScript 5.9, Tailwind CSS 3.4 |
| **Backend** | ASP.NET Core 9, Entity Framework Core 9, ASP.NET Core Identity |
| **Database** | SQL Server 2022 |
| **Authentication** | JWT (HMAC-SHA256), Role-based Authorization (Player, Owner, Admin) |
| **Testing** | xUnit, Moq, AutoFixture |
| **Infrastructure** | Docker, Docker Compose, GitHub Actions (CI/CD) |
| **Deployment** | Vercel (Frontend), RunASP.net (Backend API) |

---

## Architecture

The backend follows **Clean Architecture** with strict dependency direction:

```
Domain ← Application ← Infrastructure ← Presentation
```

- **Domain** — Entities (User, Playground, Booking, Payment, Review), repository interfaces, custom exceptions. Zero external dependencies.
- **Application** — Business logic services, DTOs, AutoMapper profiles, service interfaces. Depends only on Domain.
- **Infrastructure** — EF Core `RepositoryContext`, repository implementations, file storage, database configurations and seed data. Implements Domain interfaces.
- **Presentation** — REST API controllers, middleware, DI configuration, JWT setup. Composes all layers.

### Key Patterns

- **Repository + Unit of Work** — Generic `RepositoryBase<T>` with `RepositoryManager` aggregating all repositories under a single `SaveAsync()` call.
- **Service Manager Facade** — `IServiceManager` exposes all services through one interface with lazy instantiation.
- **Global Exception Handler** — Middleware maps `NotFoundException` → 404, `BadRequestException` → 400, unhandled → 500.
- **Signal-based State** — Frontend uses Angular Signals for auth, loading, and toast notification state instead of RxJS BehaviorSubjects.
- **Functional Interceptors & Guards** — Angular 21 style `HttpInterceptorFn` and `CanActivateFn`.

---

## Authentication & Authorization

- **JWT Authentication** with HMAC-SHA256 signing, 60-minute token expiry
- **Three seeded roles:** Player, Owner, Admin
- **Role-based endpoint protection** via `[Authorize(Roles = "...")]` attributes
- **Frontend guards:** `authGuard` redirects unauthenticated users; `roleGuard` enforces role membership
- **Auto-logout** on 401 responses via HTTP interceptor

---

## Unit Testing

Backend services are tested with **xUnit**, **Moq**, and **AutoFixture**:

- `BookingServiceTests` — Booking creation, cancellation, time-slot validation, retrieval
- `PlaygroundServiceTests` — CRUD operations, search, owner queries, image storage
- `AuthenticationServiceTests` — Registration and login flows (skeleton)
- `Userservicetests` — User management operations
- `Reviewservicetests` — Review creation and retrieval
- `Paymentservicetests` — Payment lookup

Tests are run automatically in the CI pipeline on every push and pull request.

---

## Docker & Docker Compose

The project uses **multi-stage Docker builds** for optimized images:

- **Backend** — 4-stage build: restore → build (Release) → development (hot-reload via `dotnet watch`) → production (minimal ASP.NET runtime image)
- **Frontend** — 2-stage build: Node.js build → Nginx serve (static files)

### Production

```bash
docker-compose up --build
```

Spins up SQL Server, the backend API (port 8080), and the frontend (port 8082) on a shared network with health checks and persistent volumes.

### Development

```bash
docker-compose -f docker-compose.dev.yml up --build
```

Mounts source code for hot-reload, exposes database port, and uses the development build target.

---

## CI/CD — GitHub Actions

Four pipelines run on every push/PR to `master`:

| Pipeline | What It Does |
|----------|-------------|
| **Backend CI** | Restore → Build (Release) → Run unit tests |
| **Backend CD** | Docker Buildx → Push to Docker Hub (semver + SHA tags) |
| **Frontend CI** | npm install → Build |
| **Frontend CD** | Docker Buildx → Push to Docker Hub (latest + SHA tags) |

CD pipelines trigger only after their respective CI pipelines pass. Docker images are tagged with both `latest` and the commit SHA for traceability.

---

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js 20+](https://nodejs.org/)
- [Docker](https://www.docker.com/) (optional)

### Quick Start with Docker

```bash
git clone https://github.com/MahmoudKolib/SportsXBooking.git
cd SportsXBooking
docker-compose up --build
```

### Manual Setup

**Backend:**

```bash
cd Backend
dotnet restore
dotnet ef database update --project Infrastructure --startup-project Presentation
dotnet run --project Presentation
```

API runs at `http://localhost:5212`.

**Frontend:**

```bash
cd Frontend
npm install
ng serve
```

Frontend runs at `http://localhost:4200`.

---

## License

This project is licensed under the MIT License.
