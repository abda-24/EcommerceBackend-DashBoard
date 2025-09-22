using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;

namespace Admin.API.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly StoreDbContext _storeDbContext;

        public DashboardController(StoreDbContext storeDbContext)
        {
            _storeDbContext = storeDbContext;
        }

        [HttpGet("summary")]
        public async Task<ActionResult> GetSummary()
        {
            var totalOrders = await _storeDbContext.Orders.CountAsync();
            var totalProducts = await _storeDbContext.Products.CountAsync();
            var totalCustomers = await _storeDbContext.Customers.CountAsync();
            var totalSales = await _storeDbContext.Orders.SumAsync(o => o.SubTotal);

            return Ok(new { totalOrders, totalProducts, totalCustomers, totalSales });
        }

        [HttpGet("low-stock")]
        public async Task<ActionResult> GetLowStock()
        {
            var lowStock = await _storeDbContext.Products
                .Where(p => p.Stock < 10)
                .Select(p => new { p.Id, p.Name, p.Stock })
                .ToListAsync();

            return Ok(lowStock);
        }

        [HttpGet("monthly-sales")]
        public async Task<ActionResult> GetMonthlySales()
        {
            var monthlySales = await _storeDbContext.Orders
                .GroupBy(o => o.CreatedAt.Month)
                .Select(g => new { Month = g.Key, Total = g.Sum(o => o.SubTotal) })
                .ToListAsync();

            return Ok(monthlySales);
        }
        [HttpGet("top-products")]
        public async Task<ActionResult> GetTopProducts()
        {
            var topProducts = await _storeDbContext.OrderItems
                .GroupBy(oi => oi.Product.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    QuantitySold = g.Sum(oi => oi.Quantity)
                })
                .OrderByDescending(p => p.QuantitySold)
                .Take(5)
                .ToListAsync();

            return Ok(topProducts);
        }

    }
}
