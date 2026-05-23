# Project Specification: Subscription Billing System

This document outlines the core requirements and architectural guidelines for building a Subscription Billing System, based on the provided PDF.

## 1. Scenario

Build a **Subscription Billing System**.

## 2. Core Requirements

### 2.1. Domain (DDD)
-   Model **Customer**, **Subscription**, and **Invoice** as Aggregates.
-   Utilize Entities and Value Objects.
-   Enforce invariants within the domain models.

### 2.2. Business Rules
-   Activating a subscription generates the first invoice.
-   Each billing cycle generates a new invoice.
-   Paying an invoice marks it as `Paid`.
-   Canceling a subscription stops future invoice generation (history of past invoices remains).
-   An invoice cannot be paid twice.

### 2.3. Summary of Business Logic

The system manages customer subscriptions and their associated billing. When a customer activates a subscription, the very first invoice is immediately generated. Subsequently, for each billing cycle, a new invoice is automatically created. Customers can then pay these invoices, which updates the invoice's status to `Paid`. A crucial invariant is that an invoice, once paid, cannot be paid again. If a customer decides to cancel their subscription, no new invoices will be generated for future billing cycles, but all previously generated invoices remain in the system, preserving the billing history.

### 2.4. Architecture
-   **Clean Architecture** (strict boundaries between layers).
-   **CQRS** (Commands & Queries separation).
-   No anemic domain model.

### 2.4. Domain Events (Required)
-   `SubscriptionActivated`
-   `InvoiceGenerated`
-   `PaymentReceived`

### 2.5. API (Minimal)
-   Create Customer
-   Create / Cancel Subscription
-   Pay Invoice
-   Get Invoices

### 2.6. Persistence
-   EF Core (In-Memory is acceptable for this challenge).
-   Respect aggregate boundaries (e.g., only Customer aggregate manages Customer state).

### 2.7. Testing
-   Unit tests for domain logic.

## 3. Bonus Features

-   **Background Job** for billing cycle (e.g., generate new invoices periodically).
-   **Outbox Pattern** (for reliable domain event publishing).
-   **Idempotent Commands** (ensure commands can be re-run without unintended side effects).
