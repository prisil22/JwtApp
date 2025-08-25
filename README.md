
# 🔑 JwtApp – Authentication API with ASP.NET Core, Identity & JWT

## 📌 Overview

**JwtApp** is a simple REST API built with **ASP.NET Core**, designed to demonstrate how to implement **user authentication and authorization** using **ASP.NET Identity** and **JSON Web Tokens (JWT)**.

This project is ideal as a **starter template** for learning or building secure APIs for web and mobile applications.

---

## 🚀 Features

* ✅ User registration and login with **ASP.NET Core Identity**
* 🔐 Secured endpoints with **JWT Authentication**
* 🗄️ **Entity Framework Core** for database access
* 📡 REST API ready for integration with frontend apps
* 🌐 **Swagger UI** for API testing
* ⚡ Simple and clean project structure

---

## 📂 Project Structure

```
JwtApp/
 ┣ 📂 Controllers
 ┃ ┣ AuthController.cs   → Handles user registration & login
 ┃ ┣ UserController.cs   → Example of protected endpoints
 ┣ 📂 Data
 ┃ ┣ ApplicationDbContext.cs → EF Core database context
 ┣ 📂 Models
 ┃ ┣ ApplicationUser.cs  → Extended Identity user model
 ┣ 📂 Services
 ┃ ┣ TokenService.cs     → Handles JWT token generation
 ┣ appsettings.json      → Database & JWT configuration
 ┣ Program.cs            → Main application entry point
 ┗ JwtApp.csproj
```

---

## 🛠️ Technologies

* ASP.NET Core 7 / 8
* ASP.NET Identity
* Entity Framework Core
* JSON Web Tokens (JWT)
* Swagger / Swashbuckle

---

## 📌 Endpoints

### 🔓 Public

* `POST /api/auth/register` → Register a new user
* `POST /api/auth/login` → Authenticate and receive a JWT

### 🔐 Protected (requires `Authorization: Bearer <token>`)

* `GET /api/user/profile` → Get authenticated user profile
* `GET /api/user/data` → Example protected endpoint

---

## ⚙️ Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/yourusername/JwtApp.git
   cd JwtApp
   ```

2. Configure **appsettings.json**:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Data Source=app.db"  // SQLite (default)
   },
   "Jwt": {
     "Key": "YOUR_SUPER_SECRET_KEY",
     "Issuer": "JwtApp",
     "Audience": "JwtAppUsers"
   }
   ```

3. Run migrations & create the database:

   ```bash
   dotnet ef database update
   ```

4. Run the application:

   ```bash
   dotnet run
   ```

5. Open **Swagger**:

   ```
   https://localhost:5001/swagger
   ```

---

## 📝 Next Steps

* 🔄 Add refresh tokens
* 👥 Implement role-based authorization
* 📊 Add logging & auditing
* 🧪 Add unit tests with xUnit



