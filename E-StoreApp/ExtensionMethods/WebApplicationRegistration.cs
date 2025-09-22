using DomainLayer.Contracts;
using E_StoreApp.CustomMiddleware;
using System.Threading.Tasks;

namespace E_StoreApp.ExtensionMethods
{
    public static class WebApplicationRegistration
    {
        public static async Task SeedDatabaseAsync(this WebApplication app)
        {

            var scope = app.Services.CreateScope();
            var objectOfDataSeeding = scope.ServiceProvider.GetRequiredService<IDataSeeding>();
            await objectOfDataSeeding.SeedDataAsync();
            await objectOfDataSeeding.IdentitySeedDataAsync();

        }

        public static IApplicationBuilder UseCustomExceptionMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<CustomExceptionHandlerMiddleware>();

            return app;
        }
    }
}
