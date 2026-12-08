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
public class RoomsController(ISender sender, IRoomQueries roomQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RoomDto>>> GetRooms(CancellationToken cancellationToken)
    {
        var rooms = await roomQueries.GetAllAsync(cancellationToken);
        var dtos = rooms.Select(RoomDto.FromDomainModel).ToList();
        return Ok(dtos);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RoomDto>> GetRoom(Guid id, CancellationToken cancellationToken)
    {
        var roomOption = await roomQueries.GetByIdAsync(new RoomId(id), cancellationToken);

        return roomOption.Match<ActionResult<RoomDto>>(
            Some: room => Ok(RoomDto.FromDomainModel(room)),
            None: () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<RoomDto>> CreateRoom(
        [FromBody] CreateRoomDto request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreateRoomCommand
        {
            Number = request.Number,
            Description = request.Description,
            PricePerNight = request.PricePerNight,
            Floor = request.Floor,
            Type = request.Type,
            AmenityIds = request.AmenityIds?.ToList() ?? []
        }, cancellationToken);

        return result.Match<ActionResult<RoomDto>>(
            Right: room =>
            {
                var dto = RoomDto.FromDomainModel(room);
                return CreatedAtAction(nameof(GetRoom), new { id = dto.Id }, dto);
            },
            Left: exception => exception.ToProblemDetails());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<RoomDto>> UpdateRoom(
        Guid id,
        [FromBody] UpdateRoomDto request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateRoomCommand
        {
            Id = id,
            Number = request.Number,
            Description = request.Description,
            PricePerNight = request.PricePerNight,
            IsAvailable = request.IsAvailable,
            Floor = request.Floor,
            Type = request.Type,
            AmenityIds = request.AmenityIds?.ToList() ?? []
        }, cancellationToken);

        return result.Match<ActionResult<RoomDto>>(
            Right: room => Ok(RoomDto.FromDomainModel(room)),
            Left: exception => exception.ToProblemDetails());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteRoom(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteRoomCommand(new RoomId(id)), cancellationToken);

        return result.Match<IActionResult>(
            Right: _ => NoContent(),
            Left: exception => exception.ToProblemDetails());
    }
}