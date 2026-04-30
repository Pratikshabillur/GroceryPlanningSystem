# Grocery Planning System - Complete API Documentation

## Overview

This is a professional REST API for meal planning and grocery list management with cost tracking. Users can:
- Plan meals for 4 fixed categories: **Breakfast, Lunch, Dinner, Snacks**
- Create dishes with ingredients and quantities
- Track market prices for ingredients
- Calculate total costs for dishes and meal plans
- Generate grocery lists with cost breakdowns

---

## Authentication

All endpoints (except registration and login) require JWT authentication.

### Register User
```
POST /api/user/register
Content-Type: application/json

{
  "Username": "john_doe",
  "Email": "john@example.com",
  "Password": "SecurePass123"
}

Response: "User registered successfully"
```

### Login
```
POST /api/auth/login
Content-Type: application/json

{
  "Username": "john_doe",
  "Password": "SecurePass123"
}

Response:
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Include the token in all subsequent requests:**
```
Authorization: Bearer {your_token}
```

---

## Fixed Categories

The system supports only **4 fixed categories**:
1. **Breakfast** - Morning meals
2. **Lunch** - Midday meals
3. **Dinner** - Evening meals
4. **Snacks** - Between-meal items

These categories are pre-defined and users create dishes within these categories.

---

## Complete Professional User Flow

### Step 1: Create the 4 Fixed Categories

Create the meal categories once.

```
POST /api/v1.0/category
Authorization: Bearer {token}
Content-Type: application/json

{
  "CategoryName": "Breakfast"
}
```

Repeat for: Lunch, Dinner, Snacks

---

### Step 2: Create Grocery Items with Market Prices

Create ingredients with their current market prices.

```
POST /api/v1.0/groceryitem
Authorization: Bearer {token}
Content-Type: application/json

{
  "ItemName": "Flour",
  "Price": 2.50
}

Response: "Grocery item created successfully"
```

**Create multiple grocery items with prices:**
```json
{ "ItemName": "Flour", "Price": 2.50 }
{ "ItemName": "Milk", "Price": 1.80 }
{ "ItemName": "Eggs", "Price": 3.00 }
{ "ItemName": "Sugar", "Price": 1.20 }
{ "ItemName": "Butter", "Price": 2.00 }
{ "ItemName": "Chicken", "Price": 5.50 }
{ "ItemName": "Rice", "Price": 3.00 }
{ "ItemName": "Vegetables", "Price": 2.00 }
{ "ItemName": "Bread", "Price": 1.50 }
```

---

### Step 3: Create Dishes

Create dishes and assign them to the 4 fixed categories.

```
POST /api/v1.0/dish
Authorization: Bearer {token}
Content-Type: application/json

{
  "DishName": "Pancakes",
  "CategoryId": 1
}

Response: "Dish created successfully"
```

**Create dishes for each category:**
- Pancakes (Breakfast - CategoryId: 1)
- Oatmeal (Breakfast - CategoryId: 1)
- Grilled Chicken Salad (Lunch - CategoryId: 2)
- Sandwich (Lunch - CategoryId: 2)
- Pasta (Dinner - CategoryId: 3)
- Fried Rice (Dinner - CategoryId: 3)
- Apple Slices (Snacks - CategoryId: 4)
- Mixed Nuts (Snacks - CategoryId: 4)

---

### Step 4: Link Ingredients to Dishes with Quantities

Add ingredients to dishes with the exact quantities needed.

```
POST /api/v1.0/dish/{dishId}/groceries
Authorization: Bearer {token}
Content-Type: application/json

{
  "DishId": 1,
  "GroceryItems": [
    { "GroceryItemId": 1, "Quantity": 2.0 },
    { "GroceryItemId": 2, "Quantity": 1.5 },
    { "GroceryItemId": 3, "Quantity": 3.0 },
    { "GroceryItemId": 4, "Quantity": 0.5 }
  ]
}

Response: "Groceries added to dish successfully"
```

**Example: Pancakes (DishId: 1)**
- Flour: 2.0 cups × $2.50 = $5.00
- Milk: 1.5 cups × $1.80 = $2.70
- Eggs: 3.0 pieces × $3.00 = $9.00
- Sugar: 0.5 cups × $1.20 = $0.60
- **Total Cost: $17.30**

---

### Step 5: View Dish with Complete Cost Breakdown

Check the dish details with ingredient costs.

```
GET /api/v1.0/dish/{dishId}
Authorization: Bearer {token}

Response:
{
  "DishId": 1,
  "DishName": "Pancakes",
  "CategoryId": 1,
  "CategoryName": "Breakfast",
  "GroceryItems": [
    {
      "GroceryItemId": 1,
      "ItemName": "Flour",
      "Quantity": 2.0,
      "Price": 2.50,
      "TotalPrice": 5.00
    },
    {
      "GroceryItemId": 2,
      "ItemName": "Milk",
      "Quantity": 1.5,
      "Price": 1.80,
      "TotalPrice": 2.70
    },
    {
      "GroceryItemId": 3,
      "ItemName": "Eggs",
      "Quantity": 3.0,
      "Price": 3.00,
      "TotalPrice": 9.00
    },
    {
      "GroceryItemId": 4,
      "ItemName": "Sugar",
      "Quantity": 0.5,
      "Price": 1.20,
      "TotalPrice": 0.60
    }
  ],
  "TotalCost": 17.30
}
```

---

### Step 6: Plan Meals for Specific Dates

Create meal plans for specific dates with category information.

```
POST /api/v1.0/plan
Authorization: Bearer {token}
Content-Type: application/json

