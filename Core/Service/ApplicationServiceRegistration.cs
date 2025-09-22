using Microsoft.Extensions.DependencyInjection;
using ServicesAbstraction;

namespace Services
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServies(this IServiceCollection Services)
        {
            Services.AddScoped<IServiceManger, ServiceManger>();
            Services.AddAutoMapper(typeof(Service.AssemblyRefrance).Assembly);
            Services.AddScoped<ICachService, CachService>();
            Services.AddScoped<IPaymentService, PaymentService>();


            return Services;
        }
    }
}
