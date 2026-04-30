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
  IconButton,
  Select,
  MenuItem,
  Chip,
  Accordion,
  AccordionSummary,
  AccordionDetails,
  Grid,
  Card,
  CardContent,
} from '@mui/material';
import {
  Add as AddIcon,
  Edit as EditIcon,
  Delete as DeleteIcon,
  ExpandMore as ExpandMoreIcon,
  AttachMoney,
} from '@mui/icons-material';
import { dishService } from '../api/dishService';
import { categoryService } from '../api/categoryService';

const Dishes = () => {
  const [dishes, setDishes] = useState([]);
  const [categories, setCategories] = useState([]);
  const [open, setOpen] = useState(false);
  const [openIngredients, setOpenIngredients] = useState(false);
  const [editMode, setEditMode] = useState(false);
  const [editId, setEditId] = useState(null);
  const [dishName, setDishName] = useState('');
  const [categoryId, setCategoryId] = useState('');
  const [selectedDish, setSelectedDish] = useState(null);
  const [ingredients, setIngredients] = useState([]);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const [dishesData, categoriesData] = await Promise.all([
        dishService.getAll(),
        categoryService.getAll(),
      ]);
      setDishes(dishesData);
      setCategories(categoriesData);
    } catch (error) {
      setError('Failed to load data');
    } finally {
      setLoading(false);
    }
  };

  const handleOpen = () => {
    setOpen(true);
    setError('');
    setEditMode(false);
    setDishName('');
    setCategoryId('');
  };

  const handleEdit = (dish) => {
    setOpen(true);
    setError('');
    setEditMode(true);
    setEditId(dish.dishId);
    setDishName(dish.dishName);
    setCategoryId(dish.categoryId);
  };

  const handleClose = () => {
    setOpen(false);
    setDishName('');
    setCategoryId('');
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');

    if (!dishName.trim() || !categoryId) {
      setError('All fields are required');
      return;
    }

    try {
      const dishData = {
        DishName: dishName,
        CategoryId: parseInt(categoryId),
      };

      if (editMode) {
        await dishService.update(editId, dishData);
        setSuccess('Dish updated successfully');
      } else {
        await dishService.create(dishData);
        setSuccess('Dish created successfully');
      }
      handleClose();
      loadData();
    } catch (error) {
      setError(editMode ? 'Failed to update dish' : 'Failed to create dish');
    }
  };

  const handleViewIngredients = async (dishId) => {
    try {
      const dishData = await dishService.getById(dishId);
      setSelectedDish(dishData);
      setIngredients(dishData.groceryItems || []);
      setOpenIngredients(true);
    } catch (error) {
      setError('Failed to load dish details');
    }
  };

  const handleDelete = async (id) => {
    if (!window.confirm('Are you sure you want to delete this dish?')) return;

    try {
      await dishService.delete(id);
      setSuccess('Dish deleted successfully');
      loadData();
    } catch (error) {
      setError('Failed to delete dish');
    }
  };

  const getCategoryName = (catId) => {
    const cat = categories.find((c) => c.categoryId === catId);
    return cat ? cat.categoryName : 'Unknown';
  };

  if (loading) {
    return <Container><Typography>Loading...</Typography></Container>;
  }

  return (
    <Container maxWidth="lg">
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <Typography variant="h4">Dishes</Typography>
        <Button
          variant="contained"
          startIcon={<AddIcon />}
          onClick={handleOpen}
        >
          Add Dish
        </Button>
      </Box>

      {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
      {success && <Alert severity="success" sx={{ mb: 2 }}>{success}</Alert>}

      <Grid container spacing={2}>
        {dishes.map((dish) => (
          <Grid item xs={12} sm={6} md={4} key={dish.dishId}>
            <Card>
              <CardContent>
                <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'start' }}>
                  <Typography variant="h6">{dish.dishName}</Typography>
                  <Chip
                    label={getCategoryName(dish.categoryId)}
                    size="small"
                    color="primary"
                  />
                </Box>
                <Box sx={{ mt: 2, display: 'flex', gap: 1 }}>
                  <Button
                    size="small"
                    onClick={() => handleViewIngredients(dish.dishId)}
                    variant="outlined"
                  >
                    View Ingredients
                  </Button>
                  <IconButton size="small" onClick={() => handleEdit(dish)} color="primary">
                    <EditIcon fontSize="small" />
                  </IconButton>
                  <IconButton size="small" onClick={() => handleDelete(dish.dishId)} color="error">
                    <DeleteIcon fontSize="small" />
                  </IconButton>
                </Box>
              </CardContent>
            </Card>
          </Grid>
        ))}
        {dishes.length === 0 && (
          <Grid item xs={12}>
            <Paper sx={{ p: 3, textAlign: 'center' }}>
              <Typography>No dishes found. Add your first dish!</Typography>
            </Paper>
          </Grid>
        )}
      </Grid>

      <Dialog open={open} onClose={handleClose} maxWidth="sm" fullWidth>
        <DialogTitle>{editMode ? 'Edit Dish' : 'Add Dish'}</DialogTitle>
        <DialogContent>
          <TextField
            autoFocus
            margin="dense"
            label="Dish Name"
            fullWidth
            variant="outlined"
            value={dishName}
            onChange={(e) => setDishName(e.target.value)}
            helperText="e.g., Pancakes, Grilled Chicken"
          />
          <TextField
            margin="dense"
            label="Category"
            select
            fullWidth
            variant="outlined"
            value={categoryId}
            onChange={(e) => setCategoryId(e.target.value)}
          >
            {categories.map((cat) => (
              <MenuItem key={cat.categoryId} value={cat.categoryId}>
                {cat.categoryName}
              </MenuItem>
            ))}
          </TextField>
        </DialogContent>
        <DialogActions>
          <Button onClick={handleClose}>Cancel</Button>
          <Button onClick={handleSubmit} variant="contained">
            {editMode ? 'Update' : 'Add'}
          </Button>
        </DialogActions>
      </Dialog>

      <Dialog open={openIngredients} onClose={() => setOpenIngredients(false)} maxWidth="md" fullWidth>
        <DialogTitle>
          {selectedDish?.dishName} - Ingredients
        </DialogTitle>
        <DialogContent>
          {selectedDish?.groceryItems && selectedDish.groceryItems.length > 0 ? (
            <>
              <TableContainer>
                <Table>
                  <TableHead>
                    <TableRow>
                      <TableCell>Ingredient</TableCell>
                      <TableCell>Quantity</TableCell>
                      <TableCell>Price</TableCell>
                      <TableCell>Total</TableCell>
                    </TableRow>
                  </TableHead>
                  <TableBody>
                    {selectedDish.groceryItems.map((item) => (
                      <TableRow key={item.groceryItemId}>
                        <TableCell>{item.itemName}</TableCell>
                        <TableCell>{item.quantity}</TableCell>
                        <TableCell>${item.price.toFixed(2)}</TableCell>
                        <TableCell>${item.totalPrice.toFixed(2)}</TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
              </TableContainer>
              <Box sx={{ mt: 2, p: 2, bgcolor: 'grey.100', borderRadius: 1 }}>
                <Typography variant="h6">
                  Total Cost: ${selectedDish.totalCost?.toFixed(2) || '0.00'}
                </Typography>
              </Box>
            </>
          ) : (
            <Typography>No ingredients added yet.</Typography>
          )}
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setOpenIngredients(false)}>Close</Button>
        </DialogActions>
      </Dialog>
    </Container>
  );
};

export default Dishes;
