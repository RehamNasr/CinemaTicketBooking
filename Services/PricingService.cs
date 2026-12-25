using CinemaTicketBooking.Models;

namespace CinemaTicketBooking.Services;

/// <summary>
/// Calculates ticket unit prices, category surcharges, and total booking cost.
/// </summary>
public static class PricingService
{
    public static decimal GetCategorySurcharge(TicketCategory category) => category switch
    {
        TicketCategory.Standard => 0.00m,
        TicketCategory.VIP => 5.00m,
        TicketCategory.IMAX => 8.00m,
        _ => 0.00m
    };

    public static string GetCategoryDisplayName(TicketCategory category) => category switch
    {
        TicketCategory.Standard => "عادي (+$0.00)",
        TicketCategory.VIP => "VIP (+$5.00)",
        TicketCategory.IMAX => "آيماكس 3D (+$8.00)",
        _ => category.ToString()
    };

    public static decimal CalculateUnitPrice(Movie movie, TicketCategory category)
    {
        ArgumentNullException.ThrowIfNull(movie);
        return movie.BasePrice + GetCategorySurcharge(category);
    }

    public static Booking CreateBooking(
        Movie movie,
        TicketCategory category,
        int ticketCount,
        IReadOnlyList<string> selectedSeats)
    {
        ArgumentNullException.ThrowIfNull(movie);
        if (ticketCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ticketCount), "Ticket count must be at least 1.");
        }

        decimal unitPrice = CalculateUnitPrice(movie, category);
        decimal totalPrice = unitPrice * ticketCount;

        return new Booking
        {
            ReferenceCode = $"MB-{Random.Shared.Next(100000, 999999)}",
            Movie = movie,
            Category = category,
            TicketCount = ticketCount,
            UnitPrice = unitPrice,
            TotalPrice = totalPrice,
            SelectedSeats = selectedSeats,
            BookedAt = DateTime.Now
        };
    }
}
