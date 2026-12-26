using Microsoft.AspNetCore.Routing;
namespace LearningPlus.API.RouteConstraints

{
    public class CourseCategoryCodeConstraint : IRouteConstraint
    {
        public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
        {
            if(values.TryGetValue(routeKey, out var value)==false)
            {
                return false;
            }
            var categoryCode = Convert.ToString(value);
            if(string.IsNullOrEmpty(categoryCode))
            {
                return false;
            }
            return categoryCode.Length == 5;
            //throw new NotImplementedException();
        }
    }
}
