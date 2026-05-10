# Part I: Code Review & SOLID Principles

This document details the architectural flaws and SOLID design principle violations identified in the initial codebase. It also outlines the refactoring steps and technical decisions applied to resolve these issues, ensuring a scalable, testable, and maintainable application.

## General Observation: Naming Conventions & Clean Code
**Problem:** The names of the core entity (`Item`) and its associated classes (`ItemController`, `ItemRepository`) were overly generic and failed to reflect the application's actual business domain (a `GradeBook`). This violates Clean Code principles regarding meaningful and domain-specific nomenclature.
**Applied Fix:** A project-wide renaming was executed to accurately reflect the Domain Model, improving readability and developer intent:
* `Item` -> `Grade`
* `ItemController` -> `GradeController`
* `IItemReader` -> `IGradeReader`
* `ItemRepository` -> `GradeRepository`

---

## SOLID Principle Violations

### 1. Single Responsibility Principle (SRP) Violation - Business Logic Leakage
* **Violated Principle:** Single Responsibility Principle (SRP)
* **Code Location:** `Controllers/ItemController.cs` (now `GradeController.cs`), inside the `GetAll()` method.
* **Reason for Violation:** The controller method was actively computing business statistics (`totalCount`, `averageValue`) and manipulating data collections directly. A Controller should strictly act as an orchestrator: receiving HTTP requests, validating inputs, delegating work to the underlying layers, and returning the appropriate HTTP response. Embedding business or calculation logic inside the controller creates tightly coupled code that is hard to test and reuse.
* **Applied Fix:** I extracted the calculation and data manipulation logic from the Controller. This functionality is now delegated to a dedicated Service Layer (implemented in Part III), ensuring the controller remains lightweight and focused solely on HTTP concerns.

### 2. Single Responsibility (SRP) and Open/Closed (OCP) Violation - Tightly Coupled Logging
* **Violated Principles:** Single Responsibility Principle (SRP) and Open/Closed Principle (OCP)
* **Code Location:** `Controllers/ItemController.cs`, inside both `GetAll()` and `GetById()` methods.
* **Reason for Violation:** The use of `Console.WriteLine()` tightly couples the Controller directly to the system console. If the application's logging requirements change (e.g., needing to log to a file, a database, or an external provider like Application Insights), the Controller class itself would have to be modified. This breaks OCP (the class should be open for extension but closed for modification) and SRP (the controller shouldn't manage logging infrastructure).
* **Applied Fix:** I injected the standard `ILogger<GradeController>` interface via the constructor. This abstracts the logging mechanism, relying on the built-in .NET logging framework, making the code flexible and configurable without modifying the business logic.

### 3. Dependency Inversion Principle (DIP) Violation - Missing DI Configuration
* **Violated Principle:** Dependency Inversion Principle (DIP) / Application Configuration Failure
* **Code Location:** `Program.cs`.
* **Reason for Violation:** Although the Controller correctly depended on an abstraction (`IItemReader`, now `IGradeReader`), the concrete implementation (`ItemRepository`) was never registered within the built-in Dependency Injection (DI) container. At runtime, the ASP.NET Core framework would throw an `InvalidOperationException` because it did not know how to resolve the dependency when instantiating the Controller.
* **Applied Fix:** Registered the service in the `Program.cs` file using `builder.Services.AddScoped<IGradeReader, GradeRepository>();`. *(Note: In Part IV, this was further upgraded to `builder.Services.AddHttpClient` to properly manage the HttpClient lifecycle).*

### 4. Open/Closed Principle (OCP) Violation - Anonymous Object Responses
* **Violated Principle:** Open/Closed Principle (OCP)
* **Code Location:** `Controllers/ItemController.cs`, inside the `GetAll()` method.
* **Reason for Violation:** Returning an anonymous object containing `Data` and `Statistics` makes the API response rigid and untyped. If we wanted to extend the response with new metrics in the future, the method's core implementation would have to be directly modified.
* **Applied Fix:** The response was simplified to return the list of items directly. For a fully scalable application, this sets the stage for introducing a dedicated Data Transfer Object (DTO) managed by the Service Layer, ensuring the endpoint remains easily extensible.

### 5. Dependency Inversion Principle (DIP) Violation - Hardcoded System Time
* **Violated Principle:** Dependency Inversion Principle (DIP)
* **Code Location:** `Controllers/ItemController.cs`, multiple usages of `DateTime.UtcNow`.
* **Reason for Violation:** Directly calling `DateTime.UtcNow` tightly couples the application to the operating system's hardware clock. This makes deterministic Unit Testing virtually impossible, as you cannot mock or "freeze" the time to verify time-sensitive logic. It violates the principle of depending on abstractions rather than concretions.
* **Applied Fix:** The manual time logging was delegated to the `ILogger` framework, which automatically attaches timestamps behind the scenes. If time-dependent business logic were required in the future, the modern .NET approach would be to inject the `TimeProvider` abstraction.

---

## Bonus Implementations (Beyond Core Requirements)
* **Swagger UI Integration:** Added and configured `Swashbuckle.AspNetCore` to generate automated API documentation. This provides a user-friendly interface (`/swagger`) to quickly test the endpoints and verify the filtering logic implemented in Part III without needing external tools.
* **Dynamic JSON Parsing:** Instead of relying on rigid deserialization, the `GradeRepository` uses `JsonDocument` to dynamically inspect the downloaded payload and extract the array data, making the application resilient to external API structure changes.