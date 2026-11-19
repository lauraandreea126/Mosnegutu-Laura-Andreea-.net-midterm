using RoomHub.Api.Domain.Common;

namespace RoomHub.Api.Domain.Bookings;

public enum BookingStatus
{
    Active,
    Cancelled
}

public sealed class Booking
{
    private Booking()
    {
    }

    public Guid Id { get; private set; }
    public Guid RoomId { get; private set; }
    public string BookedBy { get; private set; } = string.Empty;
    public DateTime StartUtc { get; private set; }
    public DateTime EndUtc { get; private set; }
    public int Attendees { get; private set; }
    public BookingStatus Status { get; private set; }

    public static Result<Booking> Create(
        Guid roomId,
        string? bookedBy,
        DateTime startUtc,
        DateTime endUtc,
        int attendees,
        int roomCapacity,
        DateTime nowUtc)
    {
        if (string.IsNullOrWhiteSpace(bookedBy))
        {
            return Result<Booking>.Failure(BookingErrors.BookedByRequired);
        }

        if (endUtc <= startUtc)
        {
            return Result<Booking>.Failure(BookingErrors.InvalidRange);
        }

        if (attendees <= 0)
        {
            return Result<Booking>.Failure(BookingErrors.InvalidAttendees);
        }

        if (attendees > roomCapacity)
        {
            return Result<Booking>.Failure(BookingErrors.AttendeesExceedCapacity);
        }

        if (startUtc < nowUtc)
        {
            return Result<Booking>.Failure(BookingErrors.StartsInPast);
        }

        if (endUtc - startUtc > TimeSpan.FromHours(4))
        {
            return Result<Booking>.Failure(BookingErrors.DurationTooLong);
        }

        return Result<Booking>.Success(new Booking
        {
            Id = Guid.NewGuid(),
            RoomId = roomId,
            BookedBy = bookedBy.Trim(),
            StartUtc = startUtc,
            EndUtc = endUtc,
            Attendees = attendees,
            Status = BookingStatus.Active
        });
    }

    public void Cancel()
    {
        Status = BookingStatus.Cancelled;
    }
}
