import React, { useEffect, useState } from 'react';
import {
  Container,
  Grid,
  Paper,
  Typography,
  Box,
  Card,
  CardContent,
  Alert,
  Button,
} from '@mui/material';
import { Refresh as RefreshIcon } from '@mui/icons-material';
import {
  Restaurant,
  ShoppingCart,
  LunchDining,
  CalendarMonth,
  AttachMoney,
} from '@mui/icons-material';
import { categoryService } from '../api/categoryService';
import { groceryItemService } from '../api/groceryItemService';
import { dishService } from '../api/dishService';
import { planService } from '../api/planService';

const Dashboard = () => {
  const [stats, setStats] = useState({
    categories: 0,
    groceryItems: 0,
    dishes: 0,
    mealPlans: 0,
  });
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [userId, setUserId] = useState(1);

  useEffect(() => {
    try {
      const token = localStorage.getItem('token');
      if (token) {
        const payload = JSON.parse(atob(token.split('.')[1]));
        if (payload.UserId) {
          setUserId(parseInt(payload.UserId));
        }
      }
    } catch (e) {
      console.log('Could not parse token');
    }
  }, []);

  useEffect(() => {
    loadStats();
  }, []);

  const loadStats = async () => {
    setError('');
    try {
      console.log('Loading dashboard stats...');
      const [categories, items, dishes, plans] = await Promise.all([
        categoryService.getAll(),
        groceryItemService.getAll(),
        dishService.getAll(),
        planService.getPlansByUser(userId),
      ]);

      console.log('Dashboard data loaded:', { categories, items, dishes, plans });
      setStats({
        categories: Array.isArray(categories) ? categories.length : 0,
        groceryItems: Array.isArray(items) ? items.length : 0,
        dishes: Array.isArray(dishes) ? dishes.length : 0,
        mealPlans: Array.isArray(plans) ? plans.length : 0,
      });
    } catch (error) {
      console.error('Error loading stats:', error);
      setError('Failed to load some data. Check console for details.');
    } finally {
      setLoading(false);
    }
  };

  const StatCard = ({ title, value, icon, color }) => (
    <Card>
      <CardContent>
        <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
          <Box>
            <Typography color="textSecondary" gutterBottom variant="subtitle2">
              {title}
            </Typography>
            <Typography variant="h4" component="div">
              {value}
            </Typography>
          </Box>
          <Box sx={{ color, fontSize: 48 }}>{icon}</Box>
        </Box>
      </CardContent>
    </Card>
  );

  return (
    <Container maxWidth="lg">
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
        <Box>
          <Typography variant="h4" gutterBottom>
            Dashboard
          </Typography>
          <Typography variant="body1" color="text.secondary" gutterBottom>
            Welcome to your Grocery Planning System
          </Typography>
        </Box>
        <Button
          variant="outlined"
          startIcon={<RefreshIcon />}
          onClick={loadStats}
        >
          Refresh
        </Button>
      </Box>

      {error && <Alert severity="error" sx={{ mt: 2, mb: 2 }}>{error}</Alert>}

      <Grid container spacing={3} sx={{ mt: 3 }}>
        <Grid item xs={12} sm={6} md={3}>
          <StatCard
            title="Categories"
            value={stats.categories}
            icon={<Restaurant />}
            color="#1976d2"
          />
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <StatCard
            title="Grocery Items"
            value={stats.groceryItems}
            icon={<ShoppingCart />}
            color="#2e7d32"
          />
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <StatCard
            title="Dishes"
            value={stats.dishes}
            icon={<LunchDining />}
            color="#ed6c02"
          />
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <StatCard
            title="Meal Plans"
            value={stats.mealPlans}
            icon={<CalendarMonth />}
            color="#9c27b0"
          />
        </Grid>
      </Grid>

      <Grid container spacing={3} sx={{ mt: 3 }}>
        <Grid item xs={12} md={6}>
          <Paper sx={{ p: 3 }}>
            <Typography variant="h6" gutterBottom>
              Quick Actions
            </Typography>
            <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
              <Typography variant="body2" color="text.secondary">
                • Create categories for Breakfast, Lunch, Dinner, Snacks
              </Typography>
              <Typography variant="body2" color="text.secondary">
                • Add grocery items with market prices
              </Typography>
              <Typography variant="body2" color="text.secondary">
                • Create dishes and link ingredients with quantities
              </Typography>
              <Typography variant="body2" color="text.secondary">
                • Plan meals and track costs
              </Typography>
            </Box>
          </Paper>
        </Grid>
        <Grid item xs={12} md={6}>
          <Paper sx={{ p: 3 }}>
            <Typography variant="h6" gutterBottom>
              Cost Tracking
            </Typography>
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
              <AttachMoney sx={{ fontSize: 40, color: '#2e7d32' }} />
              <Box>
                <Typography variant="body2" color="text.secondary">
                  Track ingredient costs
                </Typography>
                <Typography variant="body2" color="text.secondary">
                  Calculate dish costs automatically
                </Typography>
                <Typography variant="body2" color="text.secondary">
                  Monitor meal plan expenses
                </Typography>
              </Box>
            </Box>
          </Paper>
        </Grid>
      </Grid>
    </Container>
  );
};

export default Dashboard;
