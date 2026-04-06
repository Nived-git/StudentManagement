using System.Collections.Generic;
using System.Threading.Tasks;
using StudentManagementSystem.Api.Data.Repositories;
using StudentManagementSystem.Api.Models;

namespace StudentManagementSystem.Api.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly ITeacherRepository _repository;

        public TeacherService(ITeacherRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Teacher>> GetAllTeachersAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Teacher> GetTeacherByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Teacher> AddTeacherAsync(Teacher teacher)
        {
            return await _repository.AddAsync(teacher);
        }

        public async Task UpdateTeacherAsync(Teacher teacher)
        {
            await _repository.UpdateAsync(teacher);
        }

        public async Task DeleteTeacherAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}