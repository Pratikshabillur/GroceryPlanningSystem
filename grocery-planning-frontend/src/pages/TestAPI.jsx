import React, { useEffect, useState } from 'react';
import { Container, Typography, Box, Alert, Button } from '@mui/material';
import api from '../api/axiosConfig';

const TestAPI = () => {
  const [results, setResults] = useState([]);
  const [error, setError] = useState('');

  const testEndpoint = async (name, url) => {
    try {
      console.log(`Testing ${name}...`);
      const response = await api.get(url);
      console.log(`${name} response:`, response.data);
      setResults(prev => [...prev, { name, status: 'Success', data: response.data }]);
    } catch (err) {
      console.error(`${name} error:`, err);
      setResults(prev => [...prev, { name, status: 'Error', error: err.message }]);
    }
  };

  const runTests = async () => {
    setResults([]);
    await testEndpoint('Categories', '/v1.0/category');
    await testEndpoint('Grocery Items', '/v1.0/groceryitem');
    await testEndpoint('Dishes', '/v1.0/dish');
  };

  useEffect(() => {
    runTests();
  }, []);

  return (
    <Container maxWidth="lg" sx={{ mt: 4 }}>
      <Typography variant="h4" gutterBottom>API Connection Test</Typography>
      <Button variant="contained" onClick={runTests} sx={{ mb: 2 }}>Re-run Tests</Button>
      
      {results.map((result, index) => (
        <Alert 
          key={index} 
          severity={result.status === 'Success' ? 'success' : 'error'} 
          sx={{ mb: 2 }}
        >
          <strong>{result.name}:</strong> {result.status}
          {result.status === 'Success' && (
            <Box sx={{ mt: 1 }}>
              <Typography variant="body2">
                Data: {JSON.stringify(result.data).substring(0, 200)}...
              </Typography>
            </Box>
          )}
          {result.status === 'Error' && (
            <Typography variant="body2">{result.error}</Typography>
          )}
        </Alert>
      ))}
    </Container>
  );
};

export default TestAPI;
