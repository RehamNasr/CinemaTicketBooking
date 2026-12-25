using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace CinemaTicketBooking.Controls;

/// <summary>
/// Interactive cinema seat map with curved Main Screen arc and clickable seats.
/// </summary>
public sealed class SeatMapControl : Control
{
    private const int Rows = 4;
    private const int Cols = 6;

    private readonly HashSet<string> _takenSeats = new() { "A1", "A6", "B3", "B4", "C2", "C5", "D1", "D6" };
    private readonly HashSet<string> _selectedSeats = new();
    private readonly Dictionary<string, Rect> _seatBounds = new();

    private static readonly IBrush AccentBrush = SolidColorBrush.Parse("#F59E0B");
    private static readonly IBrush TakenBrush = SolidColorBrush.Parse("#42382E");
    private static readonly IBrush AvailableBrush = SolidColorBrush.Parse("#584836");
    private static readonly IBrush MutedTextBrush = SolidColorBrush.Parse("#9CA3AF");

    public event EventHandler? SelectionChanged;

    public IReadOnlyList<string> SelectedSeats => _selectedSeats.OrderBy(s => s).ToList();
    public int AvailableCount => (Rows * Cols) - _takenSeats.Count;

    public SeatMapControl()
    {
        Cursor = new Cursor(StandardCursorType.Hand);
        MinHeight = 155;
    }

    public void ClearSelection()
    {
        _selectedSeats.Clear();
        InvalidateVisual();
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SelectDefaultSeats(int count)
    {
        _selectedSeats.Clear();
        foreach (string label in GetAllSeatLabels())
        {
            if (_takenSeats.Contains(label))
            {
                continue;
            }
            _selectedSeats.Add(label);
            if (_selectedSeats.Count >= count)
            {
                break;
            }
        }
        InvalidateVisual();
    }

    private static IEnumerable<string> GetAllSeatLabels()
    {
        for (int r = 0; r < Rows; r++)
        {
            char rowChar = (char)('A' + r);
            for (int c = 1; c <= Cols; c++)
            {
                yield return $"{rowChar}{c}";
            }
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        Point pos = e.GetPosition(this);

        foreach (var (label, bounds) in _seatBounds)
        {
            if (!bounds.Contains(pos) || _takenSeats.Contains(label))
            {
                continue;
            }

            if (!_selectedSeats.Remove(label))
            {
                _selectedSeats.Add(label);
            }

            InvalidateVisual();
            SelectionChanged?.Invoke(this, EventArgs.Empty);
            return;
        }
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        double w = Bounds.Width;
        double h = Bounds.Height;
        if (w <= 0 || h <= 0) return;

        // Draw curved Main Screen arc
        var arcGeometry = new StreamGeometry();
        using (var ctx = arcGeometry.Open())
        {
            ctx.BeginFigure(new Point(32, 22), false);
            ctx.QuadraticBezierTo(new Point(w / 2.0, 2), new Point(w - 32, 22));
        }
        context.DrawGeometry(null, new Pen(AccentBrush, 3.2, lineCap: PenLineCap.Round), arcGeometry);

        var screenText = new FormattedText(
            "الشاشة الرئيسية",
            System.Globalization.CultureInfo.CurrentCulture,
            FlowDirection.RightToLeft,
            new Typeface("Inter", FontStyle.Normal, FontWeight.Medium),
            11,
            MutedTextBrush);
        context.DrawText(screenText, new Point((w - screenText.Width) / 2.0, 18));

        // Compute seat grid
        _seatBounds.Clear();
        double topOffset = 40;
        double sidePadding = 14;
        double gridW = w - (sidePadding * 2);
        double gridH = h - topOffset - 4;

        double cellW = Math.Max(26, gridW / Cols);
        double cellH = Math.Max(24, gridH / Rows);
        double seatW = Math.Min(26, cellW - 10);
        double seatH = Math.Min(20, cellH - 8);

        for (int r = 0; r < Rows; r++)
        {
            char rowChar = (char)('A' + r);
            for (int c = 0; c < Cols; c++)
            {
                string label = $"{rowChar}{c + 1}";
                double x = sidePadding + c * cellW + (cellW - seatW) / 2.0;
                double y = topOffset + r * cellH + (cellH - seatH) / 2.0;

                Rect rect = new(x, y, seatW, seatH);
                _seatBounds[label] = rect;

                IBrush fill = _selectedSeats.Contains(label)
                    ? AccentBrush
                    : _takenSeats.Contains(label)
                        ? TakenBrush
                        : AvailableBrush;

                // Backrest
                context.DrawRectangle(fill, null, new Rect(rect.X + 3, rect.Y, rect.Width - 6, rect.Height - 6), 4, 4);
                // Seat base
                context.DrawRectangle(fill, null, new Rect(rect.X, rect.Y + rect.Height - 7, rect.Width, 7), 3, 3);
            }
        }
    }
}
