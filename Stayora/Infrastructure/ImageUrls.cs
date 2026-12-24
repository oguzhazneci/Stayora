using Microsoft.AspNetCore.WebUtilities;

namespace Stayora.Infrastructure;

public static class ImageUrls
{
    // Unsplash resizes on request; asking for the displayed width avoids downloading 1200px images into 400px slots.
    public static string Sized(string url, int width)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Host != "images.unsplash.com") return url;

        var query = QueryHelpers.ParseQuery(uri.Query);
        query["w"] = width.ToString();
        return QueryHelpers.AddQueryString(uri.GetLeftPart(UriPartial.Path), query);
    }

    public static string SrcSet(string url, params int[] widths) => string.Join(", ", widths.Select(width => $"{Sized(url, width)} {width}w"));
}