using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class CreateCouponDto
    {
        public string Code { get; set; }
        public decimal DiscountAmount { get; set; }
        public bool IsPercentage { get; set; } = false;
        public DateTime ExpiryDate { get; set; }
    }
}
