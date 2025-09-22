using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using ServicesAbstraction;
using System.Text;

namespace Presentation.Attributes
{
    public class CachAttribute(int DurationinSec = 90) : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            string CachKey = CreateCachKey(context);

            ICachService cachService = context.HttpContext.RequestServices.GetRequiredService<ICachService>();

            // استدعاء الدالة الصحيحة من ICachService
            var cachValue = await cachService.GetCachKey(CachKey);
            if (cachValue is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = cachValue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }

            var ExcuteContext = await next.Invoke();
            if (ExcuteContext.Result is OkObjectResult result)
            {
                await cachService.SetCachKey(CachKey, result.Value, TimeSpan.FromSeconds(DurationinSec));
            }
        } // ← قفلت الميثود هنا

        private string CreateCachKey(ActionExecutingContext context)
        {
            StringBuilder key = new StringBuilder();
            key.Append(context.HttpContext.Request.Path + '?');
            foreach (var item in context.HttpContext.Request.Query.OrderBy(K => K.Key))
            {
                key.Append($"{item.Key}={item.Value}&");
            }
            return key.ToString();
        }
    }
}
