# Project Overview

This file contains the basic details of the project structure.

## Solution Structure

The solution is based on the principles of Clean Architecture, Domain-Driven Design (DDD), and Command Query Responsibility Segregation (CQRS).

-   `JourneyMentor.sln`: The solution file.

### Projects

-   **`src/Core/JourneyMentor.Core.Domain`**: Contains the domain models, entities, value objects, aggregates, and domain events. This is the core of the application.
-   **`src/Core/JourneyMentor.Core.Application`**: Contains the application logic, including commands, queries, and services. It orchestrates the domain models to perform business operations.
-   **`src/Infrastructure/JourneyMentor.Infrastructure.Persistence`**: Implements the data persistence logic, using Entity Framework Core.
-   **`src/Presentation/JourneyMentor.Presentation.WebAPI`**: The entry point of the application, an ASP.NET Core Web API that exposes the application's features through a RESTful API.
-   **`tests/JourneyMentor.Core.Domain.UnitTests`**: Contains unit tests for the domain logic.

### Dependencies

-   `Application` -> `Domain`
-   `Infrastructure` -> `Application`
-   `WebAPI` -> `Infrastructure`, `Application`
-   `UnitTests` -> `Domain`