{
  "UserId": 1,
  "DishId": 1,
  "Date": "2024-04-29T08:00:00"
}

Response: "Plan created successfully"
```

**Plan complete day meals:**
- Breakfast on April 29: Pancakes (CategoryId: 1)
- Lunch on April 29: Grilled Chicken Salad (CategoryId: 2)
- Dinner on April 29: Pasta (CategoryId: 3)
- Snacks on April 29: Mixed Nuts (CategoryId: 4)

---

### Step 7: View Planned Meal with Grocery List & Costs

Get the complete grocery list with cost breakdown for a planned meal.

```
GET /api/v1.0/plan/user/{userId}/date/{date}
Authorization: Bearer {token}

Response:
{
  "DishName": "Pancakes",
  "CategoryName": "Breakfast",
  "GroceryItems": [
    {
      "ItemName": "Flour",
      "Quantity": 2.0,
      "Price": 2.50,
      "TotalPrice": 5.00
    },
    {
      "ItemName": "Milk",
      "Quantity": 1.5,
      "Price": 1.80,
      "TotalPrice": 2.70
    },
    {
      "ItemName": "Eggs",
      "Quantity": 3.0,
      "Price": 3.00,
      "TotalPrice": 9.00
    },
    {
      "ItemName": "Sugar",
      "Quantity": 0.5,
      "Price": 1.20,
      "TotalPrice": 0.60
    }
  ],
  "TotalCost": 17.30
}
```

---

### Step 8: View All Plans for Grocery Shopping

Get all meal plans for a user to create a complete shopping list.

```
GET /api/v1.0/plan/user/{userId}
Authorization: Bearer {token}

Response:
[
  {
    "DishName": "Pancakes",
    "CategoryName": "Breakfast",
    "GroceryItems": [
      { "ItemName": "Flour", "Quantity": 2.0, "Price": 2.50, "TotalPrice": 5.00 },
      { "ItemName": "Milk", "Quantity": 1.5, "Price": 1.80, "TotalPrice": 2.70 }
    ],
    "TotalCost": 7.70
  },
  {
    "DishName": "Grilled Chicken Salad",
    "CategoryName": "Lunch",
    "GroceryItems": [
      { "ItemName": "Chicken", "Quantity": 1.0, "Price": 5.50, "TotalPrice": 5.50 },
      { "ItemName": "Vegetables", "Quantity": 2.0, "Price": 2.00, "TotalPrice": 4.00 }
    ],
    "TotalCost": 9.50
  }
]
```

**Total for the day: $17.20**

---

## Complete CRUD Operations

### Category Controller

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1.0/category` | Get all categories |
| GET | `/api/v1.0/category/with-dishes` | Get categories with dishes |
| POST | `/api/v1.0/category` | Create new category |

**Create Category:**
```json
{
  "CategoryName": "Breakfast"
}
```

---

### Dish Controller

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1.0/dish` | Get all dishes |
| GET | `/api/v1.0/dish/{id}` | Get dish by ID with ingredients & costs |
| GET | `/api/v1.0/dish/category/{categoryId}` | Get dish by category |
| POST | `/api/v1.0/dish` | Create new dish |
| PUT | `/api/v1.0/dish/{id}` | Update dish |
| DELETE | `/api/v1.0/dish/{id}` | Delete dish |
| POST | `/api/v1.0/dish/{dishId}/groceries` | Add ingredients with quantities |

**Create Dish:**
```json
{
  "DishName": "Pancakes",
  "CategoryId": 1
}
```

**Add Ingredients to Dish:**
```json
{
  "DishId": 1,
  "GroceryItems": [
    { "GroceryItemId": 1, "Quantity": 2.0 },
    { "GroceryItemId": 2, "Quantity": 1.5 }
  ]
}
```

---

### Grocery Item Controller

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1.0/groceryitem` | Get all grocery items with prices |
| GET | `/api/v1.0/groceryitem/{id}` | Get grocery item by ID |
| POST | `/api/v1.0/groceryitem` | Create new grocery item with price |
| PUT | `/api/v1.0/groceryitem/{id}` | Update grocery item & price |
| DELETE | `/api/v1.0/groceryitem/{id}` | Delete grocery item |

**Create Grocery Item:**
```json
{
  "ItemName": "Flour",
  "Price": 2.50
}
```

---

