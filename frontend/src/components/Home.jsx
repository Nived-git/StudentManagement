import React from 'react';
import NavBar from './NavBar';
import '../styles/Home.css';

export default function Home() {
  return (
    <div className="home-container">
      <NavBar hideAbout={false} />

      {/* Hero Section */}
      <section className="hero">
        <div className="hero-content">
          <h2>Welcome to Student Management System</h2>
          <p>Manage student information efficiently with our powerful platform</p>
        </div>
      </section>

      {/* About Us Section */}
      <section className="about" id="about">
        <h2>About Us</h2>
        <div className="about-content">
          <div className="about-card">
            <h3>Efficient Management</h3>
            <p>Manage student records, courses, and enrollments with ease. Our intuitive interface makes it simple for admins and teachers to handle all student-related operations.</p>
          </div>
          <div className="about-card">
            <h3>Secure & Reliable</h3>
            <p>Built with modern security practices including JWT authentication and role-based access control. Your data is safe with us.</p>
          </div>
          <div className="about-card">
            <h3>Role-Based Access</h3>
            <p>Different roles (Admin, Teacher, Student) have different access levels. Admins can manage all data, Teachers can manage student records, and Students can view their information.</p>
          </div>
        </div>
      </section>

      {/* Footer */}
      <footer className="footer">
        <p>&copy; 2026 Student Management System. All rights reserved.</p>
      </footer>
    </div>
  );
}
