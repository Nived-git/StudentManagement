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
    public class TeachersController : ControllerBase
    {
        private readonly ITeacherService _teacherService;

        public TeachersController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<Teacher>>>> GetAll([FromQuery] string? search = null)
        {
            var teachers = await _teacherService.GetAllTeachersAsync();
            
            if (!string.IsNullOrWhiteSpace(search))
            {
                teachers = teachers.Where(t => t.Name.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            
            return Ok(ApiResponse<IEnumerable<Teacher>>.Ok(teachers, "Teachers retrieved successfully."));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Teacher>>> GetById(int id)
        {
            var teacher = await _teacherService.GetTeacherByIdAsync(id);
            if (teacher == null) return NotFound(ApiResponse<Teacher>.Error($"Teacher with ID {id} not found."));
            
            return Ok(ApiResponse<Teacher>.Ok(teacher, "Teacher retrieved successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<Teacher>>> Create([FromBody] CreateTeacherRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ApiResponse<object>.Error("Invalid request payload."));
            
            var teacher = new Teacher
            {
                Name = request.Name,
                Email = request.Email,
                Age = request.Age,
                Specialization = request.Specialization,
                CreatedDate = DateTime.UtcNow
            };
            
            var createdTeacher = await _teacherService.AddTeacherAsync(teacher);
            
            var responseUrl = Url.Action(nameof(GetById), new { id = createdTeacher.Id });
            return Created(responseUrl, ApiResponse<Teacher>.Ok(createdTeacher, "Teacher created successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Update(int id, [FromBody] UpdateTeacherRequest request)
        {
            var existingTeacher = await _teacherService.GetTeacherByIdAsync(id);
            if (existingTeacher == null) return NotFound(ApiResponse<object>.Error($"Teacher with ID {id} not found."));

            existingTeacher.Name = request.Name;
            existingTeacher.Email = request.Email;
            existingTeacher.Age = request.Age;
            existingTeacher.Specialization = request.Specialization;

            await _teacherService.UpdateTeacherAsync(existingTeacher);
            
            return Ok(ApiResponse<object>.Ok(null, "Teacher updated successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            var existingTeacher = await _teacherService.GetTeacherByIdAsync(id);
            if (existingTeacher == null) return NotFound(ApiResponse<object>.Error($"Teacher with ID {id} not found."));

            await _teacherService.DeleteTeacherAsync(id);
            return Ok(ApiResponse<object>.Ok(null, "Teacher deleted successfully."));
        }
    }
}