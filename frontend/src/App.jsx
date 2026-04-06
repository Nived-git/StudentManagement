import React, { useState, useEffect } from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate, useLocation } from 'react-router-dom';
import { AuthProvider, useAuth } from './context/AuthContext';
import Home from './components/Home';
import Login from './components/Login';
import Register from './components/Register';
import StudentList from './components/StudentList';
import TeacherList from './components/TeacherList';
import StudentForm from './components/StudentForm';
import TeacherForm from './components/TeacherForm';

const ProtectedRoute = ({ children }) => {
  const { user } = useAuth();
  if (!user) return <Navigate to="/login" />;
  return children;
};

const Dashboard = () => {
  const { user } = useAuth();
  const location = useLocation();

  // Reset to card layout when clicking Dashboard from NavBar
  const urlView = new URLSearchParams(location.search).get("view");
  const [currentView, setCurrentView] = useState("cards");

  useEffect(() => {
    if (urlView === "cards") {
      setCurrentView("cards");
    }
  }, [urlView]);

  const [editingStudent, setEditingStudent] = useState(null);
  const [editingTeacher, setEditingTeacher] = useState(null);

  const isAdmin = user?.role === "Admin";
  const isTeacher = user?.role === "Teacher";
  const isStudent = user?.role === "Student";

  // ---------------- STUDENT HANDLERS ----------------
  const handleEditStudent = (student) => {
    setEditingStudent(student);
    setCurrentView("studentForm");
  };

  const handleStudentSaved = () => {
    setCurrentView(isAdmin ? "students" : "myStudentProfile");
  };

  const handleStudentCancel = () => {
    setCurrentView(isAdmin ? "students" : "myStudentProfile");
  };

  // ---------------- TEACHER HANDLERS ----------------
  const handleEditTeacher = (teacher) => {
    setEditingTeacher(teacher);
    setCurrentView("teacherForm");
  };

  const handleTeacherSaved = () => {
    setCurrentView(isAdmin ? "teachers" : "myTeacherProfile");
  };

  const handleTeacherCancel = () => {
    setCurrentView(isAdmin ? "teachers" : "myTeacherProfile");
  };

  return (
    <div className="app-container">

      {/* ---------------- STUDENT DASHBOARD ---------------- */}
      {isStudent && currentView === "cards" && (
        <div className="glass-panel" style={{ padding: "2rem" }}>
          <h2 style={{ marginBottom: "1.5rem" }}>Student Dashboard</h2>

          <div style={{
            display: "grid",
            gridTemplateColumns: "repeat(auto-fit, minmax(260px, 1fr))",
            gap: "1.5rem"
          }}>
            <button
              className="dashboard-card"
              onClick={() => setCurrentView("myStudentProfile")}
            >
              <h3>My Profile</h3>
              <p>View your student details.</p>
            </button>
          </div>
        </div>
      )}

      {isStudent && currentView === "myStudentProfile" && (
        <StudentList
          studentEmail={user.email}
          onEdit={handleEditStudent}
        />
      )}

      {isStudent && currentView === "studentForm" && (
        <StudentForm
          student={editingStudent}
          onSaved={handleStudentSaved}
          onCancel={handleStudentCancel}
        />
      )}

      {/* ---------------- TEACHER DASHBOARD ---------------- */}
      {isTeacher && currentView === "cards" && (
        <div className="glass-panel" style={{ padding: "2rem" }}>
          <h2 style={{ marginBottom: "1.5rem" }}>Teacher Dashboard</h2>

          <div style={{
            display: "grid",
            gridTemplateColumns: "repeat(auto-fit, minmax(260px, 1fr))",
            gap: "1.5rem"
          }}>
            <button className="dashboard-card" onClick={() => setCurrentView("students")}>
              <h3>Students</h3>
              <p>View all students.</p>
            </button>

            <button className="dashboard-card secondary" onClick={() => setCurrentView("myTeacherProfile")}>
              <h3>My Profile</h3>
              <p>View and update your teacher details.</p>
            </button>
          </div>
        </div>
      )}

      {isTeacher && currentView === "myTeacherProfile" && (
        <TeacherList
          teacherEmail={user.email}
          onEditTeacher={handleEditTeacher}
        />
      )}

      {isTeacher && currentView === "teacherForm" && (
        <TeacherForm
          teacher={editingTeacher}
          onSaved={handleTeacherSaved}
          onCancel={handleTeacherCancel}
        />
      )}

      {isTeacher && currentView === "students" && (
        <StudentList />
      )}

      {/* ---------------- ADMIN DASHBOARD ---------------- */}
      {isAdmin && currentView === "cards" && (
        <div className="glass-panel" style={{ padding: "2rem" }}>
          <h2 style={{ marginBottom: "1.5rem" }}>Admin Dashboard</h2>

          <div style={{
            display: "grid",
            gridTemplateColumns: "repeat(auto-fit, minmax(260px, 1fr))",
            gap: "1.5rem"
          }}>
            <button className="dashboard-card" onClick={() => setCurrentView("students")}>
              <h3>Students</h3>
              <p>Manage all students.</p>
            </button>

            <button className="dashboard-card secondary" onClick={() => setCurrentView("teachers")}>
              <h3>Teachers</h3>
              <p>Manage all teachers.</p>
            </button>
          </div>
        </div>
      )}

      {isAdmin && currentView === "students" && (
        <StudentList
          onEdit={handleEditStudent}
        />
      )}

      {isAdmin && currentView === "teachers" && (
        <TeacherList
          onEditTeacher={handleEditTeacher}
        />
      )}

      {isAdmin && currentView === "studentForm" && (
        <StudentForm
          student={editingStudent}
          onSaved={handleStudentSaved}
          onCancel={handleStudentCancel}
        />
      )}

      {isAdmin && currentView === "teacherForm" && (
        <TeacherForm
          teacher={editingTeacher}
          onSaved={handleTeacherSaved}
          onCancel={handleTeacherCancel}
        />
      )}

    </div>
  );
};

function App() {
  return (
    <AuthProvider>
      <Router>
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/login" element={<Login />} />
          <Route path="/register/:role" element={<Register />} />
          <Route path="/register" element={<Register />} />

          <Route
            path="/dashboard"
            element={
              <ProtectedRoute>
                <Dashboard />
              </ProtectedRoute>
            }
          />
        </Routes>
      </Router>
    </AuthProvider>
  );
}

export default App;