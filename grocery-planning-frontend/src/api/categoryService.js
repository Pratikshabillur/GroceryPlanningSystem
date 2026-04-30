import api from './axiosConfig';

export const categoryService = {
  getAll: async () => {
    console.log('Fetching categories...');
    const response = await api.get('/v1.0/category');
    console.log('Categories response:', response.data);
    return response.data;
  },

  getWithDishes: async () => {
    const response = await api.get('/v1.0/category/with-dishes');
    return response.data;
  },

  create: async (categoryData) => {
    console.log('Creating category:', categoryData);
    const response = await api.post('/v1.0/category', categoryData);
    console.log('Create response:', response.data);
    return response.data;
  },
};
