using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LearningPlus.API.Filters

{
    public class GlobalExceptionFilters : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            // Handle the exception and set the appropriate response
            Console.WriteLine(context.Exception.Message);
            var response = new
            {
                success = false,
                message ="Error"
            };
            context.Result = new ObjectResult(response)
            {
                StatusCode = 500 // Internal Server Error
            };
            context.ExceptionHandled = true; // Mark the exception as handled
        }
    }
}
