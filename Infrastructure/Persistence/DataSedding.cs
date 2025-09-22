using DomainLayer.Contracts;
using DomainLayer.Models;
using DomainLayer.Models.IdentityModule;
using DomainLayer.Models.OrderModule;
using DomainLayer.Models.ProductModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
using Persistence.Identity;
using System.Text.Json;

namespace Persistence
{
    public class DataSeeding : IDataSeeding
    {
        private readonly StoreDbContext _dbContext;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly StoreIdentityDbContext _storeIdentityDbContext;

        public DataSeeding(StoreDbContext dbContext,
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            StoreIdentityDbContext storeIdentityDbContext)
        {
            _dbContext = dbContext;
            _roleManager = roleManager;
            _userManager = userManager;
            _storeIdentityDbContext = storeIdentityDbContext;
        }

        // Seed Identity: Roles + Users
        public async Task IdentitySeedDataAsync()
        {
            try
            {
                // 1️⃣ Roles
                var roles = new[] { "Admin", "SuperAdmin", "Manager", "Viewer" };
                foreach (var role in roles)
                {
                    if (!await _roleManager.RoleExistsAsync(role))
                        await _roleManager.CreateAsync(new IdentityRole(role));
                }

                // 2️⃣ Users
                if (!_userManager.Users.Any())
                {
                    var users = new List<ApplicationUser>
                    {
                        new ApplicationUser { Email = "contact.Abdullah@gmail.com", DisplayName = "Abdullah", PhoneNumber = "+201026568617", UserName = "Elbanna" },
                        new ApplicationUser { Email = "contact.elbana@gmail.com", DisplayName = "Elbanna", PhoneNumber = "+201026568617", UserName = "Bana" },
                        new ApplicationUser { Email = "manager@example.com", DisplayName = "ManagerUser", PhoneNumber = "+201000000000", UserName = "Manager01" },
                        new ApplicationUser { Email = "viewer@example.com", DisplayName = "ViewerUser", PhoneNumber = "+201111111111", UserName = "Viewer01" }
                    };

                    var passwords = new[] { "P@ssw0rd", "P@ssw0rd", "P@ssw0rd", "P@ssw0rd" };
                    var rolesForUsers = new[] { "Admin", "SuperAdmin", "Manager", "Viewer" };

                    for (int i = 0; i < users.Count; i++)
                    {
                        await _userManager.CreateAsync(users[i], passwords[i]);
                        await _userManager.AddToRoleAsync(users[i], rolesForUsers[i]);
                    }
                }

                await _storeIdentityDbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // TODO: Add logging
            }
        }

        // Seed Products, Brands, Types, DeliveryMethods
        public async Task SeedDataAsync()
        {
            try
            {
                if ((await _dbContext.Database.GetPendingMigrationsAsync()).Any())
                    await _dbContext.Database.MigrateAsync();

                // Brands
                if (!_dbContext.ProductBrands.Any())
                {
                    var brands = File.OpenRead(@"..\Infrastructure\Persistence\DataSeed\brands.json");
                    var productBrands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(brands);
                    if (productBrands != null && productBrands.Any())
                        await _dbContext.ProductBrands.AddRangeAsync(productBrands);
                }

                // Types
                if (!_dbContext.ProductTypes.Any())
                {
                    var types = File.OpenRead(@"..\Infrastructure\Persistence\DataSeed\types.json");
                    var productTypes = await JsonSerializer.DeserializeAsync<List<ProductType>>(types);
                    if (productTypes != null && productTypes.Any())
                        await _dbContext.ProductTypes.AddRangeAsync(productTypes);
                }

                // Products
                if (!_dbContext.Products.Any())
                {
                    var products = File.OpenRead(@"..\Infrastructure\Persistence\DataSeed\products.json");
                    var productList = await JsonSerializer.DeserializeAsync<List<Product>>(products);
                    if (productList != null && productList.Any())
                        await _dbContext.Products.AddRangeAsync(productList);
                }

                // Delivery Methods
                if (!_dbContext.deliveryMethods.Any())
                {
                    var delivery = File.OpenRead(@"..\Infrastructure\Persistence\DataSeed\delivery.json");
                    var deliveryMethods = await JsonSerializer.DeserializeAsync<List<DeliveryMethod>>(delivery);
                    if (deliveryMethods != null && deliveryMethods.Any())
                        await _dbContext.deliveryMethods.AddRangeAsync(deliveryMethods);
                }

                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // TODO: log exception
            }
        }

        // Seed Coupons, Wishlist, Reviews
        public async Task SeedExtraDataAsync()
        {
            try
            {
                // Coupons
                if (!_dbContext.Coupons.Any())
                {
                    var coupons = new List<Coupon>
                    {
                        new Coupon { Code = "WELCOME10", DiscountAmount = 10, IsPercentage = true, ExpiryDate = DateTime.UtcNow.AddMonths(1), IsActive = true },
                        new Coupon { Code = "FLAT50", DiscountAmount = 50, IsPercentage = false, ExpiryDate = DateTime.UtcNow.AddMonths(2), IsActive = true }
                    };
                    await _dbContext.Coupons.AddRangeAsync(coupons);
                }

                // Wishlist
                if (!_dbContext.WishlistItems.Any())
                {
                    var wishlist = new List<WishlistItem>
                    {
                        new WishlistItem { UserId = "1", ProductId = 1 },
                        new WishlistItem { UserId = "1", ProductId = 2 },
                        new WishlistItem { UserId = "2", ProductId = 3 }
                    };
                    await _dbContext.WishlistItems.AddRangeAsync(wishlist);
                }

                // Reviews
                if (!_dbContext.Reviews.Any())
                {
                    var reviews = new List<Review>
                    {
                        new Review { ProductId = 1, UserId = "1", Rating = 5, Comment = "Excellent product!", CreatedAt = DateTime.UtcNow },
                        new Review { ProductId = 2, UserId = "2", Rating = 4, Comment = "Good, but needs improvement", CreatedAt = DateTime.UtcNow }
                    };
                    await _dbContext.Reviews.AddRangeAsync(reviews);
                }

                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // TODO: log exception
            }
        }
    }
}
