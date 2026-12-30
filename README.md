# JEX Assessment – Companies & Vacancies API

A REST API (ASP.NET Core Web API, .NET 10 LTS) for managing companies and their vacancies, built with Entity Framework Core on SQLite and structured using Clean Architecture.

## How to run

Requirements: the .NET 10 SDK (LTS).

```bash
dotnet run --project src/JexAssessment.Api
```

- In Development the SQLite database `jex-assessment.db` is created, migrated and filled with sample data automatically on the first run, so no database setup is needed.
- Open `/scalar` (for example `http://localhost:5035/scalar`) to browse and try every endpoint. The OpenAPI document is at `/openapi/v1.json`.
- To start from an empty database, stop the API and delete `src/JexAssessment.Api/jex-assessment.db`.

### Sample data

| Company | Vacancies | Shown in user story 2? |
| --- | --- | --- |
| Harbour Logistics | Two active vacancies | Yes |
| Polder Software | One inactive vacancy | No |
| Dune Consultancy | None | No |

Creating a new migration after a model change:

```bash
dotnet ef migrations add <Name> \
  --project src/JexAssessment.Infrastructure \
  --startup-project src/JexAssessment.Api \
  --output-dir Persistence/Migrations
```

## Architecture

The solution follows Clean Architecture: dependencies point inwards, and the domain has no dependency on EF Core or HTTP.

| Project | Responsibility | References |
| --- | --- | --- |
| `JexAssessment.Domain` | Entities, value objects and business rules. No packages | – |
| `JexAssessment.Application` | Use cases (commands and queries), validation, DTOs and the `IAppDbContext` abstraction | Domain |
| `JexAssessment.Infrastructure` | EF Core `AppDbContext`, entity configurations, migrations, SQLite | Application |
| `JexAssessment.Api` | Controllers, error handling, OpenAPI and dependency injection wiring | Application, Infrastructure |

```
Api ──► Application ──► Domain
 │            ▲
 └──► Infrastructure (implements IAppDbContext)
```

## Endpoints

| User story | Method and route | Result |
| --- | --- | --- |
| 1 | `GET /api/companies` | All companies |
| 1 | `GET /api/companies/{id}` | One company with all its vacancies (404 if unknown) |
| 1 | `POST /api/companies` | Create a company: 201 with its id |
| 1 | `PUT /api/companies/{id}` | Update name and address: 204 |
| 1 | `DELETE /api/companies/{id}` | Delete a company and its vacancies: 204 |
| 1 | `GET /api/vacancies?companyId=&isActive=` | All vacancies, optionally filtered |
| 1 | `GET /api/companies/{companyId}/vacancies` | The vacancies of one company |
| 1 | `GET /api/vacancies/{id}` | One vacancy (404 if unknown) |
| 1 | `PUT /api/vacancies/{id}` | Update title, description and active flag: 204 |
| 1 | `DELETE /api/vacancies/{id}` | Delete a vacancy: 204 |
| 2 | `GET /api/companies/with-active-vacancies` | Companies with at least one active vacancy, each with only its active vacancies |
| 1, 3 | `POST /api/companies/{companyId}/vacancies` | Create a vacancy for a company (title required): 201 with its id; 404 if the company is unknown |

Example request for user story 3:

```http
POST /api/companies/{companyId}/vacancies
Content-Type: application/json

{ "title": "Backend Developer", "description": null }
```

Errors are returned as RFC 7807 problem details: 400 for validation and business-rule errors (with the field errors), 404 for an unknown id.

## Design decisions

### Domain model

- **`Company` is the aggregate root.** Vacancies are created only through `company.AddVacancy(...)`; the `Vacancy` constructor is `internal`, so a vacancy cannot exist without its company.
- **Encapsulation.** Properties have private setters and change through methods (`Rename`, `Relocate`, `Update`, `Activate`, `Deactivate`), so an invalid company or vacancy cannot be created. EF Core uses the private parameterless constructors.
- **Rules live in the domain.** A company needs a name and an address; a vacancy needs a title. Violations throw a `DomainException`. Request validation in the Application layer will give friendly 400 responses on top of this.
- **`Address` is a value object** (an immutable record with its own validation): street, postal code and city.
- **Vacancy description is optional.** User story 1 lists title and description, but user story 3 requires only the title, so `Description` is nullable.
- **Active vacancies.** User story 2 shows only companies with at least one active vacancy, so a vacancy has an `IsActive` flag. A new vacancy starts active. A publication window (`PublishedFrom` / `PublishedUntil`) would be a natural extension but is out of scope for this time box.
- **Ids are Guids generated in the domain**, so an entity has its identity before it is saved and no database round-trip is needed.

### Persistence

