using Api.Dtos;
using Api.Modules.Errors;
using Application.Amenities.Commands;
using Application.Common.Interfaces.Queries;
using Domain.Amenities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("amenities")]
[ApiController]
public class AmenitiesController(
    ISender sender,
    IAmenityQueries amenityQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AmenityDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await amenityQueries.GetAllAsync(cancellationToken);
        return entities.Select(AmenityDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AmenityDto>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var entity = await amenityQueries.GetByIdAsync(new AmenityId(id), cancellationToken);

        return entity.Match<ActionResult<AmenityDto>>(
            Some: a => AmenityDto.FromDomainModel(a),
            None: () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<AmenityDto>> Create(
        [FromBody] CreateAmenityDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateAmenityCommand
        {
            Name = request.Name
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<AmenityDto>>(
            Right: a => AmenityDto.FromDomainModel(a),
            Left: e => e.ToObjectResult());
    }
}