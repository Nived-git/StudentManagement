using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Api.Data;
using StudentManagementSystem.Api.Models;

namespace StudentManagementSystem.Api.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserResponse>>>> GetAll([FromQuery] string? role = null)
        {
            var query = _context.Users.Include(u => u.Role).AsQueryable();

            if (!string.IsNullOrWhiteSpace(role))
            {
                query = query.Where(u => u.Role.Name.Equals(role, StringComparison.OrdinalIgnoreCase));
            }

            var users = await query
                .Select(u => new UserResponse
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    Role = u.Role.Name
                })
                .ToListAsync();

            return Ok(ApiResponse<IEnumerable<UserResponse>>.Ok(users, "Users retrieved successfully."));
        }

        [HttpGet("teachers")]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserResponse>>>> GetTeachers()
        {
            var teachers = await _context.Users
                .Include(u => u.Role)
                .Where(u => u.Role.Name.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                .Select(u => new UserResponse
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    Role = u.Role.Name
                })
                .ToListAsync();

            return Ok(ApiResponse<IEnumerable<UserResponse>>.Ok(teachers, "Teachers retrieved successfully."));
        }
    }
}
