using Api.Dtos;
using Application.Common.Interfaces.Queries;
using Application.Rooms.Commands;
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
        var rooms = await roomQueries.GetAll(cancellationToken);
        var dtos = rooms.Select(RoomDto.FromDomainModel).ToList();
        return Ok(dtos);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RoomDto>> GetRoom(Guid id, CancellationToken cancellationToken)
    {
        var room = await roomQueries.GetById(id, cancellationToken);
        if (room is null)
        {
            return NotFound();
        }

        return Ok(RoomDto.FromDomainModel(room));
    }

    [HttpPost]
    public async Task<ActionResult<RoomDto>> CreateRoom(
        [FromBody] CreateRoomDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var room = await sender.Send(new CreateRoomCommand
            {
                Number = request.Number,
                PricePerNight = request.PricePerNight,
                Floor = request.Floor,
                Type = request.Type
            }, cancellationToken);
            var dto = RoomDto.FromDomainModel(room);
            return CreatedAtAction(nameof(GetRoom), new { id = dto.Id }, dto);
        }
        catch (ArgumentException exception)
        {
            return Conflict(exception.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<RoomDto>> UpdateRoom(
        Guid id,
        [FromBody] UpdateRoomDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updatedRoom = await sender.Send(new UpdateRoomCommand
            {
                Id = id,
                Number = request.Number,
                PricePerNight = request.PricePerNight,
                IsAvailable = request.IsAvailable,
                Floor = request.Floor,
                Type = request.Type
            }, cancellationToken);
            if (updatedRoom is null)
            {
                return NotFound();
            }

            return Ok(RoomDto.FromDomainModel(updatedRoom));
        }
        catch (ArgumentException exception)
        {
            return Conflict(exception.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteRoom(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await sender.Send(new DeleteRoomCommand(id), cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}