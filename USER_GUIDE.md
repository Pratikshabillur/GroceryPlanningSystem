# Grocery Planning System - User Guide

## Table of Contents
1. [Getting Started](#getting-started)
2. [Registration](#registration)
3. [Login](#login)
4. [Viewing Categories](#viewing-categories)
5. [Viewing Dishes](#viewing-dishes)
6. [Creating Meal Plans](#creating-meal-plans)
7. [Viewing Grocery Lists](#viewing-grocery-lists)
8. [Managing Profile](#managing-profile)
9. [Complete User Journey Example](#complete-user-journey-example)

---

## Getting Started

The Grocery Planning System is a web-based API that helps users:
- Plan meals for specific dates
- View dishes by category (Breakfast, Lunch, Dinner, etc.)
- Get grocery lists based on planned meals
- Manage their profile

To use the system, you'll need:
- A registered account
- A JWT authentication token (obtained after login)
- An API client (Postman, Swagger UI, or a frontend application)

---

## Registration

### Step 1: Register a New Account

**Endpoint:** `POST /api/user/register`

**Request:**
```json
{
  "Username": "john_doe",
  "Email": "john@example.com",
  "Password": "SecurePass123"
}
```

**Response:**
```json
"User registered successfully"
```

**User Flow:**
```
1. User opens the registration form
   ↓
2. User enters:
   - Username (unique identifier)
   - Email address
   - Password
   ↓
3. System validates:
   - All fields are filled
   - Username is not already taken
   - Email is not already registered
   ↓
4. System creates account with default "User" role
   ↓
5. User can now login with credentials
```

**What Happens Behind the Scenes:**
- User is assigned RoleId = 2 (regular user)
- Password is stored (should be hashed in production)
- User record is created in the database

---

## Login

### Step 2: Login to Get Access Token

**Endpoint:** `POST /api/auth/login`

**Request:**
```json
{
  "Username": "john_doe",
  "Password": "SecurePass123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDkvaWRlbnRpdHkvY2xhaW1zL25hbWUiOiJqb2huX2RvZSIsIlVzZXJJZCI6IjEiLCJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDkvaWRlbnRpdHkvY2xhaW1zL3JvbGUiOiJVc2VyIiwiZXhwIjoxNzE0MzIwMDAwfQ.xyz"
}
```

**User Flow:**
```
1. User opens login form
   ↓
2. User enters username and password
   ↓
3. System validates credentials
   ↓
4. If valid:
   - System generates JWT token
   - Token expires after 1 hour
   - User must include token in all subsequent requests
   ↓
5. User copies the token for use in API calls
```

**How to Use the Token:**
Include the token in the Authorization header for all protected endpoints:
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Token Validity:**
- Expires after 1 hour
- Must re-login to get a new token after expiration
- Contains user information (UserId, Username, Role)

---

## Viewing Categories

### Step 3: Browse Available Meal Categories

**Endpoint:** `GET /api/v1.0/category`

**Headers:**
```
Authorization: Bearer {your_token}
```

**Response:**
```json
[
  { "CategoryName": "Breakfast" },
  { "CategoryName": "Lunch" },
  { "CategoryName": "Dinner" },
  { "CategoryName": "Snacks" }
]
```

**User Flow:**
```
1. User is logged in (has valid token)
   ↓
2. User wants to see available meal categories
   ↓
3. User calls GET /api/v1.0/category
   ↓
4. System returns list of categories
   ↓
5. User can browse categories to see what types of meals are available
```

**Use Case:**
- User wants to plan breakfast for tomorrow
- User first checks available categories
- User sees "Breakfast" category exists
- User proceeds to view dishes in Breakfast category

---

## Viewing Dishes

### Step 4: View Dishes Within a Category

**Endpoint:** `GET /api/v1.0/category/with-dishes`

**Headers:**
```
Authorization: Bearer {your_token}
```

**Response:**
```json
[
  {
    "CategoryId": 1,
    "CategoryName": "Breakfast",
    "Dishes": [
      { "DishId": 1, "DishName": "Pancakes" },
      { "DishId": 2, "DishName": "Oatmeal" },
      { "DishId": 3, "DishName": "Scrambled Eggs" }
    ]
  },
  {
    "CategoryId": 2,
    "CategoryName": "Lunch",
    "Dishes": [
      { "DishId": 4, "DishName": "Grilled Chicken Salad" },
      { "DishId": 5, "DishName": "Sandwich" }
    ]
  }
]
```

**User Flow:**
```
1. User is logged in
   ↓
2. User wants to see available dishes
   ↓
3. User calls GET /api/v1.0/category/with-dishes
   ↓
4. System returns categories with their dishes
   ↓
5. User browses through dishes
   ↓
6. User selects a dish for meal planning
```

**Use Case:**
- User wants to plan breakfast
- User sees Breakfast category has: Pancakes, Oatmeal, Scrambled Eggs
- User decides on "Pancakes" for tomorrow's breakfast
- User notes DishId = 1 for creating meal plan

---

## Creating Meal Plans

### Step 5: Plan a Meal for a Specific Date

**Note:** The current API has a GET endpoint to view plans. To create plans, you would need to add a POST endpoint to the PlanController.

**Current Available Endpoint:** `GET /api/v1.0/plan/user/{userId}/date/{date}`

**Headers:**
```
Authorization: Bearer {your_token}
```

**Response:**
```json
{
  "DishName": "Pancakes",
  "CategoryName": "Breakfast",
  "GroceryItems": [
    { "ItemName": "Flour", "Quantity": 2.0 },
    { "ItemName": "Milk", "Quantity": 1.5 },
    { "ItemName": "Eggs", "Quantity": 3.0 },
    { "ItemName": "Sugar", "Quantity": 0.5 }
  ]
}
```

**User Flow (Viewing Plans):**
```
1. User is logged in
   ↓
2. User wants to see what's planned for a specific date
   ↓
3. User calls GET /api/v1.0/plan/user/1/date/2024-04-29
   ↓
4. System returns the planned dish with ingredients
   ↓
5. User can see:
   - What dish is planned
   - What category it belongs to
   - What grocery items are needed and in what quantities
```

**Recommended Enhancement - Create Plan Endpoint:**

To create a plan, the system should have:
```
POST /api/v1.0/plan
Body: {
  "UserId": 1,
  "DishId": 1,
  "Date": "2024-04-29"
}
```

**User Flow (Creating Plans - if implemented):**
```
1. User is logged in
   ↓
2. User browses categories and dishes
   ↓
3. User selects a dish (e.g., Pancakes for Breakfast)
   ↓
4. User chooses a date (e.g., April 29, 2024)
   ↓
5. User calls POST /api/v1.0/plan with:
   - UserId: their user ID
   - DishId: the selected dish ID
   - Date: the planned date
   ↓
6. System saves the meal plan
   ↓
7. User can now view the plan and get grocery list
```

---

## Viewing Grocery Lists

### Step 6: Get Grocery List for Planned Meals

**Endpoint:** `GET /api/v1.0/plan/user/{userId}/date/{date}`

**Headers:**
```
Authorization: Bearer {your_token}
```

**Response:**
```json
{
  "DishName": "Pancakes",
  "CategoryName": "Breakfast",
  "GroceryItems": [
    { "ItemName": "Flour", "Quantity": 2.0 },
    { "ItemName": "Milk", "Quantity": 1.5 },
    { "ItemName": "Eggs", "Quantity": 3.0 },
    { "ItemName": "Sugar", "Quantity": 0.5 }
  ]
}
```

**User Flow:**
```
1. User has planned meals for specific dates
   ↓
2. User wants to know what groceries to buy
   ↓
3. User calls GET /api/v1.0/plan/user/1/date/2024-04-29
   ↓
4. System returns the planned dish with all required ingredients
   ↓
5. User can now:
   - See what dish is planned
   - See exact quantities needed for each ingredient
   - Create shopping list based on this information
```

**Use Case:**
- User planned Pancakes for April 29
- User calls the plan endpoint
- System returns:
  - Flour: 2.0 cups
  - Milk: 1.5 cups
  - Eggs: 3.0 pieces
  - Sugar: 0.5 cups
- User adds these items to their shopping list

**Multi-Day Planning:**
To get groceries for multiple days, user would:
1. Call the endpoint for each planned date
2. Aggregate all grocery items
3. Sum quantities for duplicate items
4. Create consolidated shopping list

---

## Managing Profile

### Step 7: Update User Profile

**Endpoint:** `PUT /api/user/update-profile`

**Headers:**
```
Authorization: Bearer {your_token}
```

**Request:**
```json
{
  "Username": "john_doe_updated",
  "Email": "john.new@example.com"
}
```

**Response:**
```json
"Profile updated successfully"
```

**User Flow:**
```
1. User is logged in
   ↓
2. User wants to change username or email
   ↓
3. User calls PUT /api/user/update-profile
   ↓
4. System automatically identifies user from JWT token
   ↓
5. System updates profile in database
   ↓
6. User profile is updated
```

**Note:** 
- UserId is extracted from JWT token automatically
- User doesn't need to provide their own UserId
- Only Username and Email can be updated (not password in current implementation)

---

## Complete User Journey Example

### Scenario: John Plans His Meals for a Week

**Day 1 - Registration**
```
1. John registers at POST /api/user/register
   Username: john_doe
   Email: john@example.com
   Password: MySecurePass123
   
   Response: "User registered successfully"
```

**Day 1 - Login**
```
2. John logs in at POST /api/auth/login
   Username: john_doe
   Password: MySecurePass123
   
   Response: { "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." }
   
   John saves the token for future requests
```

**Day 1 - Browse Categories**
```
3. John wants to see available meal categories
   GET /api/v1.0/category
   Header: Authorization: Bearer {token}
   
   Response: [Breakfast, Lunch, Dinner, Snacks]
```

**Day 1 - Browse Dishes**
```
4. John wants to see what dishes are available
   GET /api/v1.0/category/with-dishes
   Header: Authorization: Bearer {token}
   
   Response: Categories with dishes
   - Breakfast: Pancakes, Oatmeal, Scrambled Eggs
   - Lunch: Grilled Chicken Salad, Sandwich
   - Dinner: Pasta, Grilled Salmon
```

**Day 1 - Plan First Meal**
```
5. John decides on Pancakes for tomorrow's breakfast
   (Assuming POST /api/v1.0/plan is implemented)
   
   POST /api/v1.0/plan
   Header: Authorization: Bearer {token}
   Body: {
     "UserId": 1,
     "DishId": 1,
     "Date": "2024-04-29"
   }
   
   Response: "Plan created successfully"
```

**Day 2 - View Plan & Get Grocery List**
```
6. John wants to see what's planned and get grocery list
   GET /api/v1.0/plan/user/1/date/2024-04-29
   Header: Authorization: Bearer {token}
   
   Response: {
     "DishName": "Pancakes",
     "CategoryName": "Breakfast",
     "GroceryItems": [
       { "ItemName": "Flour", "Quantity": 2.0 },
       { "ItemName": "Milk", "Quantity": 1.5 },
       { "ItemName": "Eggs", "Quantity": 3.0 }
     ]
   }
   
   John adds these items to his shopping list
```

**Day 7 - Update Profile**
```
7. John wants to change his email
   PUT /api/user/update-profile
   Header: Authorization: Bearer {token}
   Body: {
     "Username": "john_doe",
     "Email": "john.new@example.com"
   }
   
   Response: "Profile updated successfully"
```

---

## Common User Workflows

### Workflow 1: Weekly Meal Planning

```
1. Login to get token
   ↓
2. Browse categories and dishes
   ↓
3. Select dishes for each day of the week
   ↓
4. Create plans for each day
   ↓
5. View all plans to get complete grocery list
   ↓
6. Aggregate grocery items across all meals
   ↓
7. Go shopping with consolidated list
```

### Workflow 2: Quick Meal Check

```
1. Login to get token
   ↓
2. Check what's planned for today
   ↓
3. Get grocery list for today's meal
   ↓
4. Cook the planned dish
```

### Workflow 3: Exploring New Dishes

```
1. Login to get token
   ↓
2. Browse all categories with dishes
   ↓
3. Note interesting dishes to try
   ↓
4. Plan those dishes for future dates
```

---

## Error Handling

### Common Errors and Solutions

**1. Invalid Credentials**
```
Error: 401 Unauthorized
Reason: Wrong username or password
Solution: Check credentials and try again
```

**2. Token Expired**
```
Error: 401 Unauthorized
Reason: JWT token expired (after 1 hour)
Solution: Login again to get new token
```

**3. Missing Authorization Header**
```
Error: 401 Unauthorized
Reason: No Authorization header in request
Solution: Add "Authorization: Bearer {token}" header
```

**4. Duplicate Username/Email**
```
Error: 400 Bad Request
Reason: Username or Email already exists
Solution: Choose a different username or email
```

**5. Plan Not Found**
```
Error: 404 Not Found
Reason: No plan exists for the specified user and date
Solution: Create a plan for that date first
```

---

## Tips for Users

1. **Save Your Token:** Keep your JWT token accessible for API calls
2. **Token Expiry:** Remember to re-login every hour
3. **Plan Ahead:** Create meal plans in advance to get grocery lists ready
4. **Aggregate Groceries:** Combine quantities when planning multiple meals
5. **Check Categories:** Browse categories to discover new dishes
6. **Profile Updates:** Keep your email updated for notifications (if implemented)

---

## API Testing Tools

### Using Swagger UI
1. Run the application
2. Navigate to `https://localhost:5001/swagger`
3. Click on any endpoint
4. Click "Try it out"
5. Enter parameters
6. Click "Execute"
7. View response

### Using Postman
1. Create a new request
2. Set HTTP method and URL
3. Add Authorization header with Bearer token
4. Add request body if needed
5. Send request
6. View response

---

## Future Enhancements (Not Currently Implemented)

1. **Create Plan Endpoint:** POST /api/v1.0/plan to create meal plans
2. **Delete Plan Endpoint:** DELETE /api/v1.0/plan/{id} to remove plans
3. **Get All Plans:** GET /api/v1.0/plan/user/{userId} to get all user plans
4. **Grocery List Aggregation:** Endpoint to aggregate groceries across multiple dates
5. **Password Change:** Endpoint to change password
6. **Dish Search:** Search dishes by name or ingredient
7. **Favorite Dishes:** Mark dishes as favorites
8. **Meal History:** View past meal plans

---

**Document Version:** 1.0  
**Last Updated:** April 28, 2026
