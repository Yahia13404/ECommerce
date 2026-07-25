using E_commerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace E_commerceAPI.Attributes
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int duarationInSec;

        public RedisCacheAttribute(int DuarationInSec)
        {
            duarationInSec = DuarationInSec;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            
            var cacheServices = context.HttpContext.RequestServices.GetRequiredService<ICacheServices>();
            var cacheKey = CreateCacheKey(context.HttpContext.Request);
            var cached = await cacheServices.GetAsync(cacheKey);
            if (!string.IsNullOrEmpty(cached))
            {
                context.Result = new ContentResult()
                {
                    Content = cached ,
                    ContentType= "application/json" ,
                    StatusCode = StatusCodes.Status200OK ,
                };
                return;
            }
            var Executed = await next.Invoke();
            if(Executed.Result is OkObjectResult { Value : not null } ok)
                await cacheServices.SetAsync(cacheKey , ok.Value , TimeSpan.FromSeconds(duarationInSec));
           
            return; 
        }
        private static string CreateCacheKey(HttpRequest request)
        {
            var Key = new StringBuilder();
            Key.Append(request.Path).Append("?");
            foreach (var(k,v) in request.Query.OrderBy(Q => Q.Key)) 
            {
                Key.Append(k).Append("=").Append(v).Append("&");

            }
            return Key.ToString();

        }
    }
}
