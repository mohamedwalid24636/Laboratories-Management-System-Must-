using Application.Shared;
using DomanLayer.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Laboratories.Management.System.Middlewares
{
    public class GlobalExceptionMiddleware(RequestDelegate _next, ILogger<GlobalExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next.Invoke(httpContext);     //Error When Internal Server Error Occurs in Next MiddleWares states Code => 500


                                /* Handle Wrong Url  Exception */
                #region Method Content              
                if (httpContext.Response.StatusCode == StatusCodes.Status404NotFound)
                {
                    var Response = new ErrorToReturn()
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = $"EndPiont {httpContext.Request.Path} Is Not Found"
                    };
                    await httpContext.Response.WriteAsJsonAsync(Response);
                    
                }
                #endregion
            }


            catch (Exception ex)
            {

                logger.LogError(ex, "SomeThing Went Wrong");

                                                       /* Handling Internal Server Error */


                //Create Response Error Object
                var Response = new ErrorToReturn()
                {
                    Message = ex.Message
                };

                //Check ErrorType
                Response.StatusCode = ex switch
                {

                    NotFoundException => StatusCodes.Status404NotFound,
                    UnauthorizedException => StatusCodes.Status401Unauthorized,
                    CreateUserBadRequestException ex_BadRequestException => GetBadRequestException(ex_BadRequestException, Response),        // (U Have ex here )
                    _ => StatusCodes.Status500InternalServerError
                };

                httpContext.Response.StatusCode = Response.StatusCode;


                await httpContext.Response.WriteAsJsonAsync(Response);

            }
        }


        private static int GetBadRequestException(CreateUserBadRequestException ex_BadRequestException, ErrorToReturn response)
        {
            response.Errors = ex_BadRequestException.Errors;
            return StatusCodes.Status400BadRequest;
        }

    }
}
