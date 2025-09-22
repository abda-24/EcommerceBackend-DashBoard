namespace DomainLayer.Exceptions
{
    public class BadRequestException(List<string> Errors) : Exception("Bad request. Please check your input and try again.")
    {
        public List<string> Errors { get; } = Errors;
    }
}
