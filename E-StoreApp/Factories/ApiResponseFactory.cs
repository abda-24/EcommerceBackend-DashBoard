using Microsoft.AspNetCore.Mvc;
using Shared.ErrorModel;
using System.Linq;

namespace E_StoreApp.Factories
{
    public static class ApiResponseFactory
    {
        public static ActionResult GenerateApiValidationErrorResponse(ActionContext context)
        {
            var errors = context.ModelState
                .Where(e => e.Value.Errors.Any())
                .Select(e => new ValidationError
                {
                    Field = e.Key,
                    Errors = e.Value.Errors.Select(err => err.ErrorMessage)
                });

            var response = new ValidationErrorToReturn
            {
                validationErrors = errors
            };

            return new BadRequestObjectResult(response);
        }
    }
}
