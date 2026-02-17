using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Task5.Filters;

public class ResponseFilter : Attribute, IActionFilter
{
    private readonly int _maxLength;

    public ResponseFilter(int maxLength = 200)
    {
        _maxLength = maxLength;
    }
    public void OnActionExecuting(ActionExecutingContext context)
    {
        
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        var responseText = context.Result?.ToString();

        if (responseText.Length > _maxLength)
        {
            context.Result = new BadRequestObjectResult(
                $"Response too long: {responseText.Length} characters (max {_maxLength})");
        }
    }
}