# 🚀 Enterprise E-commerce API

A high-performance, enterprise-grade backend solution for a modern e-commerce platform, built with .NET 8, Onion Architecture, and a suite of best-in-class technologies. This project is a demonstration of clean code principles, robust software architecture, and advanced backend engineering concepts.

<p align="center">
  <img src="https://img.shields.io/badge/.NET-8-blueviolet?style=for-the-badge&logo=.net" alt=".NET 8 Badge"/>
  <img src="https://img.shields.io/badge/C%23-12-green?style=for-the-badge&logo=c-sharp" alt="C# 12 Badge"/>
  <img src="https://img.shields.io/badge/Architecture-Clean%20Onion-red?style=for-the-badge" alt="Architecture Badge"/>
  <img src="https://img.shields.io/badge/Status-Maintained-brightgreen?style=for-the-badge" alt="Status Badge"/>
</p>

---

##  filozofia architektoniczna (Architectural Philosophy)

This project was built with a clear set of guiding principles to ensure it is **scalable, maintainable, and testable**.

* **SOLID Principles:** Every component is designed with the five SOLID principles in mind, leading to a decoupled and robust codebase.
* **Clean Architecture (Onion):** Strict adherence to the Onion Architecture ensures separation of concerns and protects the core business logic from external changes.
* **Don't Repeat Yourself (DRY):** Reusable components and logic are abstracted to avoid code duplication.
* **High Performance:** Caching strategies, optimized data querying, and asynchronous programming are utilized to deliver a fast and responsive API.

---

## ✨ Feature Deep Dive

This API provides a comprehensive set of features required for a modern e-commerce platform.

### 🛍️ Core E-commerce Engine

* **Advanced Product Catalog:** Full support for complex filtering by brand/type, dynamic searching, sorting, and efficient pagination.
* **Shopping Cart Management:** Persistent user baskets with functionality to add, update, and remove items.
* **Wishlist System:** Allows users to save products for future purchase.
* **Dynamic Coupon System:** An API to create and validate discount codes that apply to the shopping cart.
* **Complete Order Processing Workflow:** A multi-step process for order creation, delivery method selection, and payment intent generation.
* **Product Reviews & Ratings:** Enables user-generated content to drive engagement.

### 🔐 Security & Identity

* **JWT-Based Authentication:** Secure, stateless authentication using JSON Web Tokens. Includes token generation, validation, and refresh mechanisms.
* **Comprehensive User Management:** Endpoints for registration, email verification, and address management.
* **Password Management:** Secure password hashing and a complete forgot/reset password flow.

### 📈 Business Intelligence & Admin Panel

* **Powerful BI Dashboard API:** A suite of aggregated endpoints designed to provide critical business insights:
    * `/Dashboard/summary`: Get a top-level overview of sales and user activity.
    * `/Dashboard/monthly-sales`: Track revenue trends over time.
    * `/Dashboard/top-products`: Identify best-selling items.
    * `/Dashboard/low-stock`: Proactively manage inventory.
* **Role-Based Access Control (RBAC):** Granular permission system. The API allows admins to assign roles (`Admin`, `User`) to control access to protected resources.

### 💳 Payments & Integrations

* **Stripe Payment Gateway:** Secure and reliable payment processing fully integrated with the order workflow, handling payment intents and webhooks.

---

## 🏛️ Architectural Deep Dive

### The Onion Architecture

The solution is structured following the principles of **Onion Architecture** to achieve a highly decoupled and testable system. Dependencies flow inwards, protecting the core business logic.

```mermaid
graph TD
    A[API Layer] --> B(Application Layer);
    C[Infrastructure Layer] --> B;
    B --> D{Domain/Core Layer};

    subgraph Outer Layers
      A
      C
    end

    subgraph Core
      D
    end

    style A fill:#f9f,stroke:#333,stroke-width:2px
    style C fill:#ccf,stroke:#333,stroke-width:2px
    style B fill:#9cf,stroke:#333,stroke-width:2px
    style D fill:#cf9,stroke:#333,stroke-width:4px
```

* **Core/Domain Layer (Center):** Contains domain entities, aggregates, and core business interfaces. It has **zero dependencies** on any other layer.
* **Application Layer:** Contains application-specific business logic, services, and feature handlers (CQRS). It orchestrates the domain layer to perform tasks.
* **Infrastructure Layer:** Implements interfaces defined in the Core layer. It handles all external concerns like database access (EF Core), caching (Redis), and payment gateways (Stripe).
* **API/Presentation Layer:** The entry point to the system. It contains the ASP.NET Core controllers, DTOs, middleware, and service configurations.

### Key Design Patterns

