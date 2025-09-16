

namespace Task_Simple_E_Commerce_API.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<string> AddRoleAsync(AddRoleDto model);
        
    }
}