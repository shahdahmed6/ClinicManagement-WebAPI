using ClinicManagement.Entities;
using System.Linq.Expressions;

namespace ClinicManagement.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity:BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);

        // Same queries with related entities loaded (for example Doctor.Clinic).
        Task<IEnumerable<TEntity>> GetAllWithIncludesAsync(CancellationToken ct = default, params Expression<Func<TEntity, object>>[] includes);

        Task<TEntity?> GetById(int id, CancellationToken ct = default);

        Task<TEntity?> GetByIdWithIncludesAsync(int id, CancellationToken ct = default, params Expression<Func<TEntity, object>>[] includes);

        Task<int> AddAsync(TEntity entity,CancellationToken ct =default);

        Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default);

        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
    }
}
