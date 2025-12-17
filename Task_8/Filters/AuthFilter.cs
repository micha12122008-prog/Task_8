using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Task_8.Filters;

public class AuthFilter : IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue("X-API-KEY", out var extractedKey) || extractedKey != "HeavyGod")
        {
            context.Result = new UnauthorizedObjectResult("Помилка авторизації: Невірний API KEY");
        }
    }
}