### Plan Controller

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1.0/plan/user/{userId}/date/{date}` | Get plan for user and date with costs |
| GET | `/api/v1.0/plan/user/{userId}` | Get all plans for user with costs |
| POST | `/api/v1.0/plan` | Create new meal plan |
| DELETE | `/api/v1.0/plan/{planId}` | Delete meal plan |

**Create Plan:**
```json
{
  "UserId": 1,
  "DishId": 1,
  "Date": "2024-04-29T08:00:00"
}
```

---

## Complete Professional Workflow Example

### Scenario: John Plans His Weekly Meals with Cost Tracking

#### 1. Register Account
```http
POST /api/user/register
{
  "Username": "john_doe",
  "Email": "john@example.com",
  "Password": "SecurePass123"
}
```

#### 2. Login
```http
POST /api/auth/login
{
  "Username": "john_doe",
  "Password": "SecurePass123"
}
```
Save the token for subsequent requests.

#### 3. Create 4 Fixed Categories
```http
POST /api/v1.0/category
{ "CategoryName": "Breakfast" }

POST /api/v1.0/category
{ "CategoryName": "Lunch" }

POST /api/v1.0/category
{ "CategoryName": "Dinner" }

POST /api/v1.0/category
{ "CategoryName": "Snacks" }
```

#### 4. Create Grocery Items with Market Prices
```http
POST /api/v1.0/groceryitem
{ "ItemName": "Flour", "Price": 2.50 }

POST /api/v1.0/groceryitem
{ "ItemName": "Milk", "Price": 1.80 }

POST /api/v1.0/groceryitem
{ "ItemName": "Eggs", "Price": 3.00 }

POST /api/v1.0/groceryitem
{ "ItemName": "Chicken", "Price": 5.50 }

POST /api/v1.0/groceryitem
{ "ItemName": "Rice", "Price": 3.00 }
```

#### 5. Create Dishes for Each Category
```http
POST /api/v1.0/dish
{ "DishName": "Pancakes", "CategoryId": 1 }

POST /api/v1.0/dish
{ "DishName": "Grilled Chicken", "CategoryId": 2 }

POST /api/v1.0/dish
{ "DishName": "Chicken Rice", "CategoryId": 3 }

POST /api/v1.0/dish
{ "DishName": "Mixed Nuts", "CategoryId": 4 }
```

#### 6. Add Ingredients to Dishes with Quantities
```http
POST /api/v1.0/dish/1/groceries
{
  "DishId": 1,
  "GroceryItems": [
    { "GroceryItemId": 1, "Quantity": 2.0 },
    { "GroceryItemId": 2, "Quantity": 1.5 },
    { "GroceryItemId": 3, "Quantity": 3.0 }
  ]
}
```

**Cost Breakdown for Pancakes:**
- Flour: 2.0 × $2.50 = $5.00
- Milk: 1.5 × $1.80 = $2.70
- Eggs: 3.0 × $3.00 = $9.00
- **Total: $16.70**

#### 7. Plan Meals for the Week
```http
POST /api/v1.0/plan
{ "UserId": 1, "DishId": 1, "Date": "2024-04-29T08:00:00" }

POST /api/v1.0/plan
{ "UserId": 1, "DishId": 2, "Date": "2024-04-29T13:00:00" }

POST /api/v1.0/plan
{ "UserId": 1, "DishId": 3, "Date": "2024-04-29T19:00:00" }

POST /api/v1.0/plan
{ "UserId": 1, "DishId": 4, "Date": "2024-04-29T10:30:00" }
```

#### 8. View Planned Meal with Grocery List & Costs
```http
GET /api/v1.0/plan/user/1/date/2024-04-29
```

#### 9. Get All Plans for Complete Shopping List
```http
GET /api/v1.0/plan/user/1
```
Aggregate all grocery items with quantities and calculate total cost for the week.

---

## Cost Calculation Features

### Per-Dish Cost
Each dish shows:
- Individual ingredient costs (Quantity × Price)
- Total cost to make the dish

### Per-Meal Cost
Each planned meal shows:
- All required ingredients
- Individual item costs
- Total meal cost

### Shopping List Cost
Get all plans for a user to see:
- Aggregate ingredient quantities
- Total cost for all planned meals
- Complete shopping list with prices

---

## Error Handling

All endpoints return appropriate HTTP status codes:

- **200 OK** - Success
- **400 Bad Request** - Invalid input data
- **401 Unauthorized** - Missing or invalid token
- **404 Not Found** - Resource not found
- **500 Internal Server Error** - Server error

---

## Testing with Swagger

1. Run the application
2. Navigate to `https://localhost:5001/swagger`
3. Click "Authorize" and enter your JWT token
4. Test each endpoint with the provided examples

---

## Summary

The Grocery Planning System now provides a complete professional flow with cost tracking:

1. ✅ **4 Fixed Categories** - Breakfast, Lunch, Dinner, Snacks
2. ✅ **Grocery Item Management** - Create items with market prices
3. ✅ **Dish Management** - Create dishes with ingredient quantities
4. ✅ **Cost Calculation** - Automatic calculation of dish and meal costs
5. ✅ **Meal Planning** - Plan meals for specific dates
6. ✅ **Grocery List Generation** - Get ingredient lists with cost breakdowns
7. ✅ **Price Tracking** - Track market prices and total costs

All controllers have full CRUD operations where appropriate, and the system follows professional REST API standards with JWT authentication.

---

**Document Version:** 3.0  
**Last Updated:** April 28, 2026
