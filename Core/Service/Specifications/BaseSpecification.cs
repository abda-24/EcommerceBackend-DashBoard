using DomainLayer.Contracts;
using DomainLayer.Models;
using System.Linq.Expressions;

namespace Services.Specifications
{
    public class BaseSpecification<TEntity, Tkey> : ISpecification<TEntity, Tkey>
        where TEntity :BaseEentity<Tkey>
    {
       
        public Expression<Func<TEntity, bool>> Criteria { get; private set; }
        #region Include
        public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; private set; } = [];



        public BaseSpecification(Expression<Func<TEntity, bool>>? criteriaExpression)
        {
            Criteria = criteriaExpression;
            IncludeExpressions = new List<Expression<Func<TEntity, object>>>();
        }


        protected void AddInclude(Expression<Func<TEntity, object>> includeExpression)
        {
            IncludeExpressions.Add(includeExpression);
        }
        #endregion



        #region Sorting[Order,OrderByDestinednig]
        public Expression<Func<TEntity, object>> OrderBy { get; private set; }

        public Expression<Func<TEntity, object>> OrderByDescending {  get; private set; }
        protected void AddOrderBy(Expression<Func<TEntity, object>> OrderByExpersion) => OrderBy = OrderByExpersion;
        protected void AddOrderDescending (Expression<Func<TEntity,Object>> orderDescendingExpersion)=> OrderByDescending = orderDescendingExpersion;
        #endregion


        #region Pagination
        public int Take { get; private set; }

        public int Skip {  get; private set; }

        public bool IsPaginated {  get;  set; }

        protected void ApplyPagination(int PageSize,int PageIndex)
        {
            IsPaginated = true;
            Take = PageSize;
            Skip = (PageIndex - 1) * PageSize;
        }

        #endregion
    }
}
