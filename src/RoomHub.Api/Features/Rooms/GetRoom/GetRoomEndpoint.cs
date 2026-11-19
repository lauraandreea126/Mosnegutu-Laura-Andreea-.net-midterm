using RoomHub.Api.Services;

namespace RoomHub.Api.Features.Rooms.GetRoom;

public sealed record RoomResponse(Guid Id, string Name, int Capacity);

public static class GetRoomEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapGet("/{id:guid}", Handle);

    private static IResult Handle(Guid id, RoomService service)
    {
        var room = service.Get(id);
        return Results.Ok(new RoomResponse(room.Id, room.Name, room.Capacity));
    }
}
