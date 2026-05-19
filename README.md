# Bank Statement API

A production-ready ASP.NET Core Web API for generating bank account statements with JWT Authentication, PostgreSQL, Repository Pattern, Service Layer, Unit Testing, Exception Middleware, Logging, and Swagger Documentation.

---

## Features

- ASP.NET Core Web API (.NET 10)
- PostgreSQL Database
- Entity Framework Core
- JWT Authentication
- Swagger API Documentation
- Repository Pattern
- Service Layer Architecture
- Global Exception Handling Middleware
- Serilog Logging
- xUnit Unit Testing
- Pagination Support
- Transaction Filtering by Date Range

---

## Tech Stack

- .NET 10
- ASP.NET Core Web API
- PostgreSQL
- Entity Framework Core
- JWT Bearer Authentication
- Swagger / OpenAPI
- Serilog
- xUnit
- Moq
- FluentAssertions

---


## Load Testing (k6)

k6 was used to validate API performance and SLA.

### Test Configuration
- Concurrent Users (VUs): 50
- Duration: 30 seconds
- Authentication: JWT Token
- Endpoint Tested:
  - POST /api/v1/auth/login
  - GET /api/v1/statements/{accountId}

### Test Results
- Total Requests: 1776
- Failed Requests: 0%
- Average Response Time: 358ms
- 95th Percentile Response Time: 977ms

### SLA Validation
- 99% API availability achieved
- Response time under 1 second for 95% requests

## Project Structure

```text
BankStatementAPI
│
├── Controllers
│   ├── AuthController.cs
│   └── StatementsController.cs
│
├── Data
│   └── ApplicationDbContext.cs
│
├── DTOs
│
├── Middleware
│   └── ExceptionHandlingMiddleware.cs
│
├── Models
│   └── Transaction.cs
│
├── Repositories
│   ├── IStatementRepository.cs
│   └── StatementRepository.cs
│
├── Services
│   ├── IStatementService.cs
│   └── StatementService.cs
│
├── appsettings.json
├── Program.cs
└── README.md