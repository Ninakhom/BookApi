using Newtonsoft.Json;
using System.Net;

namespace BookApi.Exceptions
{
        public class ApiExceptionHandler(RequestDelegate next) : AbstractExceptionHandlerMiddleware(next)
        {
            public override (HttpStatusCode code, string message) GetResponse(Exception exception)
            {
                var message = exception.Message;
                var _code = exception switch
                {
                    ConflictOperationException => HttpStatusCode.Conflict,
                    ArgumentException => HttpStatusCode.BadRequest,
                    BadCredentialException => HttpStatusCode.Unauthorized,
                    BadRequestException => HttpStatusCode.BadRequest,
                    ExistingException => HttpStatusCode.Conflict,
                    NotFoundException => HttpStatusCode.NotFound,
                    UnauthorizedAccessException => HttpStatusCode.Unauthorized,
                    InvalidOperationException => HttpStatusCode.BadRequest,
                    _ => HttpStatusCode.InternalServerError,
                };

                if (message.StartsWith("The AuthorizationPolicy named:"))
                {
                    _code = HttpStatusCode.Unauthorized;
                    message = "You don't have enough permissions to perform this action";
                }

              

                return (_code, JsonConvert.SerializeObject(
                    new ErrorResponse()
                    {
                        Code = (int)_code,
                        Message = message,
                    }
                ));
            }
        }

    
}
