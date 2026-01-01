using Mapster;
using Microsoft.Extensions.Caching.Memory;
using SIM.Application.Interface;
using SIM.Infrastructure;
using SIM.Models;
using SIM.Models.DTOs;

namespace SIM.Application
{
    public class VariantService : IVariantService
    {
        private IRepository<Variants> _variantRepository;
        private readonly IReadOnlyRepository<Variants> _readOnlyVariantsRepository;
        private IRepository<Shoes> _shoesRepository;
        private readonly IMemoryCache _cache;

        private const string VariantCacheKey = "Variant_List";
        public VariantService(IRepository<Variants> variantRepository, IRepository<Shoes> shoesRepository, IMemoryCache cache, IReadOnlyRepository<Variants> readOnlyVariantsRepository)
        {
            _variantRepository = variantRepository;
            _shoesRepository = shoesRepository;
            _cache = cache;
            _readOnlyVariantsRepository = readOnlyVariantsRepository;
        }

        public async Task<bool?> ChangeStatusAsync(Guid id, bool isActive)
        {
            var variant = await _variantRepository.GetSingleAsync(id);
            if (variant == null)
                return null;

            variant.IsActive = isActive;
            if (variant.IsActive == true)
            {
                variant.DeletedDate = null;
            }

            await _variantRepository.UpdateAsync(variant);
            _cache.Remove(VariantCacheKey);
            return true;
        }

        public async Task DeleteAsync(Guid variantId)
        {
            var entity = await _variantRepository.GetSingleAsync(variantId);
            if (entity == null)
                throw new KeyNotFoundException($"VariantId {variantId} not found.");

            entity.IsActive = false;
            entity.DeletedDate = DateTime.UtcNow;

            await _variantRepository.UpdateAsync(entity);
            _cache.Remove(VariantCacheKey);
        }

        public async Task<IEnumerable<VariantDTO>> GetFilterAsync(string? search, int pageSize, int currentPage)
        {
            var entities = await _variantRepository.GetFilterAsync(pageSize, currentPage, "Shoe");

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();
                entities = entities.Where(v =>
                    v.Color.ToLower().Contains(search) ||
                    v.Size.ToString().Contains(search) ||
                    v.StockQuantity.ToString().Contains(search) ||
                    v.Price.ToString().Contains(search) 
                );
            }
            var result = entities.Adapt<IEnumerable<VariantDTO>>();

            return result;
        }

        public async Task<IEnumerable<VariantDTO>> GetAllAsync()
        {
            if (_cache.TryGetValue(VariantCacheKey, out var cachedObj) && cachedObj is IEnumerable<VariantDTO> cachedVariants)
            {
                return cachedVariants;
            }
            var entities = await _variantRepository.GetAllAsync("Shoe");
            var result = entities.Adapt<IEnumerable<VariantDTO>>();

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            };
            _cache.Set(VariantCacheKey, result, cacheOptions);

            return result;
        }

        public async Task<VariantDTO> GetAsync(Guid variantId)
        {
            var variant = await _variantRepository.GetSingleAsync(variantId);

            return variant.Adapt<VariantDTO>();
        }

        public async Task InsertAsync(VariantDTO variantDto)
        {
            if (variantDto == null)
                throw new ArgumentNullException(nameof(variantDto));

            await ValidateActiveShoeAsync(variantDto.ShoeId);
            var entity = variantDto.Adapt<Variants>();
            entity.VariantId = Guid.NewGuid();

            await _variantRepository.AddAsync(entity);
            _cache.Remove(VariantCacheKey);
        }

        public async Task UpdateAsync(VariantDTO variantDto)
        {
            if (variantDto == null)
                throw new ArgumentNullException(nameof(variantDto));

            var existing = await _variantRepository.GetSingleAsync(variantDto.VariantId);
            if (existing == null || existing.IsActive == false || existing.DeletedDate != null)
                throw new KeyNotFoundException($"VariantId {variantDto.VariantId} not found.");

            await ValidateActiveShoeAsync(variantDto.ShoeId);

            existing.Price = variantDto.Price;
            existing.Color = variantDto.Color;
            existing.Size = variantDto.Size;
            existing.StockQuantity = variantDto.StockQuantity;
            existing.ShoeId = variantDto.ShoeId;
            existing.ModifiedDate = DateTime.UtcNow;

            await _variantRepository.UpdateAsync(existing);
            _cache.Remove(VariantCacheKey);
        }

        private async Task ValidateActiveShoeAsync(Guid shoeId)
        {
            var shoe = await _shoesRepository.GetSingleAsync(shoeId);

            if (shoe == null || !shoe.IsActive || shoe.DeletedDate != null)
                throw new InvalidOperationException("Shoe is not available or is inactive");
        }

        public async Task<IEnumerable<VariantDTO>> GetByStatusAsync(bool isActive)
        {
            var variants = await _readOnlyVariantsRepository.GetVariantsByStatusAsync(isActive);
            return variants.Adapt<IEnumerable<VariantDTO>>();
        }
    }
}
