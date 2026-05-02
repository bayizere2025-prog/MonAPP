# MonApp

ASP.NET Core Web API with PostgreSQL, containerized using Docker.

---

##  Description

MonApp is a RESTful API built with ASP.NET Core.
It allows basic user management and is connected to a PostgreSQL database.
The application is fully containerized using Docker and Docker Compose.

---

##  Technologies Used

* ASP.NET Core (.NET 8)
* Entity Framework Core
* PostgreSQL
* Docker & Docker Compose
* Swagger (OpenAPI)

---

##  Project Structure

```
MonAPP/
│── docker-compose.yml
├── MonApp.Api/     # Web API
├── MonApp.Core/    # Business logic
├── MonApp.Data/    # Data access (EF Core)
```

---

## ⚙️ How to Run the Project

### 1. Clone the repository

```bash
git clone https://github.com/bayizere2025-prog/MonAPP.git
cd MonAPP
```

---

### 2. Run with Docker

```bash
docker compose up --build
```

---

### 3. Access the application

* Swagger UI: http://localhost:8080/swagger
* API endpoint: http://localhost:8080/api/Users

---

##  Database Configuration

The project uses PostgreSQL running in Docker.

Connection string (configured in docker-compose):

```
Host=db;Port=5432;Database=christinedb;Username=postgres;Password=12345
```

---

##  Features

* Get all users
* Add new users
* RESTful API structure
* Swagger documentation

---

## Example API Request

```bash
curl http://localhost:8080/api/Users
```

---

##  Notes

* Make sure Docker Desktop is running
* Ports used:

  * API: 8080
  * PostgreSQL: 5433 (external)

---

##  Author

Christine Bayizere

---

## License

This project is for educational purposes.
