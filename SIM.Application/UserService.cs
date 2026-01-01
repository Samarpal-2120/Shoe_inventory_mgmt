using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SIM.Application.Interface;
using SIM.Infrastructure;
using SIM.Models;
using SIM.Models.DTOs;

namespace SIM.Application
{
    public class UserService : IUserService
    {
        private IRepository<Users> _userRepository;
        private readonly IReadOnlyRepository<Users> _readOnlyUserRepository;
        private readonly IPasswordHasher<Users> _passwordHasher;
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;

        private const string UsersCacheKey = "Users_List";

        public UserService(IRepository<Users> userRepository, IPasswordHasher<Users> passwordHasher, IMemoryCache cache, ApplicationDbContext context, IReadOnlyRepository<Users> readOnlyUserRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _cache = cache;
            _context = context;
            _readOnlyUserRepository = readOnlyUserRepository;
        }

        public async Task<bool?> ChangeStatusAsync(Guid id, bool isActive)
        {
            var user = await _userRepository.GetSingleAsync(id);
            if (user == null)
                return null;

            user.IsActive = isActive;
            if(user.IsActive == true)
            {
                user.DeletedDate = null;
            }

            await _userRepository.UpdateAsync(user);
            _cache.Remove(UsersCacheKey);
            return true;
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _userRepository.GetAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"User Id {id} not found");

            entity.IsActive = false;
            entity.DeletedDate = DateTime.UtcNow;

            await _userRepository.UpdateAsync(entity);
            _cache.Remove(UsersCacheKey);
        }

        public async Task<IEnumerable<UserDTO>> GetFilterAsync(string? search, int pageSize, int currentPage)
        {
            var entities = await _userRepository.GetFilterAsync(pageSize, currentPage);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();

                entities = entities.Where(s =>
                    s.FullName.ToLower().Contains(search) ||
                    s.Email.ToLower().Contains(search)
                );
            }

            var result = entities.Adapt<IEnumerable<UserDTO>>();

            return result;
        }

        public async Task<IEnumerable<UserDTO>> GetAllAsync()
        {
            if (_cache.TryGetValue(UsersCacheKey, out var cachedObj) && cachedObj is IEnumerable<UserDTO> cachedUsers)
            {
                return cachedUsers;
            }
            var entities = await _userRepository.GetAllAsync();

            var result = entities.Adapt<IEnumerable<UserDTO>>();

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            };

            _cache.Set(UsersCacheKey, result, cacheOptions);

            return result;
        }

        public async Task<UserDTO?> GetAsync(Guid id)
        {
            var user = await _userRepository.GetAsync(id);

            return user?.Adapt<UserDTO>();
        }

        public async Task InsertAsync(UserDTO userDto)
        {
            if (userDto == null)
                throw new ArgumentNullException(nameof(userDto));

            bool emailExists = await _context.Users.AnyAsync(u => u.Email == userDto.Email && u.IsActive);

            if (emailExists)
                throw new Exception("Email already exists.");

            var entity = userDto.Adapt<Users>();
            entity.UserId = Guid.NewGuid();
            entity.Password = _passwordHasher.HashPassword(entity, userDto.Password);

            await _userRepository.AddAsync(entity);
            _cache.Remove(UsersCacheKey);
        }


        public async Task UpdateAsync(UserDTO userDto)
        {
            if (userDto == null)
                throw new ArgumentNullException(nameof(userDto));

            bool emailExists = await _context.Users.AnyAsync(u => u.Email == userDto.Email && u.IsActive);

            if (emailExists)
                throw new Exception("Email already exists.");

            var existing = await _userRepository.GetAsync(userDto.UserId);
            if (existing == null || existing.IsActive == false || existing.DeletedDate != null)
                throw new KeyNotFoundException($"UserId {userDto.UserId} not found.");

            existing.FullName = userDto.FullName;
            existing.Email = userDto.Email;
            existing.ModifiedDate = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(userDto.Password))
            {
                existing.Password = _passwordHasher
                    .HashPassword(existing, userDto.Password);
            }

            await _userRepository.UpdateAsync(existing);
            _cache.Remove(UsersCacheKey);
        }

        public async Task<IEnumerable<UserDTO>> GetByStatusAsync(bool isActive)
        {
            var users = await _readOnlyUserRepository.GetUsersByStatusAsync(isActive);
            return users.Adapt<IEnumerable<UserDTO>>();
        }
    }
}
