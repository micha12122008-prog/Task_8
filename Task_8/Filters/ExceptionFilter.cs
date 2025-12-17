using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Task_8.Filters;

public class ExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        Console.WriteLine($"[GLOBAL ERROR] {DateTime.Now}: {context.Exception.Message}");

        var errorResponse = new
        {
            Status = 400,
            Message = "Сталася непередбачена помилка.",
            Details = context.Exception.Message
        };

        context.Result = new BadRequestObjectResult(errorResponse);
        context.ExceptionHandled = true;
    }
}