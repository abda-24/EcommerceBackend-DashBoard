namespace DomainLayer.Exceptions
{
    public class Addressnotfound(string UserName):NotFoundException($"User {UserName} has no address.")
    {
    }
}

