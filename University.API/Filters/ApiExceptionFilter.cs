using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using University.Core.Exceptions;

namespace University.API.Filters
{
    public class ApiExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is NotFoundException notFound)
            {
                context.Result = new NotFoundObjectResult(new { message = notFound.Message });
                context.ExceptionHandled = true;
            }
            else if (context.Exception is BusinessException business)
            {
                context.Result = new BadRequestObjectResult(new { message = business.Message });
                context.ExceptionHandled = true;
            }
            else
            {
                context.Result = new ObjectResult(new { message = "Internal server error" })
                {
                    StatusCode = 500
                };
                context.ExceptionHandled = true;
            }
        }
    }
}
