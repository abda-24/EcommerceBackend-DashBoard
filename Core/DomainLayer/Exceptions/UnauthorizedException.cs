namespace DomainLayer.Exceptions
{
    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message = "You are not authorized to access this resource.")
            : base(message)
        {
        }
    }
}
