
using DomainLayer.Models;

namespace DomainLayer.Contracts
{
    public interface IGenericRepository<TEntity,TKey> where TEntity : BaseEentity<TKey>
    {
        Task<IEnumerable<TEntity>>GetAllAsync();
        Task<TEntity?> GetByIdAsync(TKey Id);
        Task AddAsync(TEntity entity);  
        void Update(TEntity entity);
        void Remove(TEntity entity);

        #region  With Specifications
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity,TKey> specification);
        Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification);
        Task<int> CountAsync(ISpecification<TEntity,TKey> specification);
        #endregion
    }
}
