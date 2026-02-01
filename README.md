
# 📋 Project Management System (Console Application)

## 📌 Overview

This is a **console-based Project Management System** developed using **C#**, **SQLite**, and **ADO.NET**.  
The application is designed as a **trainee-level project** to demonstrate core software development concepts such as:

- CRUD operations
- Database connectivity using ADO.NET
- Role-based access control
- Layered architecture
- Clean code organization

The system allows managing **users**, **projects**, and **project assignments** (manager and employees) with data persistence.

---

## 🛠️ Technologies Used

| Technology | Purpose |
|----------|--------|
| C# (.NET) | Core programming language |
| Console Application | User interaction |
| SQLite | Lightweight relational database |
| ADO.NET | Database connectivity |
| System.Data.SQLite | SQLite provider for .NET |

---

## 🧱 Project Architecture

The project follows a **layered architecture** to maintain separation of concerns.

```

ProjectManagementSystem/
│
├── Program.cs
│
├── Models/
│   ├── User.cs
│   └── Project.cs
│
├── DataAccess/
│   ├── DbConfig.cs
│   ├── DbInitializer.cs
│   ├── UserRepository.cs
│   └── ProjectRepository.cs
│
├── Services/
│   ├── UserService.cs
│   └── ProjectService.cs
│
└── UI/
├── LoginMenu.cs
├── AdminMenu.cs
└── ProjectMenu.cs

```

---

## 📂 Folder Responsibilities

### 🔹 Models
Contains **plain C# classes (POCOs)** that represent database entities.

- `User.cs` → Represents Admin, Manager, and Employee
- `Project.cs` → Represents a project with assigned manager and employees

---

### 🔹 DataAccess
Contains **all ADO.NET logic**.  
No UI or business logic is written here.

- `DbConfig.cs` → Centralized SQLite connection
- `DbInitializer.cs` → Creates tables and seeds admin user
- `UserRepository.cs` → User CRUD operations
- `ProjectRepository.cs` → Project and assignment operations

---

### 🔹 Services
Acts as a **business logic layer** between UI and DataAccess.

- `UserService.cs` → Handles user-related logic
- `ProjectService.cs` → Handles project-related logic

---

### 🔹 UI
Handles **console input/output and menus only**.

- `LoginMenu.cs` → Login and role detection
- `AdminMenu.cs` → User management menu
- `ProjectMenu.cs` → Project management menu

---

## 👥 User Roles

The system supports three roles:

| Role | Description |
|----|------------|
| Admin | Can manage users and projects |
| Manager | Can be assigned to projects |
| Employee | Can be assigned to projects |

📌 Role is determined automatically at login.

---

## 🔐 Authentication

- Login is performed using **email only**
- No password is implemented (intentional for trainee-level scope)
- Admin account is auto-created during initialization

**Default Admin Login**
```

Email: [admin@pms.com](mailto:admin@pms.com)

````

---

## 🧩 Database Design

### Tables Used

#### 🧑 Users
```sql
Id (PK)
Name
Email (Unique)
Role
````

#### 📁 Projects

```sql
Id (PK)
Name
ManagerId (FK → Users)
```

#### 🔗 ProjectUsers (Mapping Table)

```sql
ProjectId (FK)
UserId (FK)
```

This design supports:

* One manager per project
* Multiple employees per project

---

## ✏️ Functionalities Implemented

### ✅ User Management (CRUD)

* Create user
* View all users
* Update user
* Delete user

### ✅ Project Management

* Create project
* Assign manager to project
* Assign employees to project
* View projects with:

  * Manager name
  * Employee list

### ✅ Database

* SQLite database auto-created
* Data persists between application runs

---

## ▶️ How to Run the Project

### 1️⃣ Install Required Package

```bash
dotnet add package System.Data.SQLite.Core
```

### 2️⃣ Build the Project

```bash
dotnet build
```

### 3️⃣ Run the Application

```bash
dotnet run
```

---

## 📈 Sample Workflow

1. Application starts
2. Admin logs in using email
3. Admin creates users (Managers & Employees)
4. Admin creates projects
5. Admin assigns managers and employees
6. Projects can be viewed with assignments

---

## 🎓 Learning Outcomes

This project demonstrates understanding of:

* C# fundamentals
* ADO.NET database operations
* SQLite integration
* Role-based access control
* Clean project structure
* Repository and Service patterns

---

## ⚠️ Limitations (Intentional)

* No password authentication
* No task management
* No reporting or dashboards
* Console-based UI only

These limitations are **intentional** to keep the project suitable for a **trainee-level scope**.

---

## 🚀 Possible Enhancements (Optional)

* Add task management
* Add password authentication
* Add manager/employee specific menus
* Convert to Windows Forms or Web application

---

## 👤 Author

**Developed by:** Om Kolhe

---