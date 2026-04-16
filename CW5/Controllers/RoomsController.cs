using CW5.Dtos;
using Microsoft.AspNetCore.Mvc;
using CW5.Repositories;
namespace CW5.Controllers;

[ApiController]
[Route("rooms")]
public class RoomsController : ControllerBase
{
    public List<Room> Rooms => RoomRepository.Rooms;
    
    [HttpGet]
    public IActionResult GetAllRooms()
    {
        return Ok(Rooms.Select(room => new GetRoomDto
        (
            room.Id,
            room.Name,
            room.BuildingCode,
            room.Floor,
            room.Capacity,
            room.HasProjector,
            room.IsActive
        )));
    }

    [HttpGet]
    [Route("{id:int}")]
    public IActionResult GetRoom(int id)
    {
        Room? room = Rooms.FirstOrDefault(r => r.Id == id);
        if(room is null)
            return NotFound("Room not found");
        return Ok(new GetRoomDto
        (
            room.Id,
            room.Name,
            room.BuildingCode,
            room.Floor,
            room.Capacity,
            room.HasProjector,
            room.IsActive
        ));
    }

    [HttpGet]
    [Route("building/{buildingCode}")]
    public IActionResult GetRoomsByBuildingCode(string buildingCode)
    {
        var rooms = Rooms.Where(r => r.BuildingCode == buildingCode).Select(room => new GetRoomDto
        (
            room.Id,
            room.Name,
            room.BuildingCode,
            room.Floor,
            room.Capacity,
            room.HasProjector,
            room.IsActive
        ));
        return Ok(rooms);
    }
    
    // GET /api/rooms?minCapacity=20&hasProjector=true&activeOnly=true
    [HttpGet]
    [Route("~/api/rooms")]
    public IActionResult GetRooms(int? minCapacity = null, bool? hasProjector = null, bool? activeOnly = null)
    {
        try
        {
            var rooms =
                from room in Rooms
                where (minCapacity is null || room.Capacity >= minCapacity) &&
                      (hasProjector is null || room.HasProjector == hasProjector) &&
                      (activeOnly is null || activeOnly == false || room.IsActive)
                select room;

            return Ok(rooms.Select(room => new GetRoomDto
            (
                room.Id,
                room.Name,
                room.BuildingCode,
                room.Floor,
                room.Capacity,
                room.HasProjector,
                room.IsActive
            )));
        }catch(ArgumentException e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpPost]
    [Route("../api/rooms")]
    public IActionResult CreateRoom([FromBody] CreateRoomDto newRoom)
    {
        Room room;
        try
        {
            room = new Room
            (
                Rooms.Max(r => r.Id) + 1,
                newRoom.Name,
                newRoom.BuildingCode,
                newRoom.Floor,
                newRoom.Capacity,
                newRoom.HasProjector,
                newRoom.IsActive
            );
        }
        catch(ArgumentException e)
        {
            return BadRequest(e.Message);
        }
        Rooms.Add(room);
        return CreatedAtAction(nameof(GetRoom), new { id = room.Id });
    }
}