using System.Globalization;
using Microsoft.AspNetCore.Html;

namespace DotForum.Web.Extensions;

public static class DateTimeExtensions
{
    // Renders a UTC date as <time>; site.js converts it to the visitor's time zone.
    public static IHtmlContent ToDisplay(this DateTime utc)
    {
        var iso = utc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
        var fallback = utc.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
        return new HtmlString($"<time datetime=\"{iso}\">{fallback} UTC</time>");
    }
}
