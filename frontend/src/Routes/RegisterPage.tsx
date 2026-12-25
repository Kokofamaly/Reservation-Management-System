import { useMutation } from '@tanstack/react-query';
import { useState } from 'react';
import { useNavigate, Link } from 'react-router';
import { apiFetch } from '../api/client';
import { useToast } from '../components/Toast';
import { storeAuth } from '../lib/auth';
import type { AuthResponse } from '../types/auth';
import './RegisterPage.css';

export function RegisterPage() {
  const [name, setName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const navigate = useNavigate();
  const { addToast } = useToast();

  const registerMutation = useMutation({
    mutationFn: async () => {
      return apiFetch<AuthResponse>('/auth/register', {
        method: 'POST',
        body: JSON.stringify({ name, email, password }),
      });
    },
    onSuccess: (data) => {
      storeAuth(data.token, data.user);
      navigate('/rooms');
    },
    onError: (err) => {
      const message = err instanceof Error ? err.message : 'Registration failed';
      addToast(message);
    },
  });

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    registerMutation.mutate();
  };

  return (
    <div className="register-page">
      <div className="register-card">
        <h2>Create account</h2>
        <form onSubmit={handleSubmit} className="register-form">
          <div className="form-group">
            <label className="form-label">Name</label>
            <input
              type="text"
              className="form-input"
              placeholder="Name"
              value={name}
              onChange={(e) => setName(e.target.value)}
              required
            />
          </div>
          <div className="form-group">
            <label className="form-label">Email</label>
            <input
              type="email"
              className="form-input"
              placeholder="Email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />
          </div>
          <div className="form-group">
            <label className="form-label">Password</label>
            <input
              type="password"
              className="form-input"
              placeholder="Password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
            />
          </div>
          <button type="submit" className="btn btn-primary" disabled={registerMutation.isPending}>
            {registerMutation.isPending ? 'Creating...' : 'Create account'}
          </button>
        </form>
        <Link to="/login" className="back-link">
          Already have an account? Sign in
        </Link>
      </div>
    </div>
  );
}
