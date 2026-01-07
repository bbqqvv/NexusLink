# NexusLink

**NexusLink** is a high-performance, scalable URL shortening API built with **.NET 8**.
It demonstrates advanced backend patterns including **Clean Architecture**, **CQRS**, and **Distributed Caching** to handle high-concurrency traffic with sub-millisecond response times.

## 🚀 Key Features
*   **High Performance Redirects**: Optimized read path using **Redis** caching strategy.
*   **Robust Architecture**: Built on **Clean Architecture** principles ensuring separation of concerns.
*   **CQRS Pattern**: Implementation using **MediatR** to decouple Read and Write operations.
*   **Secure API**: Fully documented RESTful endpoints with **Swagger/OpenAPI**.
*   **Resilience**: Global exception handling and validation pipelines using **FluentValidation**.

## 🛠 Tech Stack
*   **Core**: .NET 8, C# 12
*   **Architecture**: Domain-Driven Design (DDD), Clean Architecture
*   **Data**: SQL Server (EF Core), Redis (StackExchange.Redis)
*   **Testing**: xUnit, FluentAssertions
*   **Tools**: Docker, Swagger UI

## 📦 Getting Started

### Prerequisites
*   Docker Desktop
*   .NET 8 SDK

### Run with Docker (Recommended)
```bash
docker-compose up -d
```
The API will be available at `http://localhost:5000/swagger`.

### Run Locally
```bash
dotnet restore
dotnet run --project src/NexusLink.Presentation
```

## 📝 License
This project is licensed under the MIT License.
