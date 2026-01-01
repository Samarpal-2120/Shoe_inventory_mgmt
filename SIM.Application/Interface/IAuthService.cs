using SIM.Models.DTOs;

namespace SIM.Application.Interface
{
    public interface IAuthService
    {
        Task<string> LoginAsync(LoginDTO dto);
    }
}
