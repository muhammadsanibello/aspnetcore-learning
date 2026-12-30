using TaskManagerApi.Models;

namespace TaskManagerApi.Interfaces
{
    public interface IJwtTokenService
    {
        Task<string> GenerateTokenAsync(ApplicationUser user);
    }
}
