# Retail Pricing Platform

A RESTful API built with **ASP.NET Core, Entity Framework Core, and SQL Server** to manage product pricing across multiple retail stores.

> **Status:** V1 Development in Progress 🚧

## 🎯 Overview

Retail Pricing Platform provides centralized management of products, stores, and store-specific prices.

The system maintains an audit trail of price changes and uses optimistic concurrency to prevent conflicting updates.

## 🛠️ Tech Stack

- **Backend:** ASP.NET Core Web API, C#
- **Database:** SQL Server 2022, Docker
- **ORM:** Entity Framework Core
- **Database Versioning:** EF Core Migrations
- **Architecture:** Simplified Layered Architecture
- **API Documentation:** OpenAPI

## 🏗️ Architecture

The solution consists of four projects:

| Layer | Responsibility |
|---|---|
| Domain | Business entities and rules |
| Application | DTOs and service interfaces |
| Infrastructure | EF Core, database access, service implementations |
| API | Controllers, dependency injection, exception handling |

EF Core's `DbContext` is used directly in infrastructure services without additional repository abstractions.

## ✅ Implemented Features

- Product and Store Management APIs
- Store-specific product pricing
- Initial price assignment and price updates
- Automatic price history tracking
- Duplicate SKU, StoreCode, and StorePrice prevention
- Active Product and Store validation
- Optimistic concurrency using SQL Server `RowVersion`
- Global exception handling with `ProblemDetails`

### Key Business Rules

- Each store-product combination has one current price.
- Prices must be greater than zero.
- Initial assignments and actual price changes generate history.
- Unchanged prices do not generate history.
- Price and history changes are persisted atomically.
- Stale price updates are rejected using concurrency tokens.

## 📡 API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/products` | Create product |
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get product |
| POST | `/api/stores` | Create store |
| GET | `/api/stores` | Get all stores |
| GET | `/api/stores/{id}` | Get store |
| POST | `/api/store-prices` | Create price |
| PUT | `/api/store-prices` | Update price |
| GET | `/api/store-prices` | Get all prices |
| GET | `/api/store-prices/{id}` | Get price |
| GET | `/api/price-histories/store/{storeCode}/product/{sku}` | Get price history |

> Verify endpoint paths against the final controller routes.

## 🚀 Local Setup

**Prerequisites:** .NET SDK, Docker, SQL Server 2022.

1. Clone the repository.
2. Start the SQL Server Docker container.
3. Configure the `RetailPricingDb` connection string using .NET User Secrets.
4. Apply EF Core migrations using Visual Studio's Package Manager Console:

   ```powershell
   Update-Database -Project RetailPricing.Infrastructure -StartupProject RetailPricing.Api
   ```

5. Run the API from Visual Studio.

## 📋 Roadmap

### Remaining V1

- [ ] Product and Store activation/deactivation
- [ ] Improve HTTP error responses
- [ ] Authentication and authorization
- [ ] Complete integration testing

### Proposed V2

- Price approval workflows
- Scheduled and bulk price updates
- Pricing analytics
- Promotions and discounts
- Advanced role-based access control

---

**Project Status:** Actively developing V1.