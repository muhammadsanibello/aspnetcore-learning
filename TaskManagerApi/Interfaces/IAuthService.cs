using TaskManagerApi.DTOs;

namespace TaskManagerApi.Interfaces
{
    public interface IAuthService
    {
        Task<UserDto> RegisterAsync(CreateUserDto dto);
        Task<string> LoginAsync(LoginDto dto);
    }
}
