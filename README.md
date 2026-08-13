# Student Management API

A simple **Student Management REST API** built with **ASP.NET Core Web API**.

This project was developed as part of my .NET internship to practice **MVC architecture, REST API design, CRUD operations, routing, validation, middleware, and HTTP status codes**.

> **Note:** This version uses in-memory data storage. A database such as SQL Server with Entity Framework Core can be integrated in a future version.

---

## 🚀 Features

* Get all students
* Get a student by ID
* Add a new student
* Update an existing student
* Delete a student
* Request validation using Data Annotations
* Proper HTTP status codes
* Custom error-handling middleware
* RESTful API routing
* In-memory student data

---

## 🛠️ Technologies Used

* C#
* ASP.NET Core Web API
* .NET
* REST API
* Data Annotations
* Postman
* Git
* GitHub

---

## 📁 Project Structure

```text
StudendPortal/
│
├── Controllers/
│   └── StudentsController.cs
│
├── Models/
│   └── Student.cs
│
├── Middleware/
│   └── ErrorHandlingMiddleware.cs
│
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── StudendPortal.csproj
└── README.md
```

---

## 🔗 API Endpoints

| Method | Endpoint             | Description       | Status      |
| ------ | -------------------- | ----------------- | ----------- |
| GET    | `/api/Students`      | Get all students  | 200 OK      |
| GET    | `/api/Students/{id}` | Get student by ID | 200 / 404   |
| POST   | `/api/Students`      | Add a new student | 201 Created |
| PUT    | `/api/Students/{id}` | Update a student  | 200 / 404   |
| DELETE | `/api/Students/{id}` | Delete a student  | 204 / 404   |

---

## 📝 Student Object

A student contains the following properties:

```json
{
  "id": 1,
  "name": "Hamza",
  "email": "hamza@example.com",
  "age": 24,
  "course": "Computer Science"
}
```

---

## 📌 Example Requests

### Get All Students

```http
GET /api/Students
```

### Get Student by ID

```http
GET /api/Students/1
```

### Add Student

```http
POST /api/Students
Content-Type: application/json
```

Request body:

```json
{
  "name": "Usman",
  "email": "usman@example.com",
  "age": 21,
  "course": "Software Engineering"
}
```

### Update Student

```http
PUT /api/Students/1
Content-Type: application/json
```

Request body:

```json
{
  "name": "Usman Khan",
  "email": "usmankhan@example.com",
  "age": 22,
  "course": "Computer Science"
}
```

### Delete Student

```http
DELETE /api/Students/1
```

---

## ✅ Validation

The API uses ASP.NET Core Data Annotations for basic validation.

Examples include:

* Required fields
* Maximum string length
* Age range validation

Invalid requests return an appropriate `400 Bad Request` response.

---

## ⚠️ Error Handling

A custom middleware is included to handle unexpected application errors and return a consistent JSON error response.

Example:

```json
{
  "message": "An unexpected error occurred."
}
```

---

## ▶️ How to Run

### Prerequisites

* .NET SDK
* Visual Studio or Visual Studio Code
* Postman (recommended for API testing)

### Clone the repository

```bash
git clone YOUR_REPOSITORY_URL
```

### Navigate to the project

```bash
cd StudendPortal
```

### Run the application

```bash
dotnet run
```

The API will start on the configured local HTTP/HTTPS port.

---

## 🧪 Testing

The API was tested using **Postman**.

The following operations were tested successfully:

* GET all students
* GET student by ID
* POST a new student
* PUT/update a student
* DELETE a student
* 404 response for a non-existing student
* Validation for invalid student data

---

## 🔮 Future Improvements

Possible future improvements include:

* SQL Server database integration
* Entity Framework Core
* Repository and Service layers
* Authentication and authorization
* DTOs
* Global API response models
* Swagger/OpenAPI documentation
* Unit and integration testing
* Pagination and filtering

---

## 👨‍💻 Author

**Hafiz Hamza**

.NET Software Engineering Intern
