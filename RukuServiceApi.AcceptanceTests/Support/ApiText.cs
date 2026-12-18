using System.Globalization;

namespace RukuServiceApi.AcceptanceTests.Support;

/// <summary>
/// Written once per app: the use-case flow's wording → what the API takes.
/// "15 Jan" is the next 15 January still ahead; "9 AM" is the "9:00 AM - 10:00 AM" slot.
/// </summary>
public static class ApiText
{
    private static readonly CultureInfo En = CultureInfo.GetCultureInfo("en-US");

    public static DateTime Date(string dayMonth)
    {
        var parsed = DateTime.ParseExact(dayMonth, "d MMM", En);
        var date = new DateTime(DateTime.Today.Year, parsed.Month, parsed.Day);
        return date > DateTime.Today ? date : date.AddYears(1);
    }

    public static DateTime DayOf(DateTime reference, int day) => new(reference.Year, reference.Month, day);

    /// <summary>The date format the Angular app sends: 2027-01-15.</summary>
    public static string ApiDate(DateTime date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static string Slot(string time)
    {
        var start = DateTime.ParseExact(time.Replace(" ", ""), new[] { "htt", "h:mmtt" }, En);
        return $"{start.ToString("h:mm tt", En)} - {start.AddHours(1).ToString("h:mm tt", En)}";
    }
}
