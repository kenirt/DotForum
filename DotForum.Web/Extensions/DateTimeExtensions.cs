namespace DotForum.Web.Extensions;

public static class DateTimeExtensions
{
    public static string ToDisplay(this DateTime utc) =>
        DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime().ToString("dd.MM.yyyy HH:mm");
}
