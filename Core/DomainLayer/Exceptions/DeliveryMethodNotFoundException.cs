namespace DomainLayer.Exceptions
{
    public class DeliveryMethodNotFoundException(int Id ):NotFoundException($"Delivery method with Id '{Id}' was not found.")
    {
    }
}
