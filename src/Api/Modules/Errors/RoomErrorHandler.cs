using Application.Rooms.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class RoomErrorHandler
{
    public static ObjectResult ToObjectResult(this RoomException exception)
    {
        return new ObjectResult(exception.Message)
        {
            StatusCode = exception switch
            {
                RoomNotFoundException => StatusCodes.Status404NotFound,
                RoomAlreadyExistsException => StatusCodes.Status409Conflict,
                RoomAmenitiesNotFoundException => StatusCodes.Status400BadRequest,
                RoomUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Room error handler does not support this exception")
            }
        };
    }
}