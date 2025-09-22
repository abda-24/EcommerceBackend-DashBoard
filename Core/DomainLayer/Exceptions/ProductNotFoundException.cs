using System;

namespace DomainLayer.Exceptions
{
    public sealed class ProductNotFoundException(int id)
        : NotFoundException($" Oops! The product with ID = {id} was not found in our store. Please check the ID and try again.")
    {
    }
}
