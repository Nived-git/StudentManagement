import React, { useEffect, useState } from 'react';
import { userService } from '../services/api';
import { Edit2, Trash2, Plus, Search } from 'lucide-react';
import { useAuth } from '../context/AuthContext';
import NavBar from './NavBar';

const TeacherList = ({ onEditTeacher, onAddTeacher }) => {
  const [teachers, setTeachers] = useState([]);
  const [filteredTeachers, setFilteredTeachers] = useState([]);
  const [searchQuery, setSearchQuery] = useState('');
  const [isLoading, setIsLoading] = useState(true);
  const { user } = useAuth();

  const canModify = user?.role === 'Admin';

  const fetchTeachers = async () => {
    setIsLoading(true);
    try {
      const data = await userService.getTeachers();
      setTeachers(data);
      setFilteredTeachers(data); // initialize filtered list
    } catch (error) {
      console.error('Failed to fetch teachers', error);
    } finally {
      setIsLoading(false);
    }
  };

  const filterTeachers = (teacherList, query) => {
    if (!query.trim()) {
      setFilteredTeachers(teacherList);
    } else {
      const lowerQuery = query.toLowerCase();
      const filtered = teacherList.filter(t =>
        t.name.toLowerCase().includes(lowerQuery) ||
        t.email.toLowerCase().includes(lowerQuery) ||
        t.specialization.toLowerCase().includes(lowerQuery)
      );
      setFilteredTeachers(filtered);
    }
  };

  const handleSearch = (e) => {
    const query = e.target.value;
    setSearchQuery(query);
    filterTeachers(teachers, query);
  };

  useEffect(() => {
    fetchTeachers();
  }, []);

  const handleDelete = async (id) => {
    if (window.confirm('Are you sure you want to delete this teacher?')) {
      try {
        await userService.deleteTeacher(id);
        fetchTeachers();
      } catch (error) {
        console.error("Failed to delete teacher", error);
        alert("Delete failed.");
      }
    }
  };

  return (
    <div className="fade-in">
      <NavBar hideAbout={true} />
      <div className="glass-panel">
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '2rem' }}>
          <h3>Teacher List</h3>
          {canModify && (
            <button className="btn btn-primary" onClick={onAddTeacher}>
              <Plus size={18} /> Add Teacher
            </button>
          )}
        </div>

        {/* Search bar */}
        <div style={{ marginBottom: '2rem', display: 'flex', alignItems: 'center' }}>
            <Search size={18} style={{ marginRight: '0.75rem', color: 'var(--text-muted)' }} />
            <input
              type="text"
              placeholder="Search teachers...."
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

        {isLoading ? (
          <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>Loading teachers...</div>
        ) : filteredTeachers.length === 0 ? (
          <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>
            No teachers found.
          </div>
        ) : (
          <div className="table-container">
            <table className="data-table">
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Email</th>
                  <th>Age</th>
                  <th>Specialization</th>
                  <th>Joined Date</th>
                  {canModify && <th>Actions</th>}
                </tr>
              </thead>
              <tbody>
                {filteredTeachers.map((teacher) => (
                  <tr key={teacher.id}>
                    <td style={{ fontWeight: 500, color: 'var(--text-main)' }}>{teacher.name}</td>
                    <td>{teacher.email}</td>
                    <td>{teacher.age}</td>
                    <td>
                      <span style={{
                        background: 'rgba(59, 130, 246, 0.1)',
                        color: 'var(--primary)',
                        padding: '0.25rem 0.75rem',
                        borderRadius: '999px',
                        fontSize: '0.75rem',
                        fontWeight: 600
                      }}>
                        {teacher.specialization}
                      </span>
                    </td>
                    <td>{new Date(teacher.createdDate).toLocaleDateString()}</td>
                    {canModify && (
                      <td>
                        <div className="actions-cell">
                          <button className="icon-btn edit" onClick={() => onEditTeacher(teacher)}>
                            <Edit2 size={16} />
                          </button>
                          <button className="icon-btn delete" onClick={() => handleDelete(teacher.id)}>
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

export default TeacherList;