using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Api.Models;
using StudentManagementSystem.Api.Services;

namespace StudentManagementSystem.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<Student>>>> GetAll([FromQuery] string? search = null)
        {
            var students = await _studentService.GetAllStudentsAsync();
            
            if (!string.IsNullOrWhiteSpace(search))
            {
                students = students.Where(s => s.Name.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            
            return Ok(ApiResponse<IEnumerable<Student>>.Ok(students, "Students retrieved successfully."));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Student>>> GetById(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null) return NotFound(ApiResponse<Student>.Error($"Student with ID {id} not found."));
            
            return Ok(ApiResponse<Student>.Ok(student, "Student retrieved successfully."));
        }

        [Authorize(Roles = "Admin,Teacher")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<Student>>> Create([FromBody] CreateStudentRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ApiResponse<object>.Error("Invalid request payload."));

            var student = new Student
            {
                Name = request.Name,
                Email = request.Email,
                Age = request.Age,
                Course = request.Course,
                CreatedDate = DateTime.UtcNow
            };
            
            var createdStudent = await _studentService.AddStudentAsync(student);
            
            var responseUrl = Url.Action(nameof(GetById), new { id = createdStudent.Id });
            return Created(responseUrl, ApiResponse<Student>.Ok(createdStudent, "Student created successfully."));
        }

        [Authorize(Roles = "Admin,Teacher")]
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Update(int id, [FromBody] UpdateStudentRequest request)
        {
            var existingStudent = await _studentService.GetStudentByIdAsync(id);
            if (existingStudent == null) return NotFound(ApiResponse<object>.Error($"Student with ID {id} not found."));

            existingStudent.Name = request.Name;
            existingStudent.Email = request.Email;
            existingStudent.Age = request.Age;
            existingStudent.Course = request.Course;

            await _studentService.UpdateStudentAsync(existingStudent);
            
            return Ok(ApiResponse<object>.Ok(null, "Student updated successfully."));
        }

        [Authorize(Roles = "Admin,Teacher")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            var existingStudent = await _studentService.GetStudentByIdAsync(id);
            if (existingStudent == null) return NotFound(ApiResponse<object>.Error($"Student with ID {id} not found."));

            await _studentService.DeleteStudentAsync(id);
            return Ok(ApiResponse<object>.Ok(null, "Student deleted successfully."));
        }
    }
}
