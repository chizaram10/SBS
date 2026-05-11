# Subscription Billing System (SBS)

## Run

```bash
dotnet run --project SBS.API
```

Swagger UI: `https://localhost:{port}/swagger`

## Test

```bash
dotnet test SBS.Tests
```

## Architecture

Clean Architecture with strict dependency flow:

```
SBS.API → SBS.Application → SBS.Domain
SBS.API → SBS.Infrastructure → SBS.Domain
```

Infrastructure and Application both depend only on Domain. Infrastructure does **not** depend on Application.

### Layers

| Layer | Responsibility |
|---|---|
| `SBS.Domain` | Aggregates, Value Objects, Domain Events, Enums, Repository & Service interfaces, Outbox model |
| `SBS.Application` | CQRS command/query handlers (MediatR), DTOs, Responses, Event handlers, Logging behavior |
| `SBS.Infrastructure` | EF Core (InMemory), Repository implementations, UnitOfWork, Idempotency, Background jobs, Serilog |
| `SBS.API` | Minimal API endpoints, Filters, DI composition root |

### Project Structure

```
SBS.Domain/
├── Aggregates/         — Customer, Subscription, Invoice aggregates + value objects
├── Common/             — Entity base, Money, DomainEventNotification
├── Enums/              — BillingInterval, Currency, PlanName, SubscriptionStatus
├── Events/             — SubscriptionActivated, InvoiceGenerated, PaymentReceived
├── Interfaces/
│   ├── Repositories/   — IRepository<T>, ICustomerRepository, ISubscriptionRepository, IInvoiceRepository, IUnitOfWork
│   └── Services/       — IIdempotencyService
└── Outbox/             — OutboxMessage

SBS.Application/
├── Behaviors/          — LoggingBehavior (MediatR pipeline)
├── Commands/           — Command records (CreateCustomer, CreateSubscription, CancelSubscription, PayInvoice)
├── CommandHandlers/    — Command handler implementations
├── EventHandlers/      — SubscriptionActivatedHandler, InvoiceGeneratedHandler, PaymentReceivedHandler
├── Queries/            — Query records
├── QueryHandlers/      — Query handler implementations
├── DTOs/               — CustomerDto, SubscriptionDto, InvoiceDto
└── Responses/          — CommandResult<T>

SBS.Infrastructure/
├── BackgroundJobs/     — BillingCycleJob, OutboxProcessorJob
├── Idempotency/        — IdempotencyRecord, IdempotencyService
├── Logging/            — SerilogConfiguration
├── Persistence/
│   ├── Configurations/ — EF entity configurations
│   └── AppDbContext
└── Repositories/       — CustomerRepository, SubscriptionRepository, InvoiceRepository, UnitOfWork

SBS.API/
├── Endpoints/          — CustomerEndpoints, SubscriptionEndpoints, InvoiceEndpoints
├── Filters/            — IdempotencyKeyFilter, IdempotencyHeaderOperationFilter
└── Models/             — Request models
```

## Domain Model

### Aggregates

- **Customer** — owns `Email` value object; name/email invariants enforced in constructor
- **Subscription** — raises `SubscriptionActivated` and `InvoiceGenerated` on creation (first invoice); raises `InvoiceGenerated` on each billing cycle advance via `BillingCycleJob`; guards double-cancel; `NextBillingDate` advances by interval on each cycle
- **Invoice** — guards double-pay; raises `PaymentReceived` on payment

### Value Objects

- `Email` — regex-validated, normalized to lowercase
- `Money` — non-negative amount, `Currency` enum, currency-mismatch guard on Add
- `BillingPlan` — `PlanName` enum + Money + `BillingInterval` enum; owns `GetNextBillingDate(from)` helper

## Enum Values

All enum fields are sent and received as **strings**.

### `PlanName`
| Value | Description |
|---|---|
| `Basic` | Basic plan |
| `Pro` | Pro plan |
| `Enterprise` | Enterprise plan |

### `Currency`
| Value | Description |
|---|---|
| `USD` | US Dollar |
| `EUR` | Euro |
| `GBP` | British Pound |

### `BillingInterval`
| Value | Description |
|---|---|
| `Monthly` | Billed every month |
| `Yearly` | Billed every year |

