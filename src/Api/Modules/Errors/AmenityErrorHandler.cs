using Application.Amenities.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class AmenityErrorHandler
{
    public static ObjectResult ToObjectResult(this AmenityException exception)
    {
        return new ObjectResult(exception.Message)
        {
            StatusCode = exception switch
            {
                AmenityNotFoundException => StatusCodes.Status404NotFound,
                AmenityAlreadyExistsException => StatusCodes.Status409Conflict,
                AmenityUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Amenity error handler does not support this exception")
            }
        };
    }
}