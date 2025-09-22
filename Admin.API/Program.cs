using DomainLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
using Persistence.Identity;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------
// 1️⃣ Add Services
// -----------------------------
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // منع مشاكل Reference loops
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext للـ E-commerce
builder.Services.AddDbContext<StoreDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// DbContext للـ Identity
builder.Services.AddDbContext<StoreIdentityDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
});

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<StoreIdentityDbContext>()
.AddDefaultTokenProviders();

// -----------------------------
// 2️⃣ Build App
// -----------------------------
var app = builder.Build();

// -----------------------------
// 3️⃣ Configure Middleware
// -----------------------------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}


// 👈 Authentication & Authorization
app.UseHttpsRedirection();
app.UseAuthentication(); // 👈 لازم قبل UseAuthorization
app.UseAuthorization();
app.MapControllers();


// -----------------------------
// 4️⃣ Run
// -----------------------------
app.Run();
