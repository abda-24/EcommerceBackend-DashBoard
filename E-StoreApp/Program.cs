using DomainLayer.Contracts;
using E_StoreApp.CustomMiddleware;
using E_StoreApp.ExtensionMethods;
using Persistence;
using Services;

var builder = WebApplication.CreateBuilder(args);

#region  Add services to the container.
builder.Services.AddControllers();
builder.Services.AddSwaggerService();
builder.Services.AddInfrastructureService(builder.Configuration);
builder.Services.AddWebApplicationServices();
builder.Services.AddApplicationServies();
builder.Services.AddJwtServices(builder.Configuration);
#endregion

var app = builder.Build();
 await app.SeedDatabaseAsync();

// Configure the HTTP request pipeline.
app.UseCustomExceptionMiddleware();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
