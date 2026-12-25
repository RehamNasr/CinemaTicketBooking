using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using CinemaTicketBooking.Models;
using CinemaTicketBooking.Services;

namespace CinemaTicketBooking.Views;

public partial class MainWindow : Window
{
    private readonly IReadOnlyList<Movie> _allMovies;
    private string _activeGenreFilter = "All";
    private bool _isSyncingSeats;

    public MainWindow()
    {
        InitializeComponent();
        _allMovies = MovieRepository.GetMovies();

        SeatMap.SelectionChanged += OnSeatMapSelectionChanged;

        LoadMoviesIntoForm();
        RenderMovieCatalog();
        RenderRunningShows();
        UpdateLivePricePreview();
    }

    private void LoadMoviesIntoForm()
    {
        CboMovie.ItemsSource = _allMovies;
        if (_allMovies.Count > 0)
        {
            CboMovie.SelectedIndex = 0;
        }
        SeatMap.SelectDefaultSeats((int)(NumTickets.Value ?? 1));
    }

    private void RenderMovieCatalog()
    {
        string query = TxtSearch.Text?.Trim() ?? string.Empty;
        IEnumerable<Movie> filtered = _allMovies.Where(m =>
            (_activeGenreFilter == "All" || m.Genre.Equals(_activeGenreFilter, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrEmpty(query) || m.Title.Contains(query, StringComparison.OrdinalIgnoreCase)));

        PopularMoviesPanel.Children.Clear();
        ContinueWatchingPanel.Children.Clear();

        foreach (Movie movie in filtered)
        {
            if (movie.IsPopular)
            {
                PopularMoviesPanel.Children.Add(CreatePopularMovieCard(movie));
            }
            else
            {
                ContinueWatchingPanel.Children.Add(CreateCompactMovieCard(movie));
            }
        }
    }

    private Control CreatePopularMovieCard(Movie movie)
    {
        var poster = new Border
        {
            Height = 115,
            CornerRadius = new CornerRadius(8),
            Background = CreatePosterGradient(movie),
            Padding = new Thickness(8),
            Child = new TextBlock
            {
                Text = movie.Genre,
                FontSize = 10.5,
                FontWeight = FontWeight.Bold,
                Foreground = SolidColorBrush.Parse("#E5E7EB")
            }
        };

        var btnBook = new Button
        {
            Content = "احجز الآن",
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        btnBook.Classes.Add("accent");
        btnBook.Click += (_, _) => SelectMovieInBookingForm(movie);

        var card = new Border
        {
            Width = 172,
            Margin = new Thickness(0, 0, 10, 10),
            Padding = new Thickness(8),
            CornerRadius = new CornerRadius(12),
            Background = SolidColorBrush.Parse("#1E2027"),
            Child = new StackPanel
            {
                Spacing = 4,
                Children =
                {
                    poster,
                    new TextBlock
                    {
                        Text = movie.Title,
                        FontSize = 12.5,
                        FontWeight = FontWeight.Bold,
                        Foreground = SolidColorBrush.Parse("#F9FAFB"),
                        TextTrimming = TextTrimming.CharacterEllipsis
                    },
                    new TextBlock
                    {
                        Text = movie.Studio,
                        FontSize = 10.5,
                        Foreground = SolidColorBrush.Parse("#9CA3AF"),
                        TextTrimming = TextTrimming.CharacterEllipsis
                    },
                    new TextBlock
                    {
                        Text = new string('★', movie.Rating) + new string('☆', Math.Max(0, 5 - movie.Rating)),
                        FontSize = 11.5,
                        Foreground = SolidColorBrush.Parse("#F59E0B")
                    },
                    btnBook
                }
            }
        };

        return card;
    }

    private Control CreateCompactMovieCard(Movie movie)
    {
        var poster = new Border
        {
            Height = 96,
            CornerRadius = new CornerRadius(8),
            Background = CreatePosterGradient(movie),
            Padding = new Thickness(8),
            Child = new TextBlock
            {
                Text = movie.Genre,
                FontSize = 10.5,
                FontWeight = FontWeight.Bold,
                Foreground = SolidColorBrush.Parse("#E5E7EB")
            }
        };

        var card = new Border
        {
            Width = 172,
            Margin = new Thickness(0, 0, 10, 10),
            Padding = new Thickness(8),
            CornerRadius = new CornerRadius(12),
            Background = SolidColorBrush.Parse("#1E2027"),
            Cursor = new Cursor(StandardCursorType.Hand),
            Child = new StackPanel
            {
                Spacing = 6,
                Children =
                {
                    poster,
                    new TextBlock
                    {
                        Text = movie.Title,
                        FontSize = 12,
                        FontWeight = FontWeight.Bold,
                        Foreground = SolidColorBrush.Parse("#F9FAFB"),
                        TextTrimming = TextTrimming.CharacterEllipsis
                    }
                }
            }
        };
        card.PointerPressed += (_, _) => SelectMovieInBookingForm(movie);
        return card;
    }

    private void RenderRunningShows()
    {
        RunningShowsPanel.Children.Clear();
        foreach (Movie movie in _allMovies.Take(4))
        {
            var row = new Border
            {
                Background = SolidColorBrush.Parse("#252730"),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(10, 7),
                Cursor = new Cursor(StandardCursorType.Hand),
                Child = new StackPanel
                {
                    Spacing = 2,
                    Children =
                    {
                        new TextBlock
                        {
                            Text = movie.Title,
                            FontSize = 11.5,
                            FontWeight = FontWeight.Bold,
                            Foreground = SolidColorBrush.Parse("#F9FAFB")
                        },
                        new TextBlock
                        {
                            Text = $"{movie.ShowsPerDay} عروض يومياً  •  {string.Join("، ", movie.Formats)}",
                            FontSize = 10,
                            Foreground = SolidColorBrush.Parse("#9CA3AF")
                        }
                    }
                }
            };
            row.PointerPressed += (_, _) => SelectMovieInBookingForm(movie);
            RunningShowsPanel.Children.Add(row);
        }
    }

    private static IBrush CreatePosterGradient(Movie movie) => new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.Parse(movie.PosterSecondaryHex), 0),
            new GradientStop(Color.Parse(movie.PosterAccentHex), 1)
        }
    };

    private void SelectMovieInBookingForm(Movie movie)
    {
        CboMovie.SelectedItem = movie;
        UpdateLivePricePreview();
    }

    private TicketCategory GetSelectedCategory()
    {
        if (RdoVip.IsChecked == true) return TicketCategory.VIP;
        if (RdoImax.IsChecked == true) return TicketCategory.IMAX;
        return TicketCategory.Standard;
    }

    private void UpdateLivePricePreview()
    {
        if (CboMovie.SelectedItem is not Movie movie)
        {
            LblLiveTotal.Text = "الإجمالي المتوقع: $0.00";
            return;
        }

        int count = (int)(NumTickets.Value ?? 1);
        TicketCategory category = GetSelectedCategory();
        decimal unitPrice = PricingService.CalculateUnitPrice(movie, category);
        decimal total = unitPrice * count;
        LblLiveTotal.Text = $"سعر التذكرة: ${unitPrice:F2}  •  الإجمالي: ${total:F2}";
    }

    private void OnNavClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button clicked) return;

        Button[] navs = { NavHome, NavFavourite, NavBonuses, NavFood, NavNotification, NavSetting, NavLogout };
        foreach (Button b in navs)
        {
            if (b == clicked) b.Classes.Add("active");
            else b.Classes.Remove("active");
        }

        if (clicked == NavLogout)
        {
            ClearBookingForm();
        }
    }

    private void OnGenreClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button clicked || clicked.Tag is not string genre) return;
        _activeGenreFilter = genre;

        foreach (var child in GenrePillsPanel.Children.OfType<Button>())
        {
            if (child == clicked) child.Classes.Add("active");
            else child.Classes.Remove("active");
        }

        RenderMovieCatalog();
    }

    private void OnSearchChanged(object? sender, TextChangedEventArgs e) => RenderMovieCatalog();

    private void OnBookFeaturedClicked(object? sender, RoutedEventArgs e)
    {
        Movie? featured = _allMovies.FirstOrDefault(m => m.Title == LblHeroTitle.Text);
        if (featured != null)
        {
            SelectMovieInBookingForm(featured);
        }
    }

    private void OnMovieSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (CboMovie.SelectedItem is Movie movie)
        {
            LblHeroTitle.Text = movie.Title;
            LblHeroSubtitle.Text = $"{movie.Studio}  •  {movie.Genre}  •  ${movie.BasePrice:F2} سعر التذكرة الأساسي";
            HeroBanner.Background = CreatePosterGradient(movie);
        }
        UpdateLivePricePreview();
    }

    private void OnTicketCountChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        if (!_isSyncingSeats)
        {
            _isSyncingSeats = true;
            SeatMap.SelectDefaultSeats((int)(NumTickets.Value ?? 1));
            _isSyncingSeats = false;
            LblSeatsAvailable.Text = $"{SeatMap.AvailableCount} مقعد متاح • {SeatMap.SelectedSeats.Count} محدد";
        }
        UpdateLivePricePreview();
    }

    private void OnSeatMapSelectionChanged(object? sender, EventArgs e)
    {
        int selected = SeatMap.SelectedSeats.Count;
        if (selected > 0 && !_isSyncingSeats)
        {
            _isSyncingSeats = true;
            NumTickets.Value = Math.Clamp(selected, 1, 20);
            _isSyncingSeats = false;
            UpdateLivePricePreview();
        }
        LblSeatsAvailable.Text = $"{SeatMap.AvailableCount} مقعد متاح • {selected} محدد";
    }

    private void OnCategoryChanged(object? sender, RoutedEventArgs e)
    {
        if (IsLoaded) UpdateLivePricePreview();
    }

    private void OnCalculateBookingClicked(object? sender, RoutedEventArgs e)
    {
        if (CboMovie.SelectedItem is not Movie movie)
        {
            TxtBookingDetails.Text = "يرجى اختيار فيلم أولاً.";
            return;
        }

        int count = (int)(NumTickets.Value ?? 0);
        if (count <= 0)
        {
            TxtBookingDetails.Text = "يرجى إدخال تذكرة واحدة على الأقل.";
            return;
        }

        TicketCategory category = GetSelectedCategory();
        Booking booking = PricingService.CreateBooking(movie, category, count, SeatMap.SelectedSeats);
        string seatsText = booking.SelectedSeats.Count > 0
            ? string.Join("، ", booking.SelectedSeats)
            : "تعيين تلقائي";

        TxtBookingDetails.Text =
            $"تم تأكيد الحجز ({booking.ReferenceCode})\n" +
            $"------------------------------------\n" +
            $"الفيلم    : {booking.Movie.Title}\n" +
            $"الفئة     : {PricingService.GetCategoryDisplayName(booking.Category)}\n" +
            $"التذاكر   : {booking.TicketCount}\n" +
            $"المقاعد   : {seatsText}\n" +
            $"سعر الفرد : ${booking.UnitPrice:F2}\n" +
            $"الإجمالي  : ${booking.TotalPrice:F2}\n" +
            $"التاريخ   : {booking.BookedAt:yyyy/MM/dd HH:mm}";
    }

    private void OnClearClicked(object? sender, RoutedEventArgs e) => ClearBookingForm();

    private void ClearBookingForm()
    {
        if (_allMovies.Count > 0)
        {
            CboMovie.SelectedIndex = 0;
        }
        RdoStandard.IsChecked = true;
        _isSyncingSeats = true;
        NumTickets.Value = 1;
        SeatMap.ClearSelection();
        _isSyncingSeats = false;
        LblSeatsAvailable.Text = $"{SeatMap.AvailableCount} مقعد متاح • 0 محدد";
        TxtBookingDetails.Text = "تم مسح النموذج.\nاختر الفيلم وعدد التذاكر وفئة التذكرة،\nثم اضغط على 'احسب واحجز'.";
        UpdateLivePricePreview();
    }
}
