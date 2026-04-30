# Grocery Planning System - Frontend

A React frontend with Material UI for the Grocery Planning System API.

## Features

- User authentication (Login/Register)
- Category management (Breakfast, Lunch, Dinner, Snacks)
- Grocery item management with price tracking
- Dish management with ingredient linking
- Meal planning with cost calculation
- Dashboard with statistics

## Installation

1. Install dependencies:
```bash
npm install
```

2. Start the development server:
```bash
npm start
```

3. Open [http://localhost:3000](http://localhost:3000) in your browser

## Configuration

Update the API base URL in `src/api/axiosConfig.js`:
```javascript
const API_BASE_URL = 'https://localhost:5001/api';
```

## Pages

- **Dashboard**: Overview with statistics
- **Categories**: Manage meal categories
- **Grocery Items**: Manage ingredients with prices
- **Dishes**: Create dishes and link ingredients
- **Meal Plans**: Plan meals and track costs

## Technologies

- React 18
- Material UI (MUI)
- Axios for API calls
- React Router for navigation

## API Endpoints

The frontend connects to the backend API at:
- POST /api/user/register
- POST /api/auth/login
- GET/POST /api/v1.0/category
- GET/POST/PUT/DELETE /api/v1.0/groceryitem
- GET/POST/PUT/DELETE /api/v1.0/dish
- POST /api/v1.0/dish/{dishId}/groceries
- GET/POST/DELETE /api/v1.0/plan

## Troubleshooting

### Login/Registration Not Working

1. **Make sure the backend is running**:
   ```bash
   # In the backend directory
   dotnet run
   ```

2. **Check if the backend URL is correct**:
   - Edit `.env` file in the frontend root
   - Change `REACT_APP_API_URL` to match your backend URL
   - Default: `https://localhost:5001/api`

3. **If you get SSL/HTTPS errors**, try HTTP:
   - Change the backend to use HTTP (in Program.cs or launchSettings.json)
   - Update `.env` to use: `REACT_APP_API_URL=http://localhost:5000/api`

4. **Check browser console for errors**:
   - Press F12 to open Developer Tools
   - Look for error messages in Console tab
   - Check Network tab for failed requests

### CORS Errors

If you see CORS errors in the browser console, make sure the backend has CORS configured in `Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// And in the app pipeline:
app.UseCors("AllowReactApp");
```
