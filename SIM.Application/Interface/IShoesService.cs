using SIM.Models.DTOs;

namespace SIM.Application.Interface
{
    public interface IShoesService
    {
        Task<IEnumerable<ShoesDTO>> GetFilterAsync(string? search, int pageSize, int currentPage);
        Task<IEnumerable<ShoesDTO>> GetAllAsync();
        Task<ShoesDTO?> GetAsync(Guid id);
        Task InsertAsync(ShoesDTO shoesDTO);
        Task UpdateAsync(ShoesDTO shoesDTO);
        Task DeleteAsync(Guid id);
        Task<bool?> ChangeStatusAsync(Guid id, bool isActive);
        Task<IEnumerable<ShoesDTO>> GetByStatusAsync(bool isActive);
    }
}
