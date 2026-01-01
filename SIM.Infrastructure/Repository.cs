using Microsoft.EntityFrameworkCore;
using SIM.Models;

namespace SIM.Infrastructure
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<T?> GetAsync(Guid id, string includeProperties = "");
        Task<T?> GetSingleAsync(Guid id);
        Task<IEnumerable<T>> GetFilterAsync(int pagesize, int currentpage, string includeProperties = "");
        Task<IEnumerable<T>> GetAllAsync(string includeProperties = "");
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(Guid id);
        Task SaveChangesAsync();
    }

    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly ApplicationDbContext _context;
        private DbSet<T> dbSet;

        public Repository(ApplicationDbContext context)
        {
            _context = context;
            dbSet = context.Set<T>();
        }
        public async Task AddAsync(T entity)
        {
            await dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetFilterAsync(int pagesize, int currentpage, string includeProperties = "")
        {
            IQueryable<T> query = dbSet.Where(x => x.IsActive);

            if (!string.IsNullOrWhiteSpace(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty.Trim());
                }
            }

            return await query.Skip((pagesize * currentpage) - pagesize).Take(pagesize).ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync(string includeProperties = "")
        {
            IQueryable<T> query = dbSet.Where(x => x.IsActive);

            if (!string.IsNullOrWhiteSpace(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty.Trim());
                }
            }

            return await query.ToListAsync();
        }

        public async Task<T?> GetAsync(Guid id, string includeProperties = "")
        {
          
            IQueryable<T> query = dbSet.Where(x => x.IsActive);

            if (!string.IsNullOrWhiteSpace(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty.Trim());
                }
            }

            return await query.FirstOrDefaultAsync();
        }


        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await dbSet.FindAsync(id);
            if (entity != null)
            {
                dbSet.Remove(entity);

                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(T entity)
        {
            dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<T?> GetSingleAsync(Guid id)
        {
            return await dbSet.FindAsync(id);
        }
    }
}
