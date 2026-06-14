# ABC Pharmacy Medicine Management System

## Overview

ABC Pharmacy Medicine Management System is a full-stack application developed to manage medicines and medicine sales.

The application provides the ability to:

* View medicines available in inventory
* Add new medicines
* Search medicines
* Record medicine sales
* Track medicine stock levels
* Highlight medicines approaching expiry
* Highlight medicines with low stock
* Persist data using JSON files on the server

The solution follows a layered architecture with clear separation of concerns between API, Application, Domain, Infrastructure, and UI layers.

---

# Functional Features

## Medicine Management

Users can:

* View all medicines
* Add new medicines
* View medicine details
* Search medicines by name
* Track expiry dates
* Track stock quantity

Medicine attributes:

| Field       | Type               |
| ----------- | ------------------ |
| Full Name   | Text               |
| Notes       | Text               |
| Expiry Date | Date               |
| Quantity    | Number             |
| Price       | Decimal (2 places) |
| Brand       | Text               |

---

## Sales Management

Users can:

* Record medicine sales
* Reduce inventory automatically after a sale
* Prevent sales exceeding available stock
* View historical sales records

---

## Inventory Indicators

### Expiry Warning

Medicines with expiry date less than 30 days from the current date are highlighted in red.

### Low Stock Warning

Medicines with quantity less than 10 are highlighted in yellow.

---

## Search Capability

The medicine list supports search functionality using AG Grid Quick Filter.

Users can quickly locate medicines by entering partial or complete medicine names.

---

# Solution Architecture

The solution follows a simplified Clean Architecture approach.

```text
Angular UI
    |
    v
ASP.NET Core Web API
    |
    v
Application Layer
    |
    v
Domain Layer
    |
    v
Infrastructure Layer
    |
    v
JSON Storage
```

---

# Projects

## ABCPharmacy.Api

Presentation layer.

Responsibilities:

* Expose REST APIs
* Accept requests
* Return HTTP responses
* Delegate business logic to Application layer

### Controllers

#### MedicinesController

Endpoints:

* GET /api/medicines
* GET /api/medicines/{id}
* POST /api/medicines

#### SalesController

Endpoints:

* GET /api/sales
* POST /api/sales

---

## ABCPharmacy.Application

Business logic layer.

Responsibilities:

* Validation
* Business rules
* Application workflows
* DTO mapping

### Services

#### MedicineService

Responsibilities:

* Validate medicine data
* Prevent duplicate medicines
* Add medicines
* Retrieve medicines

#### SaleService

Responsibilities:

* Validate sale requests
* Prevent negative sales
* Prevent stock underflow
* Update medicine inventory
* Record sales

### Business Rules

#### Medicine Rules

* Medicine name cannot be empty
* Brand cannot be empty
* Price must be greater than zero
* Price must contain at most two decimal places
* Expiry date must be in the future
* Medicine names must be unique

#### Sale Rules

* Quantity sold must be greater than zero
* Medicine must exist
* Sale quantity cannot exceed available stock

---

## ABCPharmacy.Domain

Core business entities and contracts.

### Entities

#### Medicine

Represents inventory information.

#### Sale

Represents medicine sales transactions.

### Repository Contracts

#### IMedicineRepository

Defines medicine persistence operations.

#### ISaleRepository

Defines sale persistence operations.

---

## ABCPharmacy.Infrastructure

Data access layer.

Responsibilities:

* JSON persistence
* Repository implementations
* File storage operations

### Components

#### JsonFileStorage

Generic file storage component responsible for:

* Reading JSON files
* Writing JSON files
* Serialization
* Deserialization

#### MedicineRepository

Handles medicine persistence.

#### SaleRepository

Handles sales persistence.

---

## abc-pharmacy-ui

Angular 16 Single Page Application.

Responsibilities:

* Display data
* Accept user input
* Call backend APIs
* Display validation messages

### Pages

#### Medicine List

Features:

* AG Grid integration
* Search
* Sorting
* Expiry highlighting
* Low stock highlighting

#### Add Medicine

Features:

* Reactive forms
* Client-side validation
* API integration

#### Record Sale

Features:

* Medicine selection
* Quantity entry
* API integration

---

# Technology Stack

## Backend

* .NET 10
* ASP.NET Core Web API
* C#
* Dependency Injection

## Frontend

* Angular 16
* TypeScript
* AG Grid Community Edition
* Reactive Forms

## Testing

* NUnit
* Moq
* FluentAssertions

## Storage

* JSON Files

---

# Design Decisions

## Why Layered Architecture?

The architecture separates:

* API concerns
* Business logic
* Domain model
* Data access

This improves:

* Maintainability
* Testability
* Extensibility

---

## Why Repository Pattern?

Repository abstractions allow storage implementation changes without affecting business logic.

Example:

Current implementation:

```text
JSON Files
```

Future implementation:

```text
SQL Server
PostgreSQL
MongoDB
```

Application layer changes would not be required.

---

## Why Service Layer?

Business rules belong in services rather than controllers.

Controllers remain lightweight and focused on HTTP concerns.

---

## Why JSON Storage?

The assessment requirements specified server-side JSON storage.

JSON files provide a lightweight persistence mechanism without requiring a database.

---

## Why AG Grid?

AG Grid provides:

* Sorting
* Filtering
* Quick search
* Responsive tabular display

with minimal implementation effort.

---

# API Endpoints

## Medicines

### Get All Medicines

```http
GET /api/medicines
```

### Get Medicine By Id

```http
GET /api/medicines/{id}
```

### Create Medicine

```http
POST /api/medicines
```

Example request:

```json
{
  "fullName": "Paracetamol",
  "notes": "Pain relief medicine",
  "expiryDate": "2027-12-31",
  "quantity": 100,
  "price": 12.50,
  "brand": "ABC Pharma"
}
```

---

## Sales

### Get All Sales

```http
GET /api/sales
```

### Record Sale

```http
POST /api/sales
```

Example request:

```json
{
  "medicineId": "GUID",
  "quantitySold": 5
}
```

---

# Running the Application

## Prerequisites

Install:

* .NET SDK 10
* Node.js
* Angular CLI

---

## Run Backend

Navigate to:

```bash
cd ABCPharmacy.Api
```

Run:

```bash
dotnet run
```

API starts on the configured ASP.NET Core ports.

---

## Run Frontend

Navigate to:

```bash
cd abc-pharmacy-ui
```

Install packages:

```bash
npm install
```

Run:

```bash
ng serve
```

Application:

```text
http://localhost:4200
```

---

# Running Tests

## Execute All Tests

From solution root:

```bash
dotnet test
```

---

## Test Projects

### ABCPharmacy.Application.Tests

Covers:

* MedicineService
* SaleService

### ABCPharmacy.Infrastructure.Tests

Covers:

* JsonFileStorage
* MedicineRepository
* SaleRepository

### ABCPharmacy.Api.Tests

Covers:

* MedicinesController
* SalesController

---

# Future Enhancements

Potential future improvements include:

* SQL Server persistence
* Authentication and Authorization
* Pagination
* Structured logging
* Audit trail
* Swagger enhancements
* Docker support
* CI/CD pipelines
* Integration testing
* Role-based access control

---

# Assumptions

* Medicine names are unique.
* Expiry dates must be future dates.
* Stock quantity cannot become negative.
* Sales reduce inventory immediately.
* JSON files are the source of truth for persistence.
* Single-user development environment was assumed for the assessment.
