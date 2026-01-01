using Microsoft.EntityFrameworkCore;
using SIM.Models;
using SIM.Models.DTOs;

namespace SIM.Infrastructure
{
    public interface IReadOnlyRepository<T> where T : BaseEntity
    {
        Task<IEnumerable<ShoeWithVariantsDTO>> GetShoesByStatusAsync(bool isActive);
        Task<IEnumerable<ReadVariantDTO>> GetVariantsByStatusAsync(bool isActive);
        Task<IEnumerable<ReadUserDTO>> GetUsersByStatusAsync(bool isActive);
    }

    public class ReadOnlyRepository<T> : IReadOnlyRepository<T> where T : BaseEntity
    {
        private readonly ApplicationDbContext _context;
        public ReadOnlyRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<ShoeWithVariantsDTO>> GetShoesByStatusAsync(bool isActive)
        {
            return await _context.Set<ShoeWithVariantsDTO>().FromSqlRaw("EXEC sp_GetShoesByStatus @IsActive = {0}", isActive).ToListAsync();
        }

        public async Task<IEnumerable<ReadVariantDTO>> GetVariantsByStatusAsync(bool isActive)
        {
            return await _context.Set<ReadVariantDTO>().FromSqlRaw("EXEC sp_GetVariantsByStatus @IsActive = {0}", isActive).ToListAsync();
        }

        public async Task<IEnumerable<ReadUserDTO>> GetUsersByStatusAsync(bool isActive)
        {
            return await _context.Set<ReadUserDTO>().FromSqlRaw("EXEC sp_GetUsersByStatus @IsActive = {0}", isActive).ToListAsync();
        }
    }
}
