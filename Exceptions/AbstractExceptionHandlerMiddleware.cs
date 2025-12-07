using System.Net;

namespace BookApi.Exceptions
{
    public abstract class AbstractExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public abstract (HttpStatusCode code, string message) GetResponse(Exception exception);


        protected AbstractExceptionHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var (code, message) = GetResponse(ex);

                var response = context.Response;
                response.ContentType = "application/json";
                response.StatusCode = (int)code;

                await response.WriteAsync(message);
            }
        }
    }

}
