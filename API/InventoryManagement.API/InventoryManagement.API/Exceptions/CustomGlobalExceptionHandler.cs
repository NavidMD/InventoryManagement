using InventoryManagement.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using System.Security.Authentication;
using ApplicationException = InventoryManagement.Application.Exceptions.ApplicationException;

namespace InventoryManagement.API.Exceptions
{
    public class CustomGlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            int statusCode; //200,400,500,...
            string errorCode; //همون متن انگلیسی با حروف بزرگ
            string message = exception.Message; //متن فارسی خطا
            switch (exception)
            {
                case DuplicateUserException or InsufficientInventoryException:
                    statusCode = StatusCodes.Status409Conflict;
                    break;
                case EmployeeNotFoundException or UserNotFoundException or ReceiptNotFoundException or ProductNotFoundException:
                    statusCode = StatusCodes.Status404NotFound;
                    break;
                case InvalidOtpException or OtpExpiredException or InvalidCredentialsException:
                    statusCode = StatusCodes.Status400BadRequest;
                    break;
                case InvalidRefreshTokenException:
                    statusCode = StatusCodes.Status401Unauthorized;
                    break;
                case ExtensionNotSupportedException:
                    statusCode = StatusCodes.Status415UnsupportedMediaType;
                    break;
                case MaxImageSizeException:
                    statusCode = StatusCodes.Status413PayloadTooLarge;
                    break;
                default:
                    statusCode = StatusCodes.Status500InternalServerError;
                    message = "خطای غیر منتظره ای رخ داده است!";
                    break;
            }
            if (exception is ApplicationException applicationException)
            {
                errorCode = applicationException.ErrorCode;
            }
            else
            {
                errorCode = "INTERNAL_SERVER_ERROR";
            }

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(
                new
                {
                    errorCode,
                    message
                },
                cancellationToken
            );
            return true;
        }
    }
}
