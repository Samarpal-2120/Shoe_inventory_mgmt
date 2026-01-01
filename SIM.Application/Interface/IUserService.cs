using SIM.Models.DTOs;

namespace SIM.Application.Interface
{
    public interface IUserService
    {
        Task<IEnumerable<UserDTO>> GetFilterAsync(string? search, int pageSize, int currentPage);
        Task<IEnumerable<UserDTO>> GetAllAsync();
        Task<UserDTO?> GetAsync(Guid id);
        Task InsertAsync(UserDTO userDto);
        Task UpdateAsync(UserDTO userDto);
        Task DeleteAsync(Guid id);
        Task<bool?> ChangeStatusAsync(Guid id, bool isActive);
        Task<IEnumerable<UserDTO>> GetByStatusAsync(bool isActive);
    }
}
