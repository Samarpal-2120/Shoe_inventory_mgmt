using SIM.Models.DTOs;

namespace SIM.Application.Interface
{
    public interface IVariantService
    {
        Task<IEnumerable<VariantDTO>> GetFilterAsync(string? search, int pageSize, int currentPage);
        Task<IEnumerable<VariantDTO>> GetAllAsync();
        Task<VariantDTO> GetAsync(Guid variantId);
        Task InsertAsync(VariantDTO variantDto);
        Task UpdateAsync(VariantDTO variantDto);
        Task DeleteAsync(Guid variantId);
        Task<bool?> ChangeStatusAsync(Guid id, bool isActive);
        Task<IEnumerable<VariantDTO>> GetByStatusAsync(bool isActive);
    }
}
