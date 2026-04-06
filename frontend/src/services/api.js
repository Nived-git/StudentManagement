import axios from 'axios';

const API_URL = 'http://localhost:5144/api';

const api = axios.create({
  baseURL: API_URL,
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export const authService = {
  login: async (email, password) => {
    const response = await api.post('/auth/login', { email, password });
    const payload = response.data.data;
    if (payload && payload.token) {
      localStorage.setItem('token', payload.token);
      localStorage.setItem('user', JSON.stringify({ email: payload.email, username: payload.username, role: payload.role }));
    }
    return payload;
  },
  register: async (username, email, password, role = 'Student') => {
    const response = await api.post('/auth/register', { username, email, password, role });
    const payload = response.data.data;
    if (payload && payload.token) {
      localStorage.setItem('token', payload.token);
      localStorage.setItem('user', JSON.stringify({ email: payload.email, username: payload.username, role: payload.role }));
    }
    return payload;
  },
  logout: () => {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
  },
  getCurrentUser: () => {
    const userStr = localStorage.getItem('user');
    if (userStr) return JSON.parse(userStr);
    return null;
  }
};

export const studentService = {
  getAll: async (search = null) => {
    const response = await api.get('/students', { params: { search } });
    return response.data.data;
  },
  getById: async (id) => {
    const response = await api.get(`/students/${id}`);
    return response.data.data;
  },
  create: async (student) => {
    const response = await api.post('/students', student);
    return response.data.data;
  },
  update: async (id, student) => {
    const response = await api.put(`/students/${id}`, student);
    return response.data.data;
  },
  delete: async (id) => {
    const response = await api.delete(`/students/${id}`);
    return response.data.data;
  }
};


export const teacherService = {
  getAll: async (search = null) => {
    const response = await api.get('/teachers', { params: { search } });
    return response.data.data;
  },
  getById: async (id) => {
    const response = await api.get(`/teachers/${id}`);
    return response.data.data;
  },
  create: async (teacher) => {
    const response = await api.post('/teachers', teacher);
    return response.data.data;
  },
  update: async (id, teacher) => {
    const response = await api.put(`/teachers/${id}`, teacher);
    return response.data.data;
  },
  delete: async (id) => {
    const response = await api.delete(`/teachers/${id}`);
    return response.data.data;
  }
};

export const userService = {
  getAll: async (role = null) => {
    const response = await api.get('/users', { params: { role } });
    return response.data.data;
  },
  getTeachers: async () => {
    const response = await api.get('/teachers');
    return response.data.data;
  }
};

export default api;
