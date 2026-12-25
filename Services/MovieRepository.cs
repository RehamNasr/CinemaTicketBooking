using CinemaTicketBooking.Models;

namespace CinemaTicketBooking.Services;

/// <summary>
/// Provides the Arabic-localized catalog of movies shown in MOVIEBOOK.
/// </summary>
public static class MovieRepository
{
    public static IReadOnlyList<Movie> GetMovies() => new List<Movie>
    {
        new()
        {
            Id = 1,
            Title = "نهاية العالم (The World's End)",
            Studio = "يونيفرسال بيكتشرز",
            Genre = "كوميديا",
            BasePrice = 12.00m,
            Rating = 5,
            ShowsPerDay = 4,
            Formats = new[] { "2D", "إنجليزي" },
            PosterAccentHex = "#F59E0B",
            PosterSecondaryHex = "#442A18",
            IsPopular = false
        },
        new()
        {
            Id = 2,
            Title = "المنتقمون: نهاية اللعبة",
            Studio = "مارفل ستوديوز",
            Genre = "أفلام",
            BasePrice = 14.00m,
            Rating = 5,
            ShowsPerDay = 5,
            Formats = new[] { "2D", "عربي", "إنجليزي" },
            PosterAccentHex = "#DC2626",
            PosterSecondaryHex = "#312E81",
            IsPopular = true
        },
        new()
        {
            Id = 3,
            Title = "أفاتار 2",
            Studio = "أفلام هوليوود",
            Genre = "أنيميشن",
            BasePrice = 15.00m,
            Rating = 5,
            ShowsPerDay = 4,
            Formats = new[] { "3D", "إنجليزي" },
            PosterAccentHex = "#0EA5E9",
            PosterSecondaryHex = "#0F3460",
            IsPopular = true
        },
        new()
        {
            Id = 4,
            Title = "قراصنة الكاريبي",
            Studio = "أفلام هوليوود",
            Genre = "دراما",
            BasePrice = 12.50m,
            Rating = 5,
            ShowsPerDay = 2,
            Formats = new[] { "2D", "3D", "عربي" },
            PosterAccentHex = "#EAB308",
            PosterSecondaryHex = "#1E3A3A",
            IsPopular = true
        },
        new()
        {
            Id = 5,
            Title = "آيرون مان 3",
            Studio = "أفلام هوليوود",
            Genre = "أفلام",
            BasePrice = 13.00m,
            Rating = 5,
            ShowsPerDay = 6,
            Formats = new[] { "2D", "3D", "عربي", "إنجليزي" },
            PosterAccentHex = "#EF4444",
            PosterSecondaryHex = "#581C1C",
            IsPopular = true
        },
        new()
        {
            Id = 6,
            Title = "ثور أودينسون",
            Studio = "مارفل ستوديوز",
            Genre = "مسلسلات",
            BasePrice = 13.50m,
            Rating = 5,
            ShowsPerDay = 3,
            Formats = new[] { "3D", "إنجليزي" },
            PosterAccentHex = "#38BDF8",
            PosterSecondaryHex = "#1E293B",
            IsPopular = false
        },
        new()
        {
            Id = 7,
            Title = "المتحولون",
            Studio = "باراماونت بيكتشرز",
            Genre = "أفلام",
            BasePrice = 12.00m,
            Rating = 4,
            ShowsPerDay = 3,
            Formats = new[] { "2D", "إنجليزي" },
            PosterAccentHex = "#F97316",
            PosterSecondaryHex = "#27272A",
            IsPopular = false
        },
        new()
        {
            Id = 8,
            Title = "سريع وغاضب",
            Studio = "يونيفرسال بيكتشرز",
            Genre = "دراما",
            BasePrice = 12.50m,
            Rating = 4,
            ShowsPerDay = 4,
            Formats = new[] { "2D", "إنجليزي" },
            PosterAccentHex = "#FBBF24",
            PosterSecondaryHex = "#18181B",
            IsPopular = false
        }
    };
}