* **Generic Repository & Unit of Work:** This pattern abstracts the data access logic, making it easy to switch data sources and mock for testing. The Unit of Work pattern ensures that all database operations within a single business transaction are either all committed or all rolled back, ensuring data integrity.
* **Specification Pattern:** Instead of bloating repositories with endless query methods (`GetProductsByBrand`, `GetProductsWithTypeAndSortByName`), the Specification Pattern is used to encapsulate query logic into its own classes. This makes complex queries **reusable, chainable, and testable in isolation**.
* **CQRS (Command Query Responsibility Segregation) Principles:** The application layer is organized by separating Commands (actions that change state, e.g., `CreateOrderCommand`) from Queries (requests for data, e.g., `GetProductsQuery`). This separation leads to a more organized and scalable architecture, allowing for different optimization strategies for read and write operations.
* **API Result Wrapper:** All API endpoints return a consistent JSON structure, which simplifies client-side handling of success, error, and validation responses.

---

## 🛠️ Technology Stack & Justification

| Technology          | Usage                        | **Reason for Choice** |
| ------------------- | ---------------------------- | ----------------------------------------------------------------------------------------------------------------- |
| **.NET 8** | Core Framework               | High-performance, long-term support (LTS), and modern C# features for building robust and fast applications.         |
| **ASP.NET Core** | Web API Framework            | A lightweight, cross-platform framework optimized for building modern APIs and microservices.                     |
| **Entity Framework Core** | ORM               | Powerful and flexible Object-Relational Mapper that simplifies data access and supports Code-First migrations. |
| **Redis** | Distributed Caching          | In-memory data store used to dramatically reduce database load and decrease API latency for frequently accessed data. |
| **Stripe** | Payment Gateway              | Industry-leading, developer-friendly API for secure and reliable payment processing.                              |
| **JWT** | Authentication               | A standard, stateless, and secure method for authenticating users in a modern client-server architecture.       |
| **Swagger (Swashbuckle)** | API Documentation | Auto-generates interactive, professional API documentation, making the API easy to explore and consume.             |
| **AutoMapper** | Object-to-Object Mapping     | Simplifies the mapping between domain entities and Data Transfer Objects (DTOs), reducing boilerplate code.        |
| **SQL Server / PostgreSQL** | Database              | A robust, production-ready relational database. EF Core's provider model allows for easy switching.                 |

---

## 🚀 Getting Started

Follow these instructions to get the project up and running on your local machine.

### Prerequisites

* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* A SQL Server instance (or other compatible DB).
* A Redis instance.
* An IDE like Visual Studio 2022 or VS Code.

### 1. Clone the Repository

```bash
git clone [https://github.com/your-username/your-repo-name.git](https://github.com/your-username/your-repo-name.git)
cd your-repo-name
```

### 2. Configure Your Environment

This project uses `appsettings.json` for configuration. For sensitive data, it's configured to use .NET's User Secrets.

1.  **Initialize User Secrets:** In the `API` project directory, run:
    ```bash
    dotnet user-secrets init
    ```
2.  **Set Your Secrets:**
    ```bash
    # Database Connection
    dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Your_Database_Connection_String"

    # Redis Connection
    dotnet user-secrets set "Redis:ConnectionString" "localhost:6379"

    # Stripe API Keys
    dotnet user-secrets set "Stripe:PublishableKey" "pk_test_YOUR_KEY"
    dotnet user-secrets set "Stripe:SecretKey" "sk_test_YOUR_KEY"

    # JWT Configuration
    dotnet user-secrets set "JWT:Key" "ThisIsASuperSecretKeyThatIsLongEnough"
    dotnet user-secrets set "JWT:Issuer" "[https://yourapi.com](https://yourapi.com)"
    ```

### 3. Setup the Database

The project uses EF Core Code-First migrations to manage the database schema.

```bash
# Navigate to the Infrastructure project folder if your DbContext is there,
# or run from the root with the --project flag.
cd Infrastructure
dotnet ef database update
```

### 4. Run the Application

```bash
# Navigate to the API project folder
cd ../API
dotnet run
```

The API will now be running on `https://localhost:5001` (or a similar port).

---

## 📚 API Documentation

The API is fully documented using OpenAPI (Swagger). Once the application is running, you can access the interactive Swagger UI at:

### **[https://localhost:5001/swagger](https://localhost:5001/swagger)**

Here you can view all available endpoints, see their request/response models, and execute requests directly from your browser.

---

## 📂 Project Structure

The solution is organized into distinct projects, each representing a layer in the Onion Architecture.

```
/solution-root
├── 📁 Core/                  # Domain entities, specifications, and core interfaces
│   ├── Entities/
│   ├── Interfaces/
│   └── Specifications/
├── 📁 Infrastructure/         # Data access, external services (Redis, Stripe)
│   ├── Data/
│   ├── Identity/
│   └── Services/
├── 📁 Application/           # Application logic, CQRS handlers, DTOs
│   ├── Features/
│   ├── DTOs/
│   └── Mappers/
└── 📁 API/                    # ASP.NET Core project, controllers, middleware
    ├── Controllers/
    ├── DTOs/
    ├── Errors/
    ├── Extensions/
    └── Middleware/
```

---

## 📄 License

This project is licensed under the MIT License. See the `LICENSE` file for more details.
