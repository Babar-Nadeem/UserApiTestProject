# User Management System

A complete user management solution built with ASP.NET Core 8.0, featuring a RESTful API backend and a web-based frontend that work together to provide comprehensive user operations.

## Project Overview

This project demonstrates a clean architecture approach to building modern web applications using Microsoft's latest technologies. It consists of two main components that communicate seamlessly to deliver a full-stack user management experience.

## Architecture

The solution follows a **Client-Server Architecture** with clear separation of concerns:

### Backend API (UserApi)
- **RESTful Web API** built with ASP.NET Core 8.0
- Implements **Clean Architecture** principles with distinct layers:
  - **Domain Layer**: Contains core business entities
  - **Infrastructure Layer**: Handles data access and external concerns
  - **Service Layer**: Contains business logic and application services
  - **Controllers**: Handle HTTP requests and responses

### Frontend MVC App (UserMvcApp)
- **ASP.NET Core MVC** application providing user interface
- Consumes the backend API through HTTP client services
- Implements **Model-View-Controller** pattern for clean UI separation

## Technology Stack

### Backend Technologies
- **ASP.NET Core 8.0** - Modern web framework for building APIs
- **Entity Framework Core 9.0.8** - Object-relational mapping (ORM)
- **SQL Server** - Relational database management system
- **Swagger/OpenAPI** - API documentation and testing
- **System.Linq.Dynamic.Core** - Dynamic LINQ queries for flexible filtering

### Frontend Technologies
- **ASP.NET Core MVC 8.0** - Web application framework
- **HttpClient** - HTTP communication with the API
- **Razor Views** - Server-side rendering of HTML
- **Bootstrap** (implied) - Responsive UI components

### Development Tools
- **.NET 8.0** - Latest version of the .NET platform
- **Entity Framework Migrations** - Database schema management
- **Dependency Injection** - Built-in IoC container

## Communication Flow

The two applications communicate through a well-defined HTTP-based interface:

### API Layer (Port: 7202)
1. **UserApi** exposes RESTful endpoints for user operations
2. Implements standard HTTP methods (GET, POST, PUT, DELETE)
3. Returns JSON responses with appropriate HTTP status codes
4. Supports pagination for large datasets
5. Provides Swagger documentation for API exploration

### Client Layer
1. **UserMvcApp** consumes the API through `HttpClient`
2. **UserApiService** abstracts API communication
3. Maps API responses to view models for presentation

### Data Flow Example
```
User Request → MVC Controller → UserApiService → HTTP Request → API Controller → UserService → UserRepository → Database
```

## Key Features

### User Management Operations
- **Create User**: Add new users to the system
- **Read Users**: Retrieve user information with pagination
- **Update User**: Modify existing user details
- **Delete User**: Remove users from the system

### Features
- **Pagination**: Efficient handling of large user datasets
- **Async Operations**: Non-blocking I/O for better performance
- **Clean Architecture**: Maintainable and testable codebase

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/users` | Get paginated list of users |
| GET | `/api/users/{id}` | Get user by ID |
| POST | `/api/users` | Create new user |
| PUT | `/api/users/{id}` | Update existing user |
| DELETE | `/api/users/{id}` | Delete user |




