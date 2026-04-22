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
SBS.API → SBS.Infrastructure → SBS.Application → SBS.Domain
```

The Domain has **zero** external dependencies.

### Layers

| Layer | Responsibility |
|---|---|
| `SBS.Domain` | Aggregates, Value Objects, Domain Events, Repository interfaces |
| `SBS.Application` | CQRS handlers (MediatR), Queries, Outbox/UoW/Idempotency interfaces |
| `SBS.Infrastructure` | EF Core (InMemory), Repository impls, UoW, Background jobs |
| `SBS.API` | Minimal API endpoints, DI composition root |

## Domain Model

### Aggregates

- **Customer** — owns `Email` value object; name/email invariants enforced in constructor
- **Subscription** — raises `SubscriptionActivated` on creation (triggers first invoice); raises `InvoiceGenerated` on each billing cycle advance; guards double-cancel
- **Invoice** — guards double-pay; raises `PaymentReceived` on payment

### Value Objects

- `Email` — regex-validated, normalized to lowercase
- `Money` — non-negative amount, currency-mismatch guard on Add
- `BillingPlan` — name + Money + BillingInterval

### Domain Events

| Event | Raised by | Handled by |
|---|---|---|
| `SubscriptionActivated` | `Subscription.Create` | Creates first invoice |
| `InvoiceGenerated` | `Subscription.AdvanceBillingCycle` | Creates invoice for billing cycle |
| `PaymentReceived` | `Invoice.Pay` | Available for downstream (notifications, etc.) |

## CQRS

Commands carry an `IdempotencyKey` (Guid). The `IIdempotencyService` stores results so retried commands return the same response without side effects.

## Outbox Pattern

`UnitOfWork.SaveChangesAsync` atomically:
1. Collects domain events from all EF-tracked aggregates
2. Writes `OutboxMessage` records in the same `SaveChanges` transaction
3. Dispatches events in-process via MediatR

`OutboxProcessorJob` (every 10s) re-publishes unprocessed outbox messages — guarantees at-least-once delivery if the process crashes between steps 2 and 3.

## Background Jobs

- **`BillingCycleJob`** — ticks every 60s, finds active subscriptions where `NextBillingDate <= now`, calls `AdvanceBillingCycle()` which raises `InvoiceGenerated`
- **`OutboxProcessorJob`** — ticks every 10s, processes up to 20 unprocessed outbox messages per tick

## API Endpoints

| Method | Path | Description |
|---|---|---|
| `POST` | `/customers` | Create customer |
| `POST` | `/subscriptions` | Create & activate subscription |
| `DELETE` | `/subscriptions/{id}` | Cancel subscription |
| `POST` | `/invoices/{id}/pay` | Pay invoice |
| `GET` | `/invoices/customer/{customerId}` | Get customer invoices |

### Example: Create Customer

```json
POST /customers
{
  "idempotencyKey": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "Alice Smith",
  "email": "alice@example.com"
}
```

### Example: Create Subscription

```json
POST /subscriptions
{
  "idempotencyKey": "4fa85f64-5717-4562-b3fc-2c963f66afa6",
  "customerId": "{customerId}",
  "planName": "Pro",
  "price": 29.99,
  "currency": "USD",
  "interval": 0
}
```
`interval`: `0` = Monthly, `1` = Yearly

### Example: Pay Invoice

```json
POST /invoices/{invoiceId}/pay
{
  "idempotencyKey": "5fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

## Design Decisions

- **No anemic domain** — all business rules live on aggregates, handlers only orchestrate
- **MediatR decoupled from Domain** — `IDomainEvent` is a plain marker interface; `DomainEventNotification<T>` bridges to `INotification` in the Application layer
- **EF private constructors** — aggregates use static factory methods; EF hydrates via private parameterless constructors
- **Idempotency at command level** — `IdempotencyKey` on write commands; stored result returned on replay
- **Outbox atomicity** — domain events and outbox messages written in the same `SaveChanges` call, preventing lost events on crash
