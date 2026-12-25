namespace CinemaTicketBooking.Models;

/// <summary>
/// Represents a completed or previewed cinema ticket booking.
/// </summary>
public sealed class Booking
{
    public string ReferenceCode { get; init; } = string.Empty;
    public Movie Movie { get; init; } = null!;
    public TicketCategory Category { get; init; }
    public int TicketCount { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal TotalPrice { get; init; }
    public IReadOnlyList<string> SelectedSeats { get; init; } = Array.Empty<string>();
    public DateTime BookedAt { get; init; } = DateTime.Now;
}