### `SubscriptionStatus` (read-only, returned in responses)
| Value | Description |
|---|---|
| `Active` | Subscription is active |
| `Cancelled` | Subscription has been cancelled |

### `InvoiceStatus` (read-only, returned in responses)
| Value | Description |
|---|---|
| `Pending` | Invoice is awaiting payment |
| `Paid` | Invoice has been paid |

## Domain Events

| Event | Raised by | Handled by |
|---|---|---|
| `SubscriptionActivated` | `Subscription.Create` | Logs activation |
| `InvoiceGenerated` | `Subscription.Create` and `Subscription.AdvanceBillingCycle` | Creates invoice |
| `PaymentReceived` | `Invoice.Pay` | Logs payment |

## CQRS

Commands carry an `IdempotencyKey` (Guid) and `RequestPath`. The `IIdempotencyService` stores results scoped to the endpoint path — replaying a key on a different endpoint returns a 400 error.

## Outbox Pattern

`UnitOfWork.SaveChangesAsync`:
1. Collects domain events from all EF-tracked aggregates
2. Writes `OutboxMessage` records in the same `SaveChanges` transaction

`OutboxProcessorJob` (every 10s) dispatches unprocessed outbox messages via MediatR — guarantees at-least-once delivery on process crash.

## Background Jobs

- **`BillingCycleJob`** — ticks every 60s, finds active subscriptions where `NextBillingDate <= now`, calls `AdvanceBillingCycle()` which raises `InvoiceGenerated`
- **`OutboxProcessorJob`** — ticks every 10s, processes up to 20 unprocessed outbox messages per tick

## Logging

Serilog with console and rolling daily file sink under `logs/sbs-{date}.log`. Configured via `appsettings.json`. Development overrides minimum level to `Debug`.

## API Endpoints

| Method | Path | Description |
|---|---|---|
| `GET` | `/customers` | Get all customers |
| `GET` | `/customers/{id}` | Get customer by id |
| `POST` | `/customers` | Create customer |
| `GET` | `/subscriptions/{id}` | Get subscription by id (includes `NextBillingDate`) |
| `GET` | `/subscriptions/customer/{customerId}` | Get subscriptions for a customer |
| `POST` | `/subscriptions` | Create & activate subscription |
| `DELETE` | `/subscriptions/{id}` | Cancel subscription |
| `POST` | `/invoices/{id}/pay` | Pay invoice |
| `GET` | `/invoices/customer/{customerId}` | Get invoices for a customer |

Write endpoints (`POST`) require an `Idempotency-Key` header (GUID).

### Example: Create Customer

```json
POST /customers
Idempotency-Key: 3fa85f64-5717-4562-b3fc-2c963f66afa6

{
  "name": "Alice Smith",
  "email": "alice@example.com"
}
```

### Example: Create Subscription

```json
POST /subscriptions
Idempotency-Key: 4fa85f64-5717-4562-b3fc-2c963f66afa6

{
  "customerId": "{customerId}",
  "planName": "Pro",
  "price": 29.99,
  "currency": "USD",
  "interval": "Monthly"
}
```

### Example: Pay Invoice

```json
POST /invoices/{invoiceId}/pay
Idempotency-Key: 5fa85f64-5717-4562-b3fc-2c963f66afa6
```

## Design Decisions

- **No anemic domain** — all business rules live on aggregates, handlers only orchestrate
- **Single invoice creation path** — both the first invoice (on activation) and subsequent invoices (on billing cycle) are created via `InvoiceGenerated` event handled by `InvoiceGeneratedHandler`
- **Infrastructure independent of Application** — both depend only on Domain; interfaces (`IUnitOfWork`, `IIdempotencyService`, repository interfaces) live in Domain
- **`DomainEventNotification<T>`** bridges domain events to MediatR `INotification` without the Domain taking a dependency on MediatR
- **EF private constructors** — aggregates use static factory methods; EF hydrates via private parameterless constructors
- **Idempotency scoped to endpoint** — `IdempotencyKey` is validated against the original request path; reusing a key on a different endpoint returns 400
- **Outbox atomicity** — domain events and outbox messages written in the same `SaveChanges` call, preventing lost events on crash
- **Enum string serialization** — all enums serialized as strings in requests and responses for readability
- **`BillingPlan.GetNextBillingDate`** — interval logic centralised on the value object with a switch expression defaulting to Monthly, making it easy to add new intervals
