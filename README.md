# Employee Management API

A RESTful Employee Management Web API built using **ASP.NET Core**. This project provides secure employee and user management functionality with JWT authentication, Entity Framework Core, SQL Server, Repository Pattern, and centralized exception handling.

## 🚀 Features

* User Registration and Login
* JWT-based Authentication
* Employee CRUD Operations
* Role-based authorization
* Repository Pattern
* Entity Framework Core
* SQL Server Database
* Global Exception Handling Middleware
* Standard API Response Structure
* DTO-based request/response models
* Swagger API Documentation
* Database migrations using EF Core

## 🛠️ Technologies Used

* **C#**
* **ASP.NET Core Web API**
* **Entity Framework Core**
* **SQL Server**
* **JWT Authentication**
* **LINQ**
* **Repository Pattern**
* **Swagger / OpenAPI**
* **Middleware**
* **Visual Studio**
* **Git & GitHub**

## 📁 Project Structure

```text
EmployeeManagement
│
├── Controllers
│   ├── AuthController.cs
│   └── EmployeesController.cs
│
├── Data
│   └── ApplicationDbContext.cs
│
├── DTOs
│   ├── CreateEmployeeDto.cs
│   ├── LoginDto.cs
│   └── UpdateEmployeeDto.cs
│
├── Middleware
│   └── GlobalExceptionMiddleware.cs
│
├── Migrations
│
├── Models
│   ├── ApiResponse.cs
│   ├── Employee.cs
│   └── User.cs
│
├── Repositories
│   ├── EmployeeRepository.cs
│   ├── IEmployeeRepository.cs
│   ├── IUserRepository.cs
│   └── UserRepository.cs
│
├── Services
│   ├── EmployeeService.cs
│   ├── IEmployeeService.cs
│   ├── IUserService.cs
│   └── UserService.cs
│
├── Program.cs
├── EmployeeManagement.csproj
└── appsettings.json
```

## 🔐 Authentication

The API uses **JWT (JSON Web Token)** authentication.

Users can:

1. Register an account.
2. Login using their credentials.
3. Receive a JWT token.
4. Use the token to access protected Employee APIs.

Example:

```text
Authorization: Bearer <JWT_TOKEN>
```

## 👨‍💼 Employee Operations

The API supports the following employee operations:

| Method | Endpoint              | Description        |
| ------ | --------------------- | ------------------ |
| POST   | `/api/Employees`      | Create employee    |
| GET    | `/api/Employees`      | Get all employees  |
| GET    | `/api/Employees/{id}` | Get employee by ID |
| PUT    | `/api/Employees/{id}` | Update employee    |
| DELETE | `/api/Employees/{id}` | Delete employee    |

> Endpoint names may vary depending on the controller routing configuration.

## 👤 Authentication APIs

| Method | Endpoint             | Description   |
| ------ | -------------------- | ------------- |
| POST   | `/api/Auth/register` | Register user |
| POST   | `/api/Auth/login`    | Login user    |

## 🗄️ Database

The project uses **SQL Server** with **Entity Framework Core**.

Database operations are handled using:

* `ApplicationDbContext`
* Entity Framework Core
* Code First approach
* EF Core Migrations

## ⚙️ How to Run

### 1. Clone the repository

```bash
git clone https://github.com/bhagyeshmali/EmployeeManagement.git
```

### 2. Open the project

Open:

```text
EmployeeManagement.sln
```

in Visual Studio.

### 3. Configure the database

Update the connection string in:

```text
appsettings.json
```

according to your local SQL Server configuration.

### 4. Apply migrations

Run:

```bash
Update-Database
```

from Package Manager Console.

Or:

```bash
dotnet ef database update
```

### 5. Run the application

Run the project from Visual Studio or use:

```bash
dotnet run
```

### 6. Test APIs

Open Swagger:

```text
https://localhost:<port>/swagger
```

You can also test the APIs using **Postman**.

## 🧩 Architecture

The project follows a layered approach:

```text
Controller
    ↓
Service
    ↓
Repository
    ↓
Entity Framework Core
    ↓
SQL Server
```

### Controller Layer

Handles HTTP requests and responses.

### Service Layer

Contains business logic.

### Repository Layer

Handles database-related operations.

### Data Layer

Contains Entity Framework Core `DbContext`.

### Middleware

Handles exceptions globally and returns a consistent API response.

## 📌 Future Improvements

* Refresh Token implementation
* Pagination and filtering
* Advanced role-based authorization
* Unit and integration testing
* Docker support
* CI/CD pipeline

## 👨‍💻 Author

**Bhagyesh Mali**

.NET Developer | ASP.NET Core | Web API | C# | SQL Server

---

⭐ If you find this project useful, feel free to explore the repository.
