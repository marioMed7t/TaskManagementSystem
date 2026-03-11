# Task Management System API

A RESTful Web API built with ASP.NET Core for managing tasks with authentication and authorization.

This project demonstrates backend development concepts such as authentication with JWT, repository pattern, pagination, filtering, and global exception handling.

---

## 🚀 Technologies Used

* ASP.NET Core Web API
* Entity Framework Core
* ASP.NET Identity
* JWT Authentication
* Repository Pattern
* Pagination
* Filtering
* Global Exception Handling

---

## 🔐 Authentication

Authentication is implemented using **JWT (JSON Web Token)**.

Users can:

* Register a new account
* Login to receive a JWT token
* Access protected endpoints using the token

ASP.NET Identity is used for managing users.

---

## 👤 User Features

* User Registration
* Login with JWT Authentication
* Forgot Password
* Reset Password using email verification code

---

## 📋 Task Management

Each authenticated user can manage their own tasks.

Available operations:

* Create Task
* Get All Tasks
* Get Task By Id
* Update Task
* Delete Task

Each task contains:

* Title
* Description
* IsCompleted
* CreatedDate

Tasks are linked to the authenticated user.

---

## 📄 Pagination

Tasks endpoint supports pagination.

Example:

GET /api/tasks?pageNumber=1&pageSize=10

---

## 🔍 Filtering

Tasks can be filtered by completion status or searched by title.

Example:

GET /api/tasks?isCompleted=true

---

## ⚠ Global Error Handling

The project includes a global exception handling middleware that catches unhandled errors and returns a consistent response.

Example response:

{
"success": false,
"message": "An unexpected error occurred"
}

---

## 📦 Project Structure

Controllers
Contains API endpoints.

Models
Database entities.

DTOs
Used to transfer data between the client and the API.

Repositories
Handles database operations using the repository pattern.

Middleware
Handles global exception handling.

Helpers
Contains pagination and API response helpers.

---

## 🔧 API Endpoints

### Authentication

POST /api/auth/register
POST /api/auth/login
POST /api/auth/forgot-password
POST /api/auth/reset-password

### Tasks

GET /api/tasks
GET /api/tasks/{id}
POST /api/tasks
PUT /api/tasks/{id}
DELETE /api/tasks/{id}

---

## 🛠 Running the Project

1. Clone the repository
2. Configure the database connection in appsettings.json
3. Run database migrations
4. Run the project

---

## 👨‍💻 Author

Mario Medhat Backend Developer (.NET)
