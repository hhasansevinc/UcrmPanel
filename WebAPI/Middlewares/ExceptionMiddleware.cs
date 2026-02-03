using System.Net;
using System.Text.Json;
using Application.ResultPattern;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Diagnostics;

namespace WebAPI.Middlewares
{
    public class ExceptionMiddleware : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            httpContext.Response.ContentType = "application/json";
            httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            string message = "Internal Server Error";
            IEnumerable<ValidationFailure> errors;


            if (exception.GetType() == typeof(ValidationException))
            {
                httpContext.Response.StatusCode = 418;
                message = exception.Message;
                errors = ((ValidationException)exception).Errors;
                var simpleErrors = errors.Select(e => new
                {
                    PropertyName = e.PropertyName,
                    ErrorMessage = e.ErrorMessage
                }).ToList();
                var response = new
                {
                    Data = simpleErrors,
                    Message = "Validasyon Kuralına Takıldınız Hatalara Data kısmından bakabilirsiniz",
                    Success = false,
                    StatusCode = 418
                };

                await httpContext.Response.WriteAsJsonAsync(response);
                return true;
            }
            var errorResult = Result.Failure(exception.Message , HttpStatusCode.InternalServerError);
            await httpContext.Response.WriteAsJsonAsync(errorResult);
            return true;
        }
    }
}