- **SQLite** for zero setup: the reviewer only has to run the API. Moving to SQL Server only changes `UseSqlite` and the connection string in the Infrastructure project.
- **`Address` is mapped as an EF Core owned type**: no separate table or identity, stored as `Street`, `PostalCode` and `City` columns on `Companies`.
- **Company → vacancies** is a one-to-many relationship with cascade delete. EF Core writes through the private `_vacancies` field, so the collection stays read-only to callers.
- **Column limits**: company name 200, street 200, postal code 20, city 100, vacancy title 200, description 4000.
- **Index on `(CompanyId, IsActive)`** to support the "companies with at least one active vacancy" query.
- **No generic repository.** Handlers use `IAppDbContext` (an interface in the Application layer that exposes the `DbSet`s). EF Core already provides the unit of work and repository behaviour; an extra repository layer would add code without adding value at this size. The interface keeps the Application layer independent of the concrete `DbContext`.
- **Automatic migration only in Development**, for review convenience. In production, migrations would run as a separate deployment step.

### Application layer

- **CQRS with MediatR.** Every use case is a command (changes state) or a query (reads), with one handler each. Controllers stay thin and only translate HTTP to requests.
- **Validation as a pipeline behaviour.** FluentValidation validators run automatically before each handler (`ValidationBehavior`), so handlers only contain the use case. Failures return 400 with the field errors.
- **Two layers of rules.** Validators give friendly field-level errors (required fields, maximum lengths matching the database); the domain still guards its own invariants, so an invalid entity can never be created even if a validator is missing.
- **Queries read with `AsNoTracking` and project straight to DTOs**, so only the needed columns are loaded and no entity leaves the Application layer.
- **User story 2** filters in the database (`Where(c => c.Vacancies.Any(v => v.IsActive))`) and returns each company with only its active vacancies.
- **Vacancies are created through the aggregate** (`company.AddVacancy`), which enforces that a vacancy always belongs to an existing company (404 otherwise).
- **Unknown ids throw `NotFoundException`**, mapped to 404 in the API.
- **MediatR 12.x** is used deliberately: it is the last Apache-2.0 version; newer versions have a commercial licence.

### API

- **Thin controllers.** A controller maps the HTTP request to a command or query and the result to a status code: `201 Created` with a `Location` header for creates, `204 No Content` for updates and deletes.
- **Separate request contracts** (`Contracts/Requests.cs`) so the id comes from the route and the body cannot contradict it.
- **Vacancies are created under their company** (`POST /api/companies/{companyId}/vacancies`), which matches the aggregate and user story 3; editing and deleting use `/api/vacancies/{id}` so the back-office does not need the company id.
- **One global exception handler** (`IExceptionHandler`) turns exceptions into problem details: `ValidationException` and `DomainException` to 400, `NotFoundException` to 404, anything else to a logged 500 without internal details.
- **Scalar** provides the interactive API reference on top of the built-in .NET OpenAPI document.
- **Seed data** covers each case of user story 2, so the filter can be checked straight away.

## Status

| Part | Status |
| --- | --- |
| Solution structure (Clean Architecture) | Done |
| Domain model: `Company`, `Vacancy`, `Address` | Done |
| Infrastructure: EF Core, SQLite, configurations, initial migration | Done |
| Application layer: commands, queries, validation, DTOs for all three user stories | Done |
| User story 1: CRUD endpoints for companies and vacancies (back-office) | Done |
| User story 2: endpoint listing companies with at least one active vacancy | Done |
| User story 3: endpoint to create a vacancy for a company (title required) | Done |
| Error handling (ProblemDetails for 400 and 404), API reference UI, seed data | Done |

## How I tested

Automated tests were out of scope, so I tested every user story manually through the Scalar API reference, starting from the seed data:

| Scenario | Request | Result |
| --- | --- | --- |
| User story 2 | `GET /api/companies/with-active-vacancies` | Only Harbour Logistics (Polder has only an inactive vacancy, Dune has none) |
| User story 3 | `POST /api/companies/{polderId}/vacancies` with `{ "title": "Backend Developer" }` | 201 Created with a Location header |
| User story 2 after 3 | Same list request again | Polder now appears, with only its active vacancy |
| Validation | `POST` a vacancy with `{ "title": "" }` | 400 problem details: 'Title' must not be empty |
| Unknown id | `GET /api/companies/{unknown-guid}` | 404 problem details |
| Delete | `DELETE /api/companies/{id}` | 204, its vacancies are deleted with it |
| CRUD | Create, read, update and delete for companies and vacancies | Expected status codes and data |

## Out of scope

As stated in the assignment:

- Tests
- Authentication and authorisation

## Next steps

With more time I would add:

- Unit tests for the domain rules and the handlers, and integration tests for the endpoints.
- Authentication and authorisation (back-office versus public endpoints).
- Pagination and filtering on the list endpoints.
- A publication window for vacancies instead of a single `IsActive` flag.

## Time spent

About 1.5 hours, including reading the assignment, setup, the three user stories, manual testing and this README.

Within that time I prioritised a clean structure, correct behaviour for all three user stories and consistent error handling. Tests and authentication were out of scope, as stated in the assignment; see Next steps.

## Use of AI tools

I used an AI assistant (Claude) as a pair programmer for scaffolding and reviewing. The design decisions are mine, and I can explain every part of the code.
