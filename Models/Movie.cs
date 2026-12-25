namespace CinemaTicketBooking.Models;

/// <summary>
/// Represents a movie available for ticket booking in MOVIEBOOK.
/// </summary>
public sealed class Movie
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Studio { get; init; } = string.Empty;
    public string Genre { get; init; } = "Movie";
    public decimal BasePrice { get; init; }
    public int Rating { get; init; } = 5;
    public int ShowsPerDay { get; init; } = 4;
    public string[] Formats { get; init; } = new[] { "2D", "English" };
    public string PosterAccentHex { get; init; } = "#F59E0B";
    public string PosterSecondaryHex { get; init; } = "#1E293B";
    public bool IsPopular { get; init; } = true;

    public override string ToString() => $"{Title} (${BasePrice:F2})";
}
