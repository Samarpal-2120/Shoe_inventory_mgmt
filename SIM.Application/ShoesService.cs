using Mapster;
using Microsoft.Extensions.Caching.Memory;
using SIM.Application.Interface;
using SIM.Infrastructure;
using SIM.Models;
using SIM.Models.DTOs;

namespace SIM.Application
{
    public class ShoesService : IShoesService
    {
        private IRepository<Shoes> _shoesRepository;
        private readonly IReadOnlyRepository<Shoes> _readOnlyShoesRepository;
        private readonly IMemoryCache _cache;

        private const string ShoesCacheKey = "Shoes_List";
        public ShoesService(IRepository<Shoes> shoesRepository, IMemoryCache cache, IReadOnlyRepository<Shoes> readOnlyRepository)
        {
            _shoesRepository = shoesRepository;
            _cache = cache;
            _readOnlyShoesRepository = readOnlyRepository;
        }

        public async Task<IEnumerable<ShoesDTO>> GetFilterAsync(string? search, int pageSize, int currentPage)
        {
            var entities = await _shoesRepository.GetFilterAsync(pageSize, currentPage, "Variants");

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();

                entities = entities.Where(s =>
                    s.ShoeName.ToLower().Contains(search) ||
                    s.ShoeType.ToLower().Contains(search)  
                );
            }
            var result = entities.Adapt<IEnumerable<ShoesDTO>>();

            return result;
        }

        public async Task<IEnumerable<ShoesDTO>> GetAllAsync()
        {
            if (_cache.TryGetValue(ShoesCacheKey, out var cachedObj) && cachedObj is IEnumerable<ShoesDTO> cachedShoes)
            {
                return cachedShoes;
            }
            var entities = await _shoesRepository.GetAllAsync("Variants");

            var result = entities.Adapt<IEnumerable<ShoesDTO>>();

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            };

            _cache.Set(ShoesCacheKey, result, cacheOptions);

            return result;
        }

        public async Task<ShoesDTO?> GetAsync(Guid id)
        {
            var shoe = await _shoesRepository.GetSingleAsync(id);

            return shoe?.Adapt<ShoesDTO>();
        }


        public async Task InsertAsync(ShoesDTO shoesDto)
        {
            if (shoesDto == null)
                throw new ArgumentNullException(nameof(shoesDto));

            var entity = shoesDto.Adapt<Shoes>();
            entity.ShoeId = Guid.NewGuid();
            entity.Variants = shoesDto.Variants
                .Select(s => new Variants
                {
                    VariantId = Guid.NewGuid(),
                    ShoeId = entity.ShoeId,
                    Size = s.Size,
                    Color = s.Color,
                    StockQuantity = s.StockQuantity,
                    Price = s.Price,
                    IsActive = true,
                    Shoe = entity,
                }).ToList();

            await _shoesRepository.AddAsync(entity);
            _cache.Remove(ShoesCacheKey);
        }

        public async Task UpdateAsync(ShoesDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var existing = await _shoesRepository.GetAsync(dto.ShoeId);
            if (existing == null || existing.IsActive == false || existing.DeletedDate != null)
                throw new KeyNotFoundException($"ShoeId {dto.ShoeId} not found.");

            existing.ShoeName = dto.ShoeName;
            existing.ShoeType = dto.ShoeType;
            existing.ModifiedDate = DateTime.UtcNow;
            existing.Variants = dto.Variants.Select(v => new Variants
            {
                VariantId = v.VariantId,
                ShoeId = dto.ShoeId,
                Size = v.Size,
                Color = v.Color,
                StockQuantity = v.StockQuantity,
                Price = v.Price,
                IsActive = v.IsActive,
                Shoe = existing,
                ModifiedDate = DateTime.UtcNow
            }).ToList();

            await _shoesRepository.UpdateAsync(existing);
            _cache.Remove(ShoesCacheKey);
        }


        public async Task DeleteAsync(Guid id)
        {
            var entity = await _shoesRepository.GetAsync(id, "Variants");
            if (entity == null)
                throw new KeyNotFoundException($"Shoes Id {id} not found.");

            entity.IsActive = false;
            entity.DeletedDate = DateTime.UtcNow;

            foreach(var variant in entity.Variants)
            {
                variant.IsActive = false;
                variant.DeletedDate = DateTime.UtcNow;
            }

            await _shoesRepository.UpdateAsync(entity);
            _cache.Remove(ShoesCacheKey);

        }

        public async Task<bool?> ChangeStatusAsync(Guid id, bool isActive)
        {
            var shoe = await _shoesRepository.GetSingleAsync(id);
            if (shoe == null)
                return null;

            shoe.IsActive = isActive;
            if (shoe.IsActive == true)
            {
                shoe.DeletedDate = null;
            }

            await _shoesRepository.UpdateAsync(shoe);
            _cache.Remove(ShoesCacheKey);
            return true;
        }

        public async Task<IEnumerable<ShoesDTO>> GetByStatusAsync(bool isActive)
        {
            var shoeWithVariant = await _readOnlyShoesRepository.GetShoesByStatusAsync(isActive);

            var result = shoeWithVariant
                .GroupBy(x => new
                {
                    x.ShoeId,
                    x.ShoeName,
                    x.ShoeType,
                    x.ShoeIsActive
                })
                .Select(g => new ShoesDTO
                {
                    ShoeId = g.Key.ShoeId,
                    ShoeName = g.Key.ShoeName,
                    ShoeType = g.Key.ShoeType,
                    IsActive = g.Key.ShoeIsActive,

                    Variants = g.Where(v => v.VariantId != Guid.Empty)
                    .Select(v => new VariantDTO
                {
                    VariantId = v.VariantId,
                    ShoeId = g.Key.ShoeId,
                    Size = v.Size,
                    Color = v.Color,
                    StockQuantity = v.StockQuantity,
                    Price = v.Price,
                    IsActive = v.VariantIsActive
                }).ToList()
                }).ToList();

            return result;
        }

    }
}
