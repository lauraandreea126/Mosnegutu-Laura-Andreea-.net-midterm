using RoomHub.Api.Domain.Common;

namespace RoomHub.Api.Domain.Bookings;

public static class BookingErrors
{
    public static Error RoomNotFound =>
        Error.NotFound("RoomNotFound", "The room does not exist.");

    public static Error BookingNotFound =>
        Error.NotFound("BookingNotFound", "The booking does not exist.");

    public static Error BookedByRequired =>
        Error.Validation("InvalidBookedBy", "BookedBy is required.");

    public static Error InvalidRange =>
        Error.Validation("InvalidRange", "The end must be after the start.");

    public static Error InvalidAttendees =>
        Error.Validation("InvalidAttendees", "Attendees must be positive.");

    public static Error AttendeesExceedCapacity =>
        Error.Validation("AttendeesExceedCapacity", "The room does not have enough seats.");

    public static Error StartsInPast =>
        Error.Validation("BookingStartsInPast", "A booking cannot start in the past.");

    public static Error DurationTooLong =>
        Error.Validation("BookingTooLong", "A booking cannot be longer than four hours.");

    public static Error RoomOccupied =>
        Error.Conflict("RoomOccupied", "The room is occupied in this interval.");
}
