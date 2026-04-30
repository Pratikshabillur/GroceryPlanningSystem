# Grocery Planning System - Architecture & Flow Documentation

## Table of Contents
1. [Project Structure](#project-structure)
2. [Architecture Overview](#architecture-overview)
3. [Entity Relationships](#entity-relationships)
4. [API Endpoints & Flow](#api-endpoints--flow)
5. [Authentication Flow](#authentication-flow)
6. [Data Flow](#data-flow)
7. [Database Schema](#database-schema)

---

## Project Structure

```
GroceryPlanningSystem/
├── GroceryPlanningSystem/              # Main API Project
│   ├── Controllers/                    # API Controllers
│   │   ├── AuthController.cs          # Authentication endpoints
│   │   ├── CategoryController.cs      # Category management
│   │   ├── PlanController.cs          # Meal plan endpoints
│   │   └── UserController.cs          # User management
│   └── Program.cs                     # Application configuration
├── GroceryPlanningSystem.Data/         # Data Access Layer
│   ├── ApplicationDbContext.cs         # EF Core DbContext
│   └── Migrations/                     # Database migrations
├── GroceryPlanningSystem.Models/       # Domain Models
│   ├── Entities/                       # Database entities
│   │   ├── User.cs
│   │   ├── Role.cs
│   │   ├── Category.cs
│   │   ├── Dish.cs
│   │   ├── GroceryItem.cs
│   │   ├── DishGrocery.cs             # Junction table
│   │   └── Plan.cs
│   └── DTOs/                           # Data Transfer Objects
├── GroceryPlanningSystem.Repositories/ # Repository Layer
│   ├── Interfaces/                     # Repository interfaces
│   └── Implementations/                # Repository implementations
├── GroceryPlanningSystem.Services/     # Business Logic Layer
│   ├── Interfaces/                     # Service interfaces
│   └── Implementations/                # Service implementations
└── GroceryPlanningSystem.Tests/        # Unit Tests
```

---

## Architecture Overview

The system follows a **Layered Architecture** pattern:

```
┌─────────────────────────────────────┐
│   Presentation Layer (Controllers)  │  ← API Endpoints
├─────────────────────────────────────┤
│   Business Logic Layer (Services)   │  ← Business Rules
├─────────────────────────────────────┤
│   Data Access Layer (Repositories)  │  ← Database Operations
├─────────────────────────────────────┤
│   Infrastructure Layer (Data)       │  ← EF Core DbContext
└─────────────────────────────────────┘
         ↓
    SQL Server Database
```

### Responsibilities of Each Layer:

**1. Controllers (Presentation Layer)**
- Handle HTTP requests/responses
- Validate incoming data
- Call service layer for business logic
- Return appropriate HTTP status codes

**2. Services (Business Logic Layer)**
- Implement business rules
- Coordinate between repositories
- Transform entities to DTOs
- Handle complex operations

**3. Repositories (Data Access Layer)**
- Direct database operations
- CRUD operations
- Query execution
- Entity Framework Core interactions

**4. Data Layer (Infrastructure)**
- DbContext configuration
- Entity relationships
- Database connection management

---

## Entity Relationships

### Entity Relationship Diagram

```
┌──────────────┐       ┌──────────────┐       ┌──────────────┐
│     Role     │1    * │     User     │1    * │     Plan     │
│──────────────┼───────┼──────────────┼───────┼──────────────│
│ RoleId (PK)  │       │ UserId (PK)  │       │ PlanId (PK)  │
│ RoleName     │       │ Name         │       │ UserId (FK)  │
│              │       │ Email        │       │ DishId (FK)  │
└──────────────┘       │ PasswordHash │       │ Date         │
                       │ RoleId (FK)  │       └──────────────┘
                       └──────────────┘              │
                                                        │
┌──────────────┐       ┌──────────────┐       ┌──────────────┐
│   Category   │1    * │     Dish     │*    * │ DishGrocery  │
│──────────────┼───────┼──────────────┼───────┼──────────────│
│ CategoryId   │       │ DishId (PK)  │       │ DishId (PK)  │
│ CategoryName │       │ DishName     │       │ ItemId (PK)  │
└──────────────┘       │ CategoryId   │       │ Quantity     │
                       │ (FK)         │       └──────────────┘
                       └──────────────┘              │
                                                        │
                                                        │ 1
┌──────────────┐                                        │
│  GroceryItem │*                                     1 │
│──────────────┼────────────────────────────────────────┘
│ GroceryItemId │
│ ItemName     │
└──────────────┘
```

### Relationship Details:

**1. Role ↔ User (One-to-Many)**
- One Role can have many Users
- One User belongs to one Role
- Delete behavior: Restrict (cannot delete Role if Users exist)

**2. User ↔ Plan (One-to-Many)**
- One User can have many Plans
- One Plan belongs to one User
- Delete behavior: Cascade (deleting User deletes their Plans)

**3. Category ↔ Dish (One-to-Many)**
- One Category can have many Dishes
- One Dish belongs to one Category
- Delete behavior: Cascade (deleting Category deletes its Dishes)

**4. Dish ↔ DishGrocery (One-to-Many)**
- One Dish can have many DishGrocery entries
- DishGrocery is a junction table linking Dishes to GroceryItems

**5. GroceryItem ↔ DishGrocery (One-to-Many)**
- One GroceryItem can be in many DishGrocery entries
- Junction table enables Many-to-Many between Dish and GroceryItem

**6. Dish ↔ Plan (One-to-Many)**
- One Dish can be in many Plans
- One Plan references one Dish
- Delete behavior: Cascade (deleting Dish removes it from Plans)

---

## API Endpoints & Flow

### 1. Authentication Endpoints

#### POST /api/auth/login
**Purpose:** Authenticate user and generate JWT token

**Flow:**
```
1. Client sends POST /api/auth/login
   Body: { "Username": "john", "Password": "password" }

2. AuthController.Login() receives request
   ↓
3. Validates input (Username and Password required)
   ↓
4. Queries database for User by Username
   ↓
5. Compares PasswordHash (plaintext comparison - NOTE: should use hashing)
   ↓
6. If valid:
   - Creates JWT claims (Name, UserId, Role)
   - Generates JWT token with expiration (1 hour)
   - Returns: { "token": "jwt_token_string" }
   
   If invalid:
   - Returns 401 Unauthorized
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

---

#### POST /api/user/register
**Purpose:** Register a new user

**Flow:**
```
1. Client sends POST /api/user/register
   Body: { "Username": "john", "Email": "john@example.com", "Password": "password" }

2. UserController.Register() receives request
   ↓
3. Validates input (all fields required)
   ↓
4. Checks if Username or Email already exists
   ↓
5. If unique:
   - Creates new User entity
   - Sets default RoleId = 2 (User role)
   - Saves to database
   - Returns: "User registered successfully"
   
   If duplicate:
   - Returns 400 Bad Request
```

---

### 2. Category Endpoints

#### GET /api/v1.0/category
**Purpose:** Get all categories

**Flow:**
```
1. Client sends GET /api/v1.0/category
   Header: Authorization: Bearer {token}
   
2. CategoryController.GetAll() receives request
   ↓
3. [Authorize] attribute validates JWT token
   ↓
4. Calls CategoryService.GetAllCategories()
   ↓
5. CategoryService calls CategoryRepository.GetAllAsync()
   ↓
6. Repository queries DbContext.Categories.ToListAsync()
   ↓
7. Service transforms entities to DTOs:
   Category → CategoryDto { CategoryName }
   ↓
8. Controller returns 200 OK with DTO list
```

**Response:**
```json
[
  { "CategoryName": "Breakfast" },
  { "CategoryName": "Lunch" },
  { "CategoryName": "Dinner" }
]
```

---

#### GET /api/v1.0/category/with-dishes
**Purpose:** Get categories with their dishes

**Flow:**
```
1. Client sends GET /api/v1.0/category/with-dishes
   Header: Authorization: Bearer {token}
   
2. CategoryController.GetWithDishes() receives request
   ↓
3. Calls CategoryService.GetCategoriesWithDishes()
   ↓
4. Service calls CategoryRepository.GetCategoriesWithDishesAsync()
   ↓
5. Repository queries with Include():
   .Include(c => c.Dishes)
   ↓
6. Service transforms to nested DTOs:
   Category → CategoryWithDishesDto {
     CategoryId,
     CategoryName,
     Dishes: [ DishDto { DishId, DishName } ]
   }
   ↓
7. Controller returns 200 OK
```

**Response:**
```json
[
  {
    "CategoryId": 1,
    "CategoryName": "Breakfast",
    "Dishes": [
      { "DishId": 1, "DishName": "Pancakes" },
      { "DishId": 2, "DishName": "Oatmeal" }
    ]
  }
]
```

---

#### POST /api/v1.0/category
**Purpose:** Create a new category

**Flow:**
```
1. Client sends POST /api/v1.0/category
   Header: Authorization: Bearer {token}
   Body: { "CategoryName": "Snacks" }
   
2. CategoryController.Create() receives request
   ↓
3. Validates input (not null)
   ↓
4. Calls CategoryService.AddCategory(CategoryDto)
   ↓
5. Service transforms DTO to Entity:
   CategoryDto → Category { CategoryName }
   ↓
6. Service calls Repository.AddAsync(Category)
   ↓
7. Repository adds to DbContext.Categories
   ↓
8. Service calls Repository.SaveAsync()
   ↓
9. DbContext.SaveChangesAsync() commits to database
   ↓
10. Controller returns 200 OK
```

---

### 3. Plan Endpoints

#### GET /api/v1.0/plan/user/{userId}/date/{date}
**Purpose:** Get meal plan for a specific user and date

**Flow:**
```
1. Client sends GET /api/v1.0/plan/user/1/date/2024-04-28
   Header: Authorization: Bearer {token}
   
2. PlanController.GetPlan() receives request
   ↓
3. Calls PlanService.GetPlanByUserAndDate(userId, date)
   ↓
4. Service calls PlanRepository.GetPlanByUserAndDate(userId, date)
   ↓
5. Repository queries with multiple Includes:
   .Include(p => p.Dish)
     .ThenInclude(d => d.Category)
   .Include(p => p.Dish)
     .ThenInclude(d => d.DishGroceries)
       .ThenInclude(dg => dg.GroceryItem)
   ↓
6. Repository filters by UserId and Date
   ↓
7. Repository transforms to DTO:
   Plan → PlanResponseDTO {
     DishName,
     CategoryName,
     GroceryItems: [ GroceryItemDTO { ItemName, Quantity } ]
   }
   ↓
8. Service returns DTO to controller
   ↓
9. Controller returns 200 OK or 404 if not found
```

**Response:**
```json
{
  "DishName": "Pancakes",
  "CategoryName": "Breakfast",
  "GroceryItems": [
    { "ItemName": "Flour", "Quantity": 2.0 },
    { "ItemName": "Milk", "Quantity": 1.5 },
    { "ItemName": "Eggs", "Quantity": 3.0 }
  ]
}
```

---

### 4. User Endpoints

#### GET /api/user
**Purpose:** Get all users (Admin function)

**Flow:**
```
1. Client sends GET /api/user
   Header: Authorization: Bearer {token}
   
2. UserController.GetAll() receives request
   ↓
3. Queries DbContext.Users directly
   ↓
4. Projects to anonymous object (security - excludes PasswordHash)
   ↓
5. Returns list of users with UserId, Name, Email, RoleId
```

---

#### PUT /api/user/update-profile
**Purpose:** Update current user's profile

**Flow:**
```
1. Client sends PUT /api/user/update-profile
   Header: Authorization: Bearer {token}
   Body: { "Username": "newname", "Email": "newemail@example.com" }
   
2. UserController.UpdateProfile() receives request
   ↓
3. Extracts UserId from JWT claims
   ↓
4. Finds User by UserId
   ↓
5. Updates Name and Email if provided
   ↓
6. Saves changes to database
   ↓
7. Returns 200 OK
```

---

#### GET /api/user/{userId}/plans?date={date}
**Purpose:** Get user's meal plans for a specific date

**Flow:**
```
1. Client sends GET /api/user/1/plans?date=2024-04-28
   Header: Authorization: Bearer {token}
   
2. UserController.GetUserPlans() receives request
   ↓
3. Queries DbContext.Plans with complex Includes:
   - User
   - Dish → Category
   - Dish → DishGroceries → GroceryItem
   ↓
4. Filters by UserId and Date
   ↓
5. Projects to anonymous object with nested data
   ↓
6. Returns 200 OK or 404 if no plans found
```

---

## Authentication Flow

### JWT Token Generation & Validation

```
┌─────────────┐
│   Client    │
└──────┬──────┘
       │ 1. POST /api/auth/login
       │    { Username, Password }
       ↓
┌─────────────┐
│   Auth      │
│  Controller │
└──────┬──────┘
       │ 2. Validate credentials
       ↓
┌─────────────┐
│  Database   │
└──────┬──────┘
       │ 3. Return User entity
       ↓
┌─────────────┐
│   Auth      │
│  Controller │
└──────┬──────┘
       │ 4. Create JWT Claims:
       │    - ClaimTypes.Name: user.Name
       │    - "UserId": user.UserId
       │    - ClaimTypes.Role: "Admin"/"User"
       │ 5. Generate JWT Token
       │    - Sign with secret key
       │    - Expiration: 1 hour
       ↓
┌─────────────┐
│   Client    │
└──────┬──────┘
       │ 6. Receive { token }
       │ 7. Store token
       │
       │ 8. Subsequent requests:
       │    Header: Authorization: Bearer {token}
       ↓
┌─────────────┐
│  JWT        │
│ Middleware  │
└──────┬──────┘
       │ 9. Validate token
       │    - Check signature
       │    - Check expiration
       │    - Extract claims
       ↓
┌─────────────┐
│  Controller │
└─────────────┘
       │ 10. Access granted
```

### JWT Configuration (Program.cs)

```csharp
// JWT Settings from appsettings.json
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

builder.Services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });
```

---

## Data Flow

### Complete Request-Response Flow Example

**Scenario:** User wants to get categories with dishes

```
┌──────────────┐
│   Client     │
│  (React/     │
│   Angular/   │
│   Postman)   │
└──────┬───────┘
       │ 1. HTTP GET /api/v1.0/category/with-dishes
       │    Headers:
       │      Authorization: Bearer eyJhbGci...
       ↓
┌──────────────┐
│   ASP.NET    │
│   Core       │
│  Middleware  │
└──────┬───────┘
       │ 2. Authentication Middleware
       │    - Validates JWT token
       │    - Sets User context
       ↓
┌──────────────┐
│   Category   │
│  Controller  │
└──────┬───────┘
       │ 3. Receives authenticated request
       │ 4. Calls _categoryService.GetCategoriesWithDishes()
       ↓
┌──────────────┐
│   Category   │
│   Service    │
└──────┬───────┘
       │ 5. Calls _categoryRepository.GetCategoriesWithDishesAsync()
       ↓
┌──────────────┐
│   Category   │
│  Repository  │
└──────┬───────┘
       │ 6. Executes EF Core query:
       │    _context.Categories
       │      .Include(c => c.Dishes)
       │      .ToListAsync()
       ↓
┌──────────────┐
│ Application  │
│ DbContext    │
└──────┬───────┘
       │ 7. Generates SQL:
       │    SELECT c.*, d.*
       │    FROM Categories c
       │    LEFT JOIN Dishes d ON c.CategoryId = d.CategoryId
       ↓
┌──────────────┐
│ SQL Server   │
│  Database    │
└──────┬───────┘
       │ 8. Executes SQL query
       │ 9. Returns data rows
       ↓
┌──────────────┐
│ Application  │
│ DbContext    │
└──────┬───────┘
       │ 10. Maps rows to Entity objects
       │      List<Category> with nested Dish collections
       ↓
┌──────────────┐
│   Category   │
│  Repository  │
└──────┬───────┘
       │ 11. Returns entities to Service
       ↓
┌──────────────┐
│   Category   │
│   Service    │
└──────┬───────┘
       │ 12. Transforms Entities to DTOs:
       │      Category → CategoryWithDishesDto
       │      Dish → DishDto
       ↓
┌──────────────┐
│   Category   │
│  Controller  │
└──────┬───────┘
       │ 13. Returns DTOs with 200 OK
       ↓
┌──────────────┐
│   ASP.NET    │
│   Core       │
│  Middleware  │
└──────┬───────┘
       │ 14. Serializes DTOs to JSON
       ↓
┌──────────────┐
│   Client     │
└──────────────┘
       │ 15. Receives JSON response
```

---

## Database Schema

### Tables

#### 1. Roles
```sql
CREATE TABLE Roles (
    RoleId INT PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(MAX) NOT NULL
);
```

#### 2. Users
```sql
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(MAX) NOT NULL,
    Email NVARCHAR(MAX) NOT NULL,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    RoleId INT NOT NULL,
    FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);
```

#### 3. Categories
```sql
CREATE TABLE Categories (
    CategoryId INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(MAX) NOT NULL
);
```

#### 4. Dishes
```sql
CREATE TABLE Dishes (
    DishId INT PRIMARY KEY IDENTITY(1,1),
    DishName NVARCHAR(MAX) NOT NULL,
    CategoryId INT NOT NULL,
    FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);
```

#### 5. GroceryItems
```sql
CREATE TABLE GroceryItems (
    GroceryItemId INT PRIMARY KEY IDENTITY(1,1),
    ItemName NVARCHAR(MAX) NOT NULL
);
```

#### 6. DishGroceries (Junction Table)
```sql
CREATE TABLE DishGroceries (
    DishId INT NOT NULL,
    ItemId INT NOT NULL,
    Quantity FLOAT NOT NULL,
    PRIMARY KEY (DishId, ItemId),
    FOREIGN KEY (DishId) REFERENCES Dishes(DishId),
    FOREIGN KEY (ItemId) REFERENCES GroceryItems(GroceryItemId)
);
```

#### 7. Plans
```sql
CREATE TABLE Plans (
    PlanId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    DishId INT NOT NULL,
    Date DATETIME2 NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (DishId) REFERENCES Dishes(DishId)
);
```

### Indexes

```sql
CREATE INDEX IX_Dishes_CategoryId ON Dishes(CategoryId);
CREATE INDEX IX_DishGroceries_ItemId ON DishGroceries(ItemId);
CREATE INDEX IX_Plans_DishId ON Plans(DishId);
CREATE INDEX IX_Plans_UserId ON Plans(UserId);
CREATE INDEX IX_Users_RoleId ON Users(RoleId);
```

---

## Dependency Injection Setup

### Service Registration (Program.cs)

```csharp
// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IGroceryRepository, GroceryRepository>();
builder.Services.AddScoped<IPlanRepository, PlanRepository>();

// Services
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IPlanService, PlanService>();

// Authentication
builder.Services.AddAuthentication()
    .AddJwtBearer(/* JWT config */);

// Authorization
builder.Services.AddAuthorization();

// API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
});
```

---

## Configuration Files

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=GroceryPlanningSystem;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "your-secret-key-minimum-16-characters",
    "Issuer": "GroceryPlanningSystem",
    "Audience": "GroceryPlanningSystemUsers"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

---

## Security Considerations

### Current Implementation
- JWT-based authentication
- Role-based authorization
- Password stored as plaintext (⚠️ SECURITY RISK)

### Recommended Improvements
1. **Password Hashing**: Use BCrypt or Argon2 for password hashing
2. **HTTPS**: Enforce HTTPS in production
3. **Token Refresh**: Implement refresh token mechanism
4. **Rate Limiting**: Add rate limiting to prevent brute force attacks
5. **Input Validation**: Add comprehensive input validation
6. **SQL Injection Prevention**: EF Core parameterized queries already handle this
7. **CORS**: Configure CORS appropriately for production

---

## Summary

The Grocery Planning System is a well-structured ASP.NET Core Web API following layered architecture principles:

- **Controllers** handle HTTP requests and responses
- **Services** contain business logic and coordinate repositories
- **Repositories** handle direct database operations using Entity Framework Core
- **Entities** represent database tables with proper relationships
- **DTOs** provide clean data transfer between layers

The system uses JWT for authentication, supports API versioning, and follows RESTful API conventions. The database schema supports many-to-many relationships between dishes and grocery items through a junction table.

---

**Document Version:** 1.0  
**Last Updated:** April 28, 2026
