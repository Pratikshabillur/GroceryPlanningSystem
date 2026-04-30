import api from './axiosConfig';

export const groceryItemService = {
  getAll: async () => {
    const response = await api.get('/v1.0/groceryitem');
    return response.data;
  },

  getById: async (id) => {
    const response = await api.get(`/v1.0/groceryitem/${id}`);
    return response.data;
  },

  create: async (itemData) => {
    const response = await api.post('/v1.0/groceryitem', itemData);
    return response.data;
  },

  update: async (id, itemData) => {
    const response = await api.put(`/v1.0/groceryitem/${id}`, itemData);
    return response.data;
  },

  delete: async (id) => {
    const response = await api.delete(`/v1.0/groceryitem/${id}`);
    return response.data;
  },
};
