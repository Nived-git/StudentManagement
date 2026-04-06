using System.Threading.Tasks;
using StudentManagementSystem.Api.Models;

namespace StudentManagementSystem.Api.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
    }
}
