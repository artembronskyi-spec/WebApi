using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Rooms.Commands;
using Domain.Rooms;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("rooms")]
[ApiController]
public class RoomsController(
    ISender sender,
    IRoomQueries roomQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RoomDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await roomQueries.GetAllAsync(cancellationToken);
        return entities.Select(RoomDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RoomDto>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var entity = await roomQueries.GetByIdAsync(new RoomId(id), cancellationToken);

        return entity.Match<ActionResult<RoomDto>>(
            Some: r => RoomDto.FromDomainModel(r),
            None: () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<RoomDto>> Create(
        [FromBody] CreateRoomDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateRoomCommand
        {
            Number = request.Number,
            Description = request.Description,
            PricePerNight = request.PricePerNight,
            Floor = request.Floor,
            Type = request.Type,
            AmenityIds = request.AmenityIds ?? [],
            Attributes = request.Attributes
        };

        var result = await sender.Send(command, cancellationToken);

        return await result.Match<Task<ActionResult<RoomDto>>>(
            Right: async r =>
            {
                var fullRoom = await roomQueries.GetByIdAsync(r.Id, cancellationToken);
                return fullRoom.Match(
                    Some: loaded => RoomDto.FromDomainModel(loaded),
                    None: () => RoomDto.FromDomainModel(r));
            },
            Left: e => Task.FromResult<ActionResult<RoomDto>>(e.ToObjectResult()));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<RoomDto>> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateRoomDto request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateRoomCommand
        {
            Id = id,
            Number = request.Number,
            Description = request.Description,
            PricePerNight = request.PricePerNight,
            IsAvailable = request.IsAvailable,
            Floor = request.Floor,
            Type = request.Type,
            AmenityIds = request.AmenityIds ?? [],
            Attributes = request.Attributes
        };

        var result = await sender.Send(command, cancellationToken);

        return await result.Match<Task<ActionResult<RoomDto>>>(
            Right: async r =>
            {
                var fullRoom = await roomQueries.GetByIdAsync(r.Id, cancellationToken);
                return fullRoom.Match(
                    Some: loaded => RoomDto.FromDomainModel(loaded),
                    None: () => RoomDto.FromDomainModel(r));
            },
            Left: e => Task.FromResult<ActionResult<RoomDto>>(e.ToObjectResult()));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<RoomDto>> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteRoomCommand(new RoomId(id));
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<RoomDto>>(
            Right: r => RoomDto.FromDomainModel(r),
            Left: e => e.ToObjectResult());
    }

    [HttpPost("{id:guid}/images")]
    public async Task<ActionResult<RoomImageDto>> UploadImage(
        [FromRoute] Guid id,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("File is required.");
        }

        await using var stream = file.OpenReadStream();

        var command = new UploadRoomImageCommand
        {
            RoomId = id,
            OriginalName = file.FileName,
            Content = stream
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<RoomImageDto>>(
            Right: img => RoomImageDto.FromDomainModel(img),
            Left: e => e.ToObjectResult());
    }
}