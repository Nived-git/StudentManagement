using System.Collections.Generic;
using System.Threading.Tasks;
using StudentManagementSystem.Api.Models;

namespace StudentManagementSystem.Api.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllStudentsAsync();
        Task<Student> GetStudentByIdAsync(int id);
        Task<Student> AddStudentAsync(Student student);
        Task UpdateStudentAsync(Student student);
        Task DeleteStudentAsync(int id);
    }
}
