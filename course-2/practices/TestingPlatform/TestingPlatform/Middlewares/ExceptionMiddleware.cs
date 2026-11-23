using TestingPlatform.API.Exceptions;

namespace TestingPlatform.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private RequestDelegate _next;
        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                var errorCodeResponse = exception switch
                {
                    InvalidOperationException exc => new CodeAndMessage(StatusCodes.Status400BadRequest, exc.Message),
                    ArgumentException exc => new CodeAndMessage(StatusCodes.Status400BadRequest, exc.Message),
                    EntityNotFoundException exc => new CodeAndMessage(StatusCodes.Status404NotFound, exc.Message),
                    _ => new CodeAndMessage(StatusCodes.Status500InternalServerError, "Internal server error")
                };
                await HandleExceptionAsync(context, errorCodeResponse);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, CodeAndMessage errorCodeResponse)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = errorCodeResponse.HttpStatusCode;

            await context.Response.WriteAsJsonAsync(new { message = errorCodeResponse.Message });
        }

        private record struct CodeAndMessage(int HttpStatusCode, string Message);
    }
}

