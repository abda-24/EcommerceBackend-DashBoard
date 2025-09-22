using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Data.Repository
{
    public class GenericRepository<TEntity, Tkey>(StoreDbContext _dbContext) : IGenericRepository<TEntity, Tkey>
        where TEntity : BaseEentity<Tkey>
    {
        public async Task<TEntity?> GetByIdAsync(Tkey Id)
            => await _dbContext.Set<TEntity>().FindAsync(Id);

        public async Task<IEnumerable<TEntity>> GetAllAsync()
            => await _dbContext.Set<TEntity>().ToListAsync();

        public async Task AddAsync(TEntity entity)
            => await _dbContext.Set<TEntity>().AddAsync(entity);

        public void Update(TEntity entity)
            => _dbContext.Update(entity);

        public void Remove(TEntity entity)
            => _dbContext.Remove(entity);

        #region With Specifications
        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, Tkey> specification)
        {
            return await SpecificationEvaluator<TEntity, Tkey>
                    .CreateQuery(_dbContext.Set<TEntity>(), specification)
                    .ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, Tkey> specification)
        {
          return  await SpecificationEvaluator<TEntity, Tkey>
                .CreateQuery(_dbContext.Set<TEntity>(), specification).FirstOrDefaultAsync();
        }

        public async Task<int> CountAsync(ISpecification<TEntity, Tkey> specification)
        => await SpecificationEvaluator<TEntity,Tkey>.CreateQuery(_dbContext.Set<TEntity>(),specification).CountAsync();
           
        
        #endregion
    }
}
