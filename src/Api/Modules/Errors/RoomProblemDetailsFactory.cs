using Application.Rooms.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class RoomProblemDetailsFactory
{
    public static ObjectResult ToProblemDetails(this RoomException exception)
    {
        return exception switch
        {
            RoomAlreadyExistsException => new ConflictObjectResult(exception.Message),
            RoomNotFoundException => new NotFoundObjectResult(exception.Message),
            _ => new ObjectResult(exception.Message) { StatusCode = 500 }
        };
    }
}