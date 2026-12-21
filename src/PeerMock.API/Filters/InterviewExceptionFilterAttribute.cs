using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PeerMock.BLL.Exceptions;

namespace PeerMock.API.Filters
{
    public class InterviewExceptionFilterAttribute
        : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is not InterviewModuleException ex)
            {
                return;
            }

            var statusCode = ex.Error switch
            {
                InterviewError.Validation => 400,
                InterviewError.Forbidden => 403,
                InterviewError.NotFound => 404,
                InterviewError.Conflict => 409,
                _ => 500
            };

            context.Result = new ObjectResult(new
            {
                message = statusCode == 500
                    ? "An unexpected error occurred."
                    : ex.Message
            })
            {
                StatusCode = statusCode
            };

            context.ExceptionHandled = true;
        }
    }
}