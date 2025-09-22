namespace Shared
{
    public class ProductQueryParms
    {
        private const int DefaultPageSize = 5;
        private const int MaxPageSize = 10;

        // Backing field
        private int _pageSize = DefaultPageSize;

        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public ProductSorting ProductSortingOptions { get; set; }
        public string? SearchValue { get; set; }

        
        public int PageIndex { get; set; } = 1;

       
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
        }
    }
}
