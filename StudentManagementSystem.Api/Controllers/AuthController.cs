using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Api.Models;
using StudentManagementSystem.Api.Services;

namespace StudentManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse<AuthResponse>>> Register([FromBody] RegisterRequest request)
        {
            try
            {
                var response = await _authService.RegisterAsync(request);
                return Ok(ApiResponse<AuthResponse>.Ok(response, "Registration successful."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<AuthResponse>.Error(ex.Message));
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<AuthResponse>>> Login([FromBody] LoginRequest request)
        {
            try
            {
                var response = await _authService.LoginAsync(request);
                return Ok(ApiResponse<AuthResponse>.Ok(response, "Login successful."));
            }
            catch (Exception ex)
            {
                return Unauthorized(ApiResponse<AuthResponse>.Error(ex.Message));
            }
        }
    }
}
