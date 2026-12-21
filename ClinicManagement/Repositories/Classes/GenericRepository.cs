using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicManagement.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly ClinicDbContext _dbContext;
        protected readonly DbSet<TEntity> _set;

        public GenericRepository(ClinicDbContext dbContext)
        {
            _dbContext = dbContext;
            _set = dbContext.Set<TEntity>();
        }

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Add(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Remove(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _set.AsNoTracking().ToListAsync(ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllWithIncludesAsync(CancellationToken ct = default, params Expression<Func<TEntity, object>>[] includes)
        {
            return await WithIncludes(includes).AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetById(int id, CancellationToken ct = default)
        {
            return await _set.FindAsync([id], ct);
        }

        public async Task<TEntity?> GetByIdWithIncludesAsync(int id, CancellationToken ct = default, params Expression<Func<TEntity, object>>[] includes)
        {
            return await WithIncludes(includes).AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, ct);
        }

        private IQueryable<TEntity> WithIncludes(Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _set;

            foreach (var include in includes)
                query = query.Include(include);

            return query;
        }

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Update(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}
