namespace BloodBank.Web.Components.Shared;

public static class Format
{
    /// <summary>Up to two initials for an avatar, ignoring text in parentheses.</summary>
    public static string Initials(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "?";
        var cleaned = name.Split('(')[0];
        var parts = cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(p => char.IsLetter(p[0]))
            .ToArray();
        if (parts.Length == 0) return name[..1].ToUpperInvariant();
        return parts.Length == 1
            ? parts[0][..1].ToUpperInvariant()
            : $"{parts[0][0]}{parts[^1][0]}".ToUpperInvariant();
    }

    public static string FirstName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "there";
        var parts = name.Split('(')[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var first = parts.FirstOrDefault(p => !p.EndsWith('.')) ?? parts.FirstOrDefault();
        return first ?? "there";
    }

    public static string DaysAgo(DateTime date)
    {
        int days = (DateTime.Today - date.Date).Days;
        return days switch
        {
            < 0 => "in the future",
            0 => "today",
            1 => "yesterday",
            < 30 => $"{days} days ago",
            < 365 => $"{days / 30} month{(days / 30 == 1 ? "" : "s")} ago",
            _ => $"{days / 365} year{(days / 365 == 1 ? "" : "s")} ago"
        };
    }

    /// <summary>Digits only, so "0300-123 4567" matches "03001234567".</summary>
    public static string Digits(string? value) =>
        value is null ? string.Empty : new string(value.Where(char.IsDigit).ToArray());
}
