import React, { useEffect, useState } from 'react';
import { studentService } from '../services/api';
import { Edit2, Trash2, Plus, Search } from 'lucide-react';
import { useAuth } from '../context/AuthContext';
import NavBar from './NavBar';

const StudentList = ({ onEdit, onAdd }) => {
  const [students, setStudents] = useState([]);
  const [filteredStudents, setFilteredStudents] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [searchQuery, setSearchQuery] = useState('');
  const { user, logout } = useAuth();

  const canModify = user?.role === 'Admin' || user?.role === 'Teacher';
  const isStudent = user?.role === 'Student';

  const fetchStudents = async (query = '') => {
    setIsLoading(true);
    try {
      const data = await studentService.getAll(query);
      setStudents(data);
      filterStudents(data, query);
    } catch (error) {
      console.error("Failed to fetch students", error);
    } finally {
      setIsLoading(false);
    }
  };

  const filterStudents = (studentList, query) => {
    if (isStudent) {
      const filtered = studentList.filter(s =>
        s.email.toLowerCase() === user.email.toLowerCase()
      );
      setFilteredStudents(filtered);
      return;
    }

    if (!query.trim()) {
      setFilteredStudents(studentList);
    } else {
      const lowerQuery = query.toLowerCase();
      const filtered = studentList.filter(s =>
        s.name.toLowerCase().includes(lowerQuery) ||
        s.email.toLowerCase().includes(lowerQuery) ||
        s.course.toLowerCase().includes(lowerQuery)
      );
      setFilteredStudents(filtered);
    }
  };

  const handleSearch = (e) => {
    const query = e.target.value;
    setSearchQuery(query);
    filterStudents(students, query);
  };

  useEffect(() => {
    fetchStudents();
  }, []);

  const handleDelete = async (id) => {
    if (window.confirm('Are you sure you want to delete this student?')) {
      try {
        await studentService.delete(id);
        fetchStudents(searchQuery);
      } catch (error) {
        console.error("Failed to delete student", error);
        alert("Delete failed.");
      }
    }
  };

  return (
    <div className="fade-in">
      <NavBar hideAbout={true} />

      <div className="glass-panel">
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '2rem' }}>
          <h3>{isStudent ? 'My Details' : 'Enrolled Students'}</h3>
          {canModify && (
            <button className="btn btn-primary" onClick={onAdd}>
              <Plus size={18} /> Add Student
            </button>
          )}
        </div>

        {!isStudent && (
          <div style={{ marginBottom: '2rem', display: 'flex', alignItems: 'center' }}>
            <Search size={18} style={{ marginRight: '0.75rem', color: 'var(--text-muted)' }} />
            <input
              type="text"
              placeholder="Search students by name, email, or course..."
              value={searchQuery}
              onChange={handleSearch}
              style={{
                flex: 1,
                padding: '0.75rem 1rem',
                borderRadius: '8px',
                border: '2px solid var(--border-color)',
                backgroundColor: 'var(--bg-secondary)',
                color: 'var(--text-main)',
                fontSize: '1rem',
                fontFamily: 'inherit'
              }}
            />
          </div>
        )}

        {isLoading ? (
          <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>Loading students...</div>
        ) : filteredStudents.length === 0 ? (
          <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>
            {isStudent
              ? 'Your student record was not found.'
              : students.length === 0
                ? 'No students found. Add your first student!'
                : 'No students match your search.'}
          </div>
        ) : (
          <div className="table-container">
            <table className="data-table">
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Email</th>
                  <th>Age</th>
                  <th>Course</th>
                  <th>Enrolled Date</th>
                  {canModify && <th>Actions</th>}
                </tr>
              </thead>
              <tbody>
                {filteredStudents.map(student => (
                  <tr key={student.id}>
                    <td style={{ fontWeight: 500, color: 'var(--text-main)' }}>{student.name}</td>
                    <td>{student.email}</td>
                    <td>{student.age}</td>
                    <td><span style={{ 
                      background: 'rgba(59, 130, 246, 0.1)', 
                      color: 'var(--primary)', 
                      padding: '0.25rem 0.75rem', 
                      borderRadius: '999px',
                      fontSize: '0.75rem',
                      fontWeight: 600
                    }}>{student.course}</span></td>
                    <td>{new Date(student.createdDate).toLocaleDateString()}</td>
                    {canModify && (
                      <td>
                        <div className="actions-cell">
                          <button className="icon-btn edit" onClick={() => onEdit(student)}>
                            <Edit2 size={16} />
                          </button>
                          <button className="icon-btn delete" onClick={() => handleDelete(student.id)}>
                            <Trash2 size={16} />
                          </button>
                        </div>
                      </td>
                    )}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  );
};

export default StudentList;
