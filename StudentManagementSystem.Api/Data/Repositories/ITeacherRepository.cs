using System.Collections.Generic;
using System.Threading.Tasks;
using StudentManagementSystem.Api.Models;

namespace StudentManagementSystem.Api.Data.Repositories
{
    public interface ITeacherRepository
    {
        Task<IEnumerable<Teacher>> GetAllAsync();
        Task<Teacher> GetByIdAsync(int id);
        Task<Teacher> AddAsync(Teacher teacher);
        Task UpdateAsync(Teacher teacher);
        Task DeleteAsync(int id);
    }
}