import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router';
import { isAdmin } from '../lib/auth';
import './Navbar.css';

export function Navbar() {
  const [isLoggedIn, setIsLoggedIn] = useState<boolean>(() => !!localStorage.getItem('token'));
  const navigate = useNavigate();

  useEffect(() => {
    setIsLoggedIn(!!localStorage.getItem('token'));
  }, []);

  const handleLogout = () => {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    navigate('/');
  };

  if (!isLoggedIn) return null;

  return (
    <nav className="navbar">
      <div className="navbar-brand">MyProject</div>
      <div className="navbar-links">
        <Link to="/rooms" className="navbar-link">Rooms</Link>
        <Link to="/bookings" className="navbar-link">Bookings</Link>
        {isAdmin() && (
          <Link to="/admin" className="navbar-link">Admin</Link>
        )}
        <button className="navbar-link navbar-logout" onClick={handleLogout}>
          Logout
        </button>
      </div>
    </nav>
  );
}
