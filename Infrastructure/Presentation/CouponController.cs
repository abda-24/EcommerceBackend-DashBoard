using DomainLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation
{
    public class CouponController:BaseController
    {
        private readonly StoreDbContext _dbContext;

        public CouponController(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCoupon(CreateCouponDto dto)
        {
            var coupon = new Coupon
            {
                Code = dto.Code,
                DiscountAmount = dto.DiscountAmount,
                IsPercentage = dto.IsPercentage,
                ExpiryDate = dto.ExpiryDate
            };

            _dbContext.Coupons.Add(coupon);
            await _dbContext.SaveChangesAsync();
            return Ok(coupon);
        }

        [HttpGet("{code}")]
        public async Task<IActionResult> GetCoupon(string code)
        {
            var coupon = await _dbContext.Coupons.FirstOrDefaultAsync(c => c.Code == code && c.IsActive);
            if (coupon == null) return NotFound();
            return Ok(coupon);
        }
    }
}
