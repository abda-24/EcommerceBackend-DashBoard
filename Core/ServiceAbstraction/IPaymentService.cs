using Shared.BusketDto;

namespace ServicesAbstraction
{
    public interface IPaymentService
    {
        Task<BasketDto>CreateOrUpdatePaymentIntenAsync(string basketId);
    }
}
