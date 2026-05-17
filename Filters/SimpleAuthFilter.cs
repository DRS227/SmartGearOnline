using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class SimpleAuthFilter : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        bool isLoggedIn = true; 

        if (!isLoggedIn)
        {
            context.Result = new UnauthorizedResult();
        }
    }
}
