using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TechShop.Domain.Exceptions;

namespace RestApi.Filters
{
    // Turns a broken business rule (DomainException) into 400 Bad Request
    // with the rule's message, instead of an unhandled 500.
    public class DomainExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is DomainException domainException)
            {
                context.Result = new BadRequestObjectResult(domainException.Message);
                context.ExceptionHandled = true;
            }
        }
    }
}
