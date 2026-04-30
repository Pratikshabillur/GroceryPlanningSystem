import api from './axiosConfig';

export const planService = {
  getPlanByUserAndDate: async (userId, date) => {
    const response = await api.get(`/v1.0/plan/user/${userId}/date/${date}`);
    return response.data;
  },

  getPlansByUser: async (userId) => {
    const response = await api.get(`/v1.0/plan/user/${userId}`);
    return response.data;
  },

  create: async (planData) => {
    const response = await api.post('/v1.0/plan', planData);
    return response.data;
  },

  delete: async (planId) => {
    const response = await api.delete(`/v1.0/plan/${planId}`);
    return response.data;
  },
};
