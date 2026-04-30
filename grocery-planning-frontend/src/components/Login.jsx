import React, { useState } from 'react';
import {
  Container,
  Paper,
  TextField,
  Button,
  Typography,
  Box,
  Alert,
  Tabs,
  Tab,
  Link,
  Divider,
} from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import api from '../api/axiosConfig';

function TabPanel({ children, value, index }) {
  return (
    <div role="tabpanel" hidden={value !== index}>
      {value === index && <Box sx={{ pt: 3 }}>{children}</Box>}
    </div>
  );
}

const Login = () => {
  const [tabValue, setTabValue] = useState(0);
  const [loginData, setLoginData] = useState({ username: '', password: '' });
  const [registerData, setRegisterData] = useState({
    username: '',
    email: '',
    password: '',
  });
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const { login, register } = useAuth();
  const navigate = useNavigate();

  const handleLogin = async (e) => {
    e.preventDefault();
    setError('');
    try {
      console.log('Attempting login with:', { username: loginData.username });
      await login(loginData);
      navigate('/dashboard');
    } catch (err) {
      console.error('Login error:', err);
      let errorMessage = 'Login failed. Please check your credentials.';
      
      if (err.response) {
        console.error('Error response:', err.response);
        errorMessage = err.response.data || `Server error: ${err.response.status}`;
      } else if (err.request) {
        console.error('No response from server. Check if backend is running.');
        errorMessage = 'Cannot connect to server. Make sure backend is running at http://localhost:5013';
      } else {
        errorMessage = err.message;
      }
      
      setError(typeof errorMessage === 'string' ? errorMessage : 'Login failed. Please check your credentials.');
    }
  };

  const handleRegister = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    try {
      console.log('Attempting registration with:', { username: registerData.username, email: registerData.email });
      await register(registerData);
      setSuccess('Registration successful! Please login.');
      setRegisterData({ username: '', email: '', password: '' });
      setTabValue(0);
    } catch (err) {
      console.error('Registration error:', err);
      let errorMessage = 'Registration failed. Please try again.';
      
      if (err.response) {
        // Server responded with error
        console.error('Error response:', err.response);
        errorMessage = err.response.data || `Server error: ${err.response.status}`;
      } else if (err.request) {
        // Request made but no response
        console.error('No response from server. Check if backend is running.');
        errorMessage = 'Cannot connect to server. Make sure backend is running at http://localhost:5013';
      } else {
        // Error in request setup
        errorMessage = err.message;
      }
      
      setError(typeof errorMessage === 'string' ? errorMessage : 'Registration failed. Please try again.');
    }
  };

  return (
    <Container maxWidth="sm" sx={{ mt: 8 }}>
      <Paper elevation={3} sx={{ p: 4 }}>
        <Typography variant="h4" align="center" gutterBottom>
          Grocery Planning System
        </Typography>
        <Typography variant="subtitle1" align="center" color="text.secondary" gutterBottom>
          Plan your meals, track costs, and manage groceries
        </Typography>

        {error && <Alert severity="error" sx={{ mt: 2 }}>{error}</Alert>}
        {success && <Alert severity="success" sx={{ mt: 2 }}>{success}</Alert>}

        {error && error.includes('Cannot connect') && (
          <Box sx={{ mt: 2 }}>
            <Button
              variant="outlined"
              size="small"
              onClick={async () => {
                try {
                  setError('Testing connection...');
                  const response = await api.get('/user');
                  setError('Connection successful! Backend is running.');
                } catch (err) {
                  if (err.response) {
                    setError('Connection successful (401 is expected for protected endpoint). Backend is running!');
                  } else {
                    setError('Backend not reachable. Check if it is running on http://localhost:5013');
                  }
                }
              }}
            >
              Test Backend Connection
            </Button>
          </Box>
        )}

        <Box sx={{ borderBottom: 1, borderColor: 'divider', mt: 3 }}>
          <Tabs value={tabValue} onChange={(e, v) => setTabValue(v)} centered>
            <Tab label="Login" />
            <Tab label="Register" />
          </Tabs>
        </Box>

        <TabPanel value={tabValue} index={0}>
          <form onSubmit={handleLogin}>
            <TextField
              fullWidth
              label="Username"
              margin="normal"
              value={loginData.username}
              onChange={(e) => setLoginData({ ...loginData, username: e.target.value })}
              required
            />
            <TextField
              fullWidth
              label="Password"
              type="password"
              margin="normal"
              value={loginData.password}
              onChange={(e) => setLoginData({ ...loginData, password: e.target.value })}
              required
            />
            <Button
              fullWidth
              variant="contained"
              type="submit"
              sx={{ mt: 3, mb: 2 }}
              size="large"
            >
              Login
            </Button>
          </form>
        </TabPanel>

        <TabPanel value={tabValue} index={1}>
          <form onSubmit={handleRegister}>
            <TextField
              fullWidth
              label="Username"
              margin="normal"
              value={registerData.username}
              onChange={(e) => setRegisterData({ ...registerData, username: e.target.value })}
              required
            />
            <TextField
              fullWidth
              label="Email"
              type="email"
              margin="normal"
              value={registerData.email}
              onChange={(e) => setRegisterData({ ...registerData, email: e.target.value })}
              required
            />
            <TextField
              fullWidth
              label="Password"
              type="password"
              margin="normal"
              value={registerData.password}
              onChange={(e) => setRegisterData({ ...registerData, password: e.target.value })}
              required
            />
            <Button
              fullWidth
              variant="contained"
              type="submit"
              sx={{ mt: 3, mb: 2 }}
              size="large"
            >
              Register
            </Button>
          </form>
        </TabPanel>
      </Paper>
    </Container>
  );
};

export default Login;
