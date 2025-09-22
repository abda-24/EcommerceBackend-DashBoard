using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Repository
{
    public class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repository = [];

        public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>()
            where TEntity : BaseEentity<Tkey>
        {
            var TypeName = typeof(TEntity).Name;

            if (_repository.TryGetValue(TypeName, out object? Value))
                return (IGenericRepository<TEntity, Tkey>)Value;
            else
            {
                var repo = new GenericRepository<TEntity, Tkey>(dbContext);
                _repository["typeName"] = repo;
                return repo;
            }
        }

        public async Task<int> SaveChangeAsync()
            => await dbContext.SaveChangesAsync();
    }
}
