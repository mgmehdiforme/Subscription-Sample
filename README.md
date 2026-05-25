# JourneyMentor Subscription Service

This is a sample subscription management service built with .NET, following Clean Architecture principles.

## Features

*   **Customer Management:** Create and retrieve customer information.
*   **Subscription Management:** Create and cancel subscriptions for customers.
*   **Invoice Generation:** Automatically generates invoices for active subscriptions.
*   **Payments:** Process invoice payments.
*   **Background Processing:** Uses background services for tasks like processing domain events (Outbox pattern) and handling billing cycles.

## Architecture

The project is structured using **Clean Architecture**, which separates concerns and makes the system more maintainable and testable.

*   **`Core` Layer:** Contains the domain models, application logic (CQRS commands/queries), and interfaces.
    *   `JourneyMentor.Core.Domain`: Contains the domain entities, aggregates, and domain events.
    *   `JourneyMentor.Core.Application`: Implements the application logic using MediatR for a CQRS pattern. It contains command and query handlers, validation, and application-level services.
*   **`Infrastructure` Layer:** Contains the implementation of the interfaces defined in the Core layer.
    *   `JourneyMentor.Infrastructure.Persistence`: Implements data access using Entity Framework Core.
*   **`Presentation` Layer:** The entry point to the application.
    *   `JourneyMentor.Presentation.WebAPI`: An ASP.NET Core Web API that exposes the application's functionality via a RESTful interface.

### Key Concepts Used

*   **Domain-Driven Design (DDD):** The solution uses DDD concepts like Aggregates (`Customer`, `Subscription`, `Invoice`) to encapsulate business logic.
*   **Command Query Responsibility Segregation (CQRS):** MediatR is used to separate commands (write operations) from queries (read operations).
*   **Outbox Pattern:** Ensures reliable message delivery for domain events. A background service (`OutboxProcessorBackgroundService`) processes messages from an outbox table and dispatches them.
*   **Idempotency:** The system handles duplicate requests for critical operations like payments and cancellations by using an idempotency key.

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

The application uses an **in-memory database** for simplicity. The data will be lost when the application is stopped.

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
