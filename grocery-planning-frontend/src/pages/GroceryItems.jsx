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
} from '@mui/material';
import {
  Add as AddIcon,
  Edit as EditIcon,
  Delete as DeleteIcon,
  AttachMoney,
} from '@mui/icons-material';
import { groceryItemService } from '../api/groceryItemService';

const GroceryItems = () => {
  const [items, setItems] = useState([]);
  const [open, setOpen] = useState(false);
  const [editMode, setEditMode] = useState(false);
  const [editId, setEditId] = useState(null);
  const [itemName, setItemName] = useState('');
  const [price, setPrice] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadItems();
  }, []);

  const loadItems = async () => {
    try {
      const data = await groceryItemService.getAll();
      setItems(data);
    } catch (error) {
      setError('Failed to load grocery items');
    } finally {
      setLoading(false);
    }
  };

  const handleOpen = () => {
    setOpen(true);
    setError('');
    setEditMode(false);
    setItemName('');
    setPrice('');
  };

  const handleEdit = (item) => {
    setOpen(true);
    setError('');
    setEditMode(true);
    setEditId(item.groceryItemId);
    setItemName(item.itemName);
    setPrice(item.price);
  };

  const handleClose = () => {
    setOpen(false);
    setItemName('');
    setPrice('');
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');

    if (!itemName.trim() || !price) {
      setError('All fields are required');
      return;
    }

    try {
      const itemData = {
        ItemName: itemName,
        Price: parseFloat(price),
      };

      if (editMode) {
        await groceryItemService.update(editId, itemData);
        setSuccess('Grocery item updated successfully');
      } else {
        await groceryItemService.create(itemData);
        setSuccess('Grocery item created successfully');
      }
      handleClose();
      loadItems();
    } catch (error) {
      setError(editMode ? 'Failed to update item' : 'Failed to create item');
    }
  };

  const handleDelete = async (id) => {
    if (!window.confirm('Are you sure you want to delete this item?')) return;

    try {
      await groceryItemService.delete(id);
      setSuccess('Item deleted successfully');
      loadItems();
    } catch (error) {
      setError('Failed to delete item');
    }
  };

  if (loading) {
    return <Container><Typography>Loading...</Typography></Container>;
  }

  return (
    <Container maxWidth="lg">
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <Typography variant="h4">Grocery Items</Typography>
        <Button
          variant="contained"
          startIcon={<AddIcon />}
          onClick={handleOpen}
        >
          Add Grocery Item
        </Button>
      </Box>

      {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
      {success && <Alert severity="success" sx={{ mb: 2 }}>{success}</Alert>}

      <Paper>
        <TableContainer>
          <Table>
            <TableHead>
              <TableRow>
                <TableCell>ID</TableCell>
                <TableCell>Item Name</TableCell>
                <TableCell>Price</TableCell>
                <TableCell align="right">Actions</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {items.map((item) => (
                <TableRow key={item.groceryItemId}>
                  <TableCell>{item.groceryItemId}</TableCell>
                  <TableCell>{item.itemName}</TableCell>
                  <TableCell>
                    <Box sx={{ display: 'flex', alignItems: 'center', gap: 0.5 }}>
                      <AttachMoney fontSize="small" />
                      {item.price.toFixed(2)}
                    </Box>
                  </TableCell>
                  <TableCell align="right">
                    <IconButton onClick={() => handleEdit(item)} color="primary">
                      <EditIcon />
                    </IconButton>
                    <IconButton onClick={() => handleDelete(item.groceryItemId)} color="error">
                      <DeleteIcon />
                    </IconButton>
                  </TableCell>
                </TableRow>
              ))}
              {items.length === 0 && (
                <TableRow>
                  <TableCell colSpan={4} align="center">
                    No grocery items found. Add your first item with price!
                  </TableCell>
                </TableRow>
              )}
            </TableBody>
          </Table>
        </TableContainer>
      </Paper>

      <Paper sx={{ mt: 3, p: 3 }}>
        <Typography variant="h6" gutterBottom>
          Price Tracking
        </Typography>
        <Typography variant="body2" color="text.secondary">
          Track market prices for ingredients. This helps calculate:
        </Typography>
        <Box sx={{ mt: 2 }}>
          <Typography variant="body2">• Individual ingredient costs</Typography>
          <Typography variant="body2">• Total dish costs (Quantity × Price)</Typography>
          <Typography variant="body2">• Meal plan expenses</Typography>
        </Box>
      </Paper>

      <Dialog open={open} onClose={handleClose} maxWidth="sm" fullWidth>
        <DialogTitle>{editMode ? 'Edit Grocery Item' : 'Add Grocery Item'}</DialogTitle>
        <DialogContent>
          <TextField
            autoFocus
            margin="dense"
            label="Item Name"
            fullWidth
            variant="outlined"
            value={itemName}
            onChange={(e) => setItemName(e.target.value)}
            helperText="e.g., Flour, Milk, Eggs"
          />
          <TextField
            margin="dense"
            label="Price"
            type="number"
            fullWidth
            variant="outlined"
            value={price}
            onChange={(e) => setPrice(e.target.value)}
            helperText="Market price per unit"
            InputProps={{
              startAdornment: <AttachMoney fontSize="small" sx={{ mr: 0.5 }} />,
            }}
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={handleClose}>Cancel</Button>
          <Button onClick={handleSubmit} variant="contained">
            {editMode ? 'Update' : 'Add'}
          </Button>
        </DialogActions>
      </Dialog>
    </Container>
  );
};

export default GroceryItems;
