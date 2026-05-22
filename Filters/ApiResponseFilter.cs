using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using DotnetApiTemplatev10.Models.Responses;

namespace DotnetApiTemplatev10.Filters
{
    public class ApiResponseFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Result is ObjectResult objectResult)
            {
                if (objectResult.Value?.GetType().IsGenericType == true && objectResult.Value.GetType().GetGenericTypeDefinition() == typeof(ApiResponse<>))
                {
                    return;
                }

                var response = ApiResponse<object>.Success(objectResult.Value);

                context.Result = new ObjectResult(response)
                {
                    StatusCode = objectResult.StatusCode
                };
            }

            else if (context.Result is EmptyResult)
            {
                context.Result = new OkObjectResult(
                    ApiResponse<object>.Success(null)
                );
            }
        }
    }
}