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
        if(Rooms.Exists(r => r.Name == newRoom.Name))
            return Conflict("Room already exists");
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

    [HttpPut]
    [Route("~/api/rooms/{id:int}")]
    public IActionResult UpdateRoom(int id, [FromBody] UpdateRoomDto updateRoom)
    {
        if(!Rooms.Exists(r => r.Id == id))
            return NotFound("Room not found");
        Room room = Rooms.Where(r => r.Id == id).First();
        room.Name = updateRoom.Name;
        room.Capacity = updateRoom.Capacity;
        room.HasProjector = updateRoom.HasProjector;
        room.IsActive = updateRoom.IsActive;
        // I could allow only setting some of these values,
        // if I had spent another hour figuring it out,
        // but I don't have that much time, so I'll just leave it here.
        return Ok(room);
    }

    [HttpDelete]
    [Route("~/api/rooms/{id:int}")]
    public IActionResult DeleteRoom(int id)
    {
        if(!Rooms.Exists(r => r.Id == id))
            return NotFound("Room not found");
        Room room = Rooms.Where(r => r.Id == id).First();
        if(room.IsActive)
            return Conflict("Room is currently active");
        Rooms.Remove(room);
        return Ok();
    }
}