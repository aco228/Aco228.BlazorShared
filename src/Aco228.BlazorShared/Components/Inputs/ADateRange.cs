using System.Globalization;

namespace Aco228.BlazorShared.Components.Inputs;

// whole days, From and To both included
public record ADateRange(DateTime From, DateTime To)
{
    public int Days => (To - From).Days + 1;

    public static ADateRange Create(DateTime a, DateTime b)
        => a.Date <= b.Date ? new(a.Date, b.Date) : new(b.Date, a.Date);

    public static ADateRange Month(int year, int month)
        => new(new DateTime(year, month, 1), new DateTime(year, month, DateTime.DaysInMonth(year, month)));

    public static ADateRange LastDays(int days, DateTime today)
        => new(today.Date.AddDays(-(days - 1)), today.Date);

    public string ToDisplay()
    {
        var culture = CultureInfo.InvariantCulture;
        if (From == To)
            return From.ToString("MMM d, yyyy", culture);
        if (From.Day == 1 && To == From.AddMonths(1).AddDays(-1))
            return From.ToString("MMMM yyyy", culture);
        if (From.Year == To.Year)
            return $"{From.ToString("MMM d", culture)} – {To.ToString("MMM d, yyyy", culture)}";
        return $"{From.ToString("MMM d, yyyy", culture)} – {To.ToString("MMM d, yyyy", culture)}";
    }
}
