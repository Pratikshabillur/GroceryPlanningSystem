import api from './axiosConfig';

export const authService = {
  register: async (userData) => {
    // Convert camelCase to PascalCase for backend
    const requestData = {
      Username: userData.username,
      Email: userData.email,
      Password: userData.password
    };
    const response = await api.post('/user/register', requestData);
    return response.data;
  },

  login: async (credentials) => {
    // Convert camelCase to PascalCase for backend
    const requestData = {
      Username: credentials.username,
      Password: credentials.password
    };
    const response = await api.post('/auth/login', requestData);
    if (response.data.token) {
      localStorage.setItem('token', response.data.token);
    }
    return response.data;
  },

  logout: () => {
    localStorage.removeItem('token');
  },

  getToken: () => {
    return localStorage.getItem('token');
  },

  isAuthenticated: () => {
    return !!localStorage.getItem('token');
  },
};
