using System.Collections.Generic;
using System.Threading.Tasks;
using StudentManagementSystem.Api.Models;

namespace StudentManagementSystem.Api.Data.Repositories
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAllAsync();
        Task<Student> GetByIdAsync(int id);
        Task<Student> AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DeleteAsync(int id);
    }
}
