namespace Stayora.Infrastructure;

public static class SecurityHeaders
{
    // Scripts and styles only from our origin; images also from Unsplash (house photos) and OpenStreetMap (map tiles); data: covers the SVG icons inside Bootstrap's CSS.
    private const string Policy = "default-src 'self'; script-src 'self'{0}; style-src 'self'; img-src 'self' data: https://images.unsplash.com https://tile.openstreetmap.org; font-src 'self'; connect-src 'self'{0}; frame-ancestors 'none'; form-action 'self'; base-uri 'self'; object-src 'none'";

    // Visual Studio's browser refresh and Browser Link load from other localhost ports during development only.
    private const string DevelopmentSources = " http://localhost:* https://localhost:* ws://localhost:* wss://localhost:*";

    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app, bool isDevelopment)
    {
        var policy = string.Format(Policy, isDevelopment ? DevelopmentSources : string.Empty);
        return app.Use(async (context, next) =>
        {
            var headers = context.Response.Headers;
            headers.ContentSecurityPolicy = policy;
            // Still sends our origin to OpenStreetMap, which its tile usage policy requires.
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            headers.XContentTypeOptions = "nosniff";
            headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
            await next();
        });
    }
}