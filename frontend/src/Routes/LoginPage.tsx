import { useMutation } from '@tanstack/react-query';
import { useState } from 'react';
import { useNavigate } from 'react-router';
import { apiFetch } from '../api/client';
import { useToast } from '../components/Toast';
import { storeAuth } from '../lib/auth';
import type { AuthResponse } from '../types/auth';
import './LoginPage.css';

export function LoginPage() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const navigate = useNavigate();
  const { addToast } = useToast();

  const loginMutation = useMutation({
    mutationFn: async () => {
      return apiFetch<AuthResponse>('/auth/login', {
        method: 'POST',
        body: JSON.stringify({ email, password }),
      });
    },
    onSuccess: (data) => {
      storeAuth(data.token, data.user);
      navigate('/');
    },
    onError: (err) => {
      const message = err instanceof Error ? err.message : 'Login failed';
      setError(message);
      addToast(message);
    },
  });

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    loginMutation.mutate();
  };

  return (
    <div className="login-page">
      <div className="login-card">
        <h2>Sign in</h2>
        {error && <div className="error-text">{error}</div>}
        <form onSubmit={handleSubmit} className="login-form">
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
          <button type="submit" className="btn btn-primary" disabled={loginMutation.isPending}>
            {loginMutation.isPending ? 'Signing in...' : 'Sign in'}
          </button>
        </form>
        <a href="/" className="back-link" onClick={(e) => { e.preventDefault(); navigate('/'); }}>
          Back to home
        </a>
      </div>
    </div>
  );
}
