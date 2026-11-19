using RoomHub.Api.Domain.Common;

namespace RoomHub.Api.Domain.Rooms;

public static class RoomErrors
{
    public static Error NameRequired =>
        Error.Validation("InvalidName", "Room name is required.");

    public static Error CapacityMustBePositive =>
        Error.Validation("InvalidCapacity", "Capacity must be positive.");

    public static Error NotFound =>
        Error.NotFound("RoomNotFound", "The room does not exist.");
}
