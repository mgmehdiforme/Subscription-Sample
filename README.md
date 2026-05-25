# Senior C# Challenge: Subscription Billing System

This repository contains the solution for the Senior C# Challenge, which involves building a Subscription Billing System using Domain-Driven Design (DDD), Clean Architecture, and CQRS.

## Core Requirements Checklist

This checklist outlines the requirements from the challenge and their implementation status in this project.

### Domain (DDD)
- [x] Model Customer, Subscription, Invoice as Aggregates
- [x] Use Entities, Value Objects, enforce invariants

### Business Rules
- [x] Activating a subscription generates first invoice
- [x] Each billing cycle generates new invoice
- [x] Paying invoice marks it as Paid
- [x] Canceling subscription stops future invoices (history remains)
- [x] Invoice cannot be paid twice

### Architecture
- [x] Clean Architecture (strict boundaries)
- [x] CQRS (Commands & Queries separation)
- [x] No anemic domain model

### Domain Events
- [x] `SubscriptionActivated`
- [x] `InvoiceGenerated`
- [x] `PaymentReceived`

### API (Minimal)
- [x] Create Customer
- [x] Create / Cancel Subscription
- [x] Pay Invoice
- [x] Get Invoices

### Persistence
- [x] EF Core (InMemory is OK)
- [x] Respect aggregate boundaries

### Testing
- [x] Unit tests for domain logic

### Bonus Features
- [x] Background job for billing cycle
- [x] Outbox pattern
- [x] Idempotent commands

## Design Decisions

The solution is designed following modern software architecture best practices to ensure it is maintainable, scalable, and testable.

*   **Clean Architecture:** The project is structured into `Core`, `Infrastructure`, and `Presentation` layers to enforce a clear separation of concerns.
    *   **`Core`:** Contains all business logic, including domain models, application services (commands/queries), and interfaces. It has no dependencies on external frameworks.
    *   **`Infrastructure`:** Implements the interfaces defined in `Core` for concerns like data access and external services.
    *   **`Presentation`:** Exposes the application to the outside world, in this case, as a RESTful API.

*   **Domain-Driven Design (DDD):** The core of the application is the rich domain model. Aggregates (`Customer`, `Subscription`, `Invoice`) encapsulate business rules and invariants, ensuring the domain logic is robust and consistent. This avoids an anemic domain model where logic is scattered in service classes.

*   **Command Query Responsibility Segregation (CQRS):** The `MediatR` library is used to implement CQRS. This separates read operations (Queries) from write operations (Commands), allowing for independent optimization and scaling of each.

*   **Asynchronous Communication with Domain Events:** Domain events are used to communicate between different parts of the domain in a loosely coupled way. For example, when a subscription is activated, a `SubscriptionActivatedEvent` is raised.

*   **Outbox Pattern for Reliable Messaging:** To ensure that domain events are processed reliably (even if the application restarts), the Outbox pattern is implemented. Events are first saved to an `OutboxMessage` table in the same transaction as the business operation. A background service then reads these messages and dispatches them to the appropriate handlers.

*   **Idempotency for Safe Retries:** Critical operations like paying an invoice or canceling a subscription are made idempotent by using an idempotency key provided by the client. A custom MediatR pipeline behavior (`IdempotencyBehavior`) checks for duplicate requests and prevents the same operation from being processed twice.

## Getting Started

### Prerequisites

*   [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later.

### Running the Application

1.  Clone the repository.
2.  Navigate to the `src/Presentation/JourneyMentor.Presentation.WebAPI` directory.
3.  Run the application using the following command:
    ```bash
    dotnet run
    ```
4.  The API will be available at `http://localhost:5059` and `https://localhost:7012`.
5.  You can explore the API using Swagger at `http://localhost:5059/swagger`.

## Database

The application uses an **in-memory database** for simplicity, as allowed by the requirements. The data will be lost when the application is stopped.

## API Endpoints

### Customers

*   **`POST /api/customers`**: Create a new customer.
    *   **Body:** `{ "email": "user@example.com", "name": "Test User" }`
*   **`GET /api/customers/{id}`**: Get a customer by their ID.

### Subscriptions

*   **`POST /api/subscriptions`**: Create a new subscription.
    *   **Body:** `{ "customerId": "...", "plan": "Monthly" }`
*   **`DELETE /api/subscriptions/{id}`**: Cancel a subscription.
    *   **Body:** (Idempotency Key) `"..."`

### Invoices

*   **`GET /api/invoices?customerId={customerId}`**: Get all invoices for a customer.
*   **`POST /api/invoices/{id}/pay`**: Pay an invoice.
    *   **Body:** (Idempotency Key) `"..."`
