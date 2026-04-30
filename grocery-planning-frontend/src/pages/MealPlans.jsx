import React, { useEffect, useState } from 'react';
import {
  Container,
  Button,
  TextField,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
  Typography,
  Box,
  Alert,
  Select,
  MenuItem,
  Grid,
  Card,
  CardContent,
  Chip,
  IconButton,
} from '@mui/material';
import {
  Add as AddIcon,
  Delete as DeleteIcon,
  AttachMoney,
  CalendarToday,
  Refresh as RefreshIcon,
} from '@mui/icons-material';
import { planService } from '../api/planService';
import { dishService } from '../api/dishService';

const MealPlans = () => {
  const [plans, setPlans] = useState([]);
  const [dishes, setDishes] = useState([]);
  const [open, setOpen] = useState(false);
  const [selectedDate, setSelectedDate] = useState('');
  const [selectedDish, setSelectedDish] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [loading, setLoading] = useState(true);
  const [userId, setUserId] = useState(1); // Default user ID

  // Get user ID from token if available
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
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setError('');
      console.log('Loading data for user:', userId);
      const [plansData, dishesData] = await Promise.all([
        planService.getPlansByUser(userId),
        dishService.getAll(),
      ]);
      console.log('Plans loaded:', plansData);
      console.log('Dishes loaded:', dishesData);
      setPlans(Array.isArray(plansData) ? plansData : []);
      setDishes(Array.isArray(dishesData) ? dishesData : []);
    } catch (error) {
      console.error('Error loading data:', error);
      if (error.response) {
        setError(`Failed to load data: ${error.response.status} - ${error.response.data || 'Server error'}`);
      } else {
        setError('Failed to load data. Check console for details.');
      }
    } finally {
      setLoading(false);
    }
  };

  const handleOpen = () => {
    setOpen(true);
    setError('');
    setSelectedDate('');
    setSelectedDish('');
  };

  const handleClose = () => {
    setOpen(false);
    setSelectedDate('');
    setSelectedDish('');
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');

    if (!selectedDate || !selectedDish) {
      setError('All fields are required');
      return;
    }

    try {
      const planData = {
        UserId: userId,
        DishId: parseInt(selectedDish),
        Date: new Date(selectedDate).toISOString(),
      };

      await planService.create(planData);
      setSuccess('Meal plan created successfully');
      handleClose();
      loadData();
    } catch (error) {
      setError('Failed to create meal plan');
    }
  };

  const handleDelete = async (planId) => {
    if (!window.confirm('Are you sure you want to delete this meal plan?')) return;

    try {
      await planService.delete(planId);
      setSuccess('Meal plan deleted successfully');
      loadData();
    } catch (error) {
      setError('Failed to delete meal plan');
    }
  };

  const getDishName = (dishId) => {
    const dish = dishes.find((d) => d.dishId === dishId);
    return dish ? dish.dishName : 'Unknown';
  };

  const calculateDailyTotal = () => {
    return plans.reduce((total, plan) => total + (plan.totalCost || 0), 0);
  };

  if (loading) {
    return <Container><Typography>Loading...</Typography></Container>;
  }

  return (
    <Container maxWidth="lg">
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <Typography variant="h4">Meal Plans</Typography>
        <Box sx={{ display: 'flex', gap: 1 }}>
          <Button
            variant="outlined"
            startIcon={<RefreshIcon />}
            onClick={loadData}
          >
            Refresh
          </Button>
          <Button
            variant="contained"
            startIcon={<AddIcon />}
            onClick={handleOpen}
          >
            Add Meal Plan
          </Button>
        </Box>
      </Box>

      {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
      {success && <Alert severity="success" sx={{ mb: 2 }}>{success}</Alert>}

      <Card sx={{ mb: 3 }}>
        <CardContent>
          <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <Typography variant="h6">Total Planned Cost</Typography>
            <Typography variant="h4" color="primary">
              <AttachMoney />
              {calculateDailyTotal().toFixed(2)}
            </Typography>
          </Box>
        </CardContent>
      </Card>

      <Grid container spacing={2}>
        {plans.map((plan) => (
          <Grid item xs={12} sm={6} md={4} key={plan.planId || plan.dishName}>
            <Card>
              <CardContent>
                <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'start' }}>
                  <Typography variant="h6">{plan.dishName}</Typography>
                  <Chip label={plan.categoryName} size="small" color="primary" />
                </Box>
                <Box sx={{ mt: 1, display: 'flex', alignItems: 'center', gap: 0.5 }}>
                  <CalendarToday fontSize="small" />
                  <Typography variant="body2" color="text.secondary">
                    {new Date().toLocaleDateString()}
                  </Typography>
                </Box>
                <Box sx={{ mt: 2 }}>
                  {plan.groceryItems && plan.groceryItems.slice(0, 3).map((item) => (
                    <Typography key={item.itemName} variant="body2" color="text.secondary">
                      • {item.itemName} ({item.quantity})
                    </Typography>
                  ))}
                  {plan.groceryItems && plan.groceryItems.length > 3 && (
                    <Typography variant="body2" color="text.secondary">
                      +{plan.groceryItems.length - 3} more items
                    </Typography>
                  )}
                </Box>
                <Box sx={{ mt: 2, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                  <Typography variant="h6" color="primary">
                    <AttachMoney fontSize="small" />
                    {plan.totalCost?.toFixed(2) || '0.00'}
                  </Typography>
                  <IconButton onClick={() => handleDelete(plan.planId)} color="error" size="small">
                    <DeleteIcon />
                  </IconButton>
                </Box>
              </CardContent>
            </Card>
          </Grid>
        ))}
        {plans.length === 0 && !loading && (
          <Grid item xs={12}>
            <Paper sx={{ p: 3, textAlign: 'center' }}>
              <Typography variant="h6" gutterBottom>No meal plans found</Typography>
              <Typography color="text.secondary" gutterBottom>
                You haven't created any meal plans yet.
              </Typography>
              <Typography color="text.secondary">
                1. First, create Categories (Breakfast, Lunch, Dinner, Snacks)<br/>
                2. Add Grocery Items with prices<br/>
                3. Create Dishes and link ingredients<br/>
                4. Then add your first Meal Plan!
              </Typography>
            </Paper>
          </Grid>
        )}
      </Grid>

      <Dialog open={open} onClose={handleClose} maxWidth="sm" fullWidth>
        <DialogTitle>Add Meal Plan</DialogTitle>
        <DialogContent>
          <TextField
            autoFocus
            margin="dense"
            label="Date"
            type="date"
            fullWidth
            variant="outlined"
            InputLabelProps={{ shrink: true }}
            value={selectedDate}
            onChange={(e) => setSelectedDate(e.target.value)}
          />
          <TextField
            margin="dense"
            label="Dish"
            select
            fullWidth
            variant="outlined"
            value={selectedDish}
            onChange={(e) => setSelectedDish(e.target.value)}
          >
            {dishes.map((dish) => (
              <MenuItem key={dish.dishId} value={dish.dishId}>
                {dish.dishName}
              </MenuItem>
            ))}
          </TextField>
        </DialogContent>
        <DialogActions>
          <Button onClick={handleClose}>Cancel</Button>
          <Button onClick={handleSubmit} variant="contained">Add Plan</Button>
        </DialogActions>
      </Dialog>
    </Container>
  );
};

export default MealPlans;
