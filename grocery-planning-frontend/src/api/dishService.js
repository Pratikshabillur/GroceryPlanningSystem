import api from './axiosConfig';

export const dishService = {
  getAll: async () => {
    const response = await api.get('/v1.0/dish');
    return response.data;
  },

  getById: async (id) => {
    const response = await api.get(`/v1.0/dish/${id}`);
    return response.data;
  },

  getByCategory: async (categoryId) => {
    const response = await api.get(`/v1.0/dish/category/${categoryId}`);
    return response.data;
  },

  create: async (dishData) => {
    const response = await api.post('/v1.0/dish', dishData);
    return response.data;
  },

  update: async (id, dishData) => {
    const response = await api.put(`/v1.0/dish/${id}`, dishData);
    return response.data;
  },

  delete: async (id) => {
    const response = await api.delete(`/v1.0/dish/${id}`);
    return response.data;
  },

  addGroceries: async (dishId, groceryData) => {
    const response = await api.post(`/v1.0/dish/${dishId}/groceries`, groceryData);
    return response.data;
  },
};
