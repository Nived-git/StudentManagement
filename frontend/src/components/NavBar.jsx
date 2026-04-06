import React from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { LogOut } from 'lucide-react';

const NavBar = ({ hideAbout = false }) => {
  const { user, logout } = useAuth();

  const handleAboutClick = (e) => {
    e.preventDefault();
    const aboutSection = document.getElementById('about');
    if (aboutSection) {
      aboutSection.scrollIntoView({ behavior: 'smooth' });
    }
  };

  return (
    <nav className="navbar">
      <div className="nav-left">
        <Link to="/" style={{ textDecoration: 'none' }}>
          <h1 className="navbar-brand">Student Management System</h1>
        </Link>
      </div>
      <ul className="nav-menu">
        <li><Link to="/" className="nav-link">Home</Link></li>
        {!hideAbout && <li><a href="#about" onClick={handleAboutClick} className="nav-link">About Us</a></li>}
        
        {!user ? (
          <>
            <li><Link to="/register" className="nav-link">Register</Link></li>
            <li><Link to="/login" className="nav-link">Login</Link></li>
          </>
        ) : (
          <>
            <li><span className="nav-user">Welcome, {user.username}</span></li>
            <li><Link to="/dashboard" className="nav-link">Dashboard</Link></li>
            <li>
              <button onClick={logout} className="nav-link logout-btn">
                <LogOut size={16} /> Logout
              </button>
            </li>
          </>
        )}
      </ul>
    </nav>
  );
};

export default NavBar;
