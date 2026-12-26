using Microsoft.AspNetCore.Mvc.Filters;

namespace LearningPlus.API.Filters
{
    public class CustomActionFilter :IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
           await next();
        }
    }
}
