using DomainLayer.Exceptions;
using Shared.ErrorModel;

namespace E_StoreApp.CustomMiddleware
{
    public class CustomExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CustomExceptionHandlerMiddleware> _logger;

        public CustomExceptionHandlerMiddleware(RequestDelegate next, ILogger<CustomExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);

                // Handle 404 after pipeline executed (only if not already handled)
                if (httpContext.Response.StatusCode == StatusCodes.Status404NotFound &&
                    !httpContext.Response.HasStarted)
                {
                    await HandleNotFoundEndPointAsync(httpContext);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Something went wrong!");
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext httpContext, Exception ex)
        {
            httpContext.Response.ContentType = "application/json";

            var statusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                UnauthorizedException => StatusCodes.Status401Unauthorized,
                BadRequestException badRequestException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };

            httpContext.Response.StatusCode = statusCode;

            var response = new ErrorToReturn
            {
                StatusCode = statusCode,
                ErrorMessage = ex.Message
            };

            // لو BadRequestException عنده Errors نرجعهم كمان
            if (ex is BadRequestException badRequestEx && badRequestEx.Errors is not null)
            {
                response.Errors = badRequestEx.Errors;
            }

            await httpContext.Response.WriteAsJsonAsync(response);
        }

        private static async Task HandleNotFoundEndPointAsync(HttpContext httpContext)
        {
            var response = new ErrorToReturn
            {
                StatusCode = StatusCodes.Status404NotFound,
                ErrorMessage = $"The requested endpoint '{httpContext.Request.Path}' was not found on this server. Please check the URL and try again."
            };

            httpContext.Response.ContentType = "application/json";
            await httpContext.Response.WriteAsJsonAsync(response);
        }
    }
}
