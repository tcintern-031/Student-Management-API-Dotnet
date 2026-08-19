# Student Course Portal API

A full-stack **Student Course Portal backend** built with **ASP.NET Core Web API, .NET 10, Entity Framework Core, SQL Server, JWT Authentication, Role-Based Authorization, and Docker**.

This project was developed as part of my .NET internship to practice building and deploying a production-style REST API.

---

## 🚀 Features

### Student Management
- Get all students
- Get student by ID
- Create student
- Update student
- Delete student
- Student validation

### Course Management
- Get all courses
- Get course by ID
- Create course
- Update course
- Delete course
- Featured courses
- Instructor ownership

### User Authentication
- User registration
- User login
- Password hashing
- JWT token generation
- JWT token validation
- Token expiration

### Authorization
The API supports three roles:

- Student
- Instructor
- Admin

Role-based access control is implemented using ASP.NET Core authorization.

### Docker
- Multi-stage Docker build
- .NET 10 SDK build image
- .NET 10 ASP.NET runtime image
- Docker environment variables
- Containerized ASP.NET Core API
- SQL Server connection from Docker
- Docker port mapping

---

## 🛠️ Technologies Used

- C#
- ASP.NET Core Web API
- .NET 10
- Entity Framework Core
- SQL Server
- JWT Authentication
- ASP.NET Core Authorization
- Docker
- Docker Desktop
- REST API
- Postman
- Git
- GitHub

---

## 📁 Project Structure

```text
StudentPortal/
│
├── Controllers/
│   ├── CoursesController.cs
│   ├── EnrollmentsController.cs
│   ├── StudentsController.cs
│   └── UsersController.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── Models/
│   ├── Course.cs
│   ├── Enrollment.cs
│   ├── Student.cs
│   └── User.cs
│
├── Services/
│   └── JwtService.cs
│
├── Program.cs
├── appsettings.json
├── StudentPortal.csproj
├── Dockerfile
├── .dockerignore
├── .gitignore
└── README.md