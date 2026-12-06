using Microsoft.AspNetCore.Http;

namespace Blocks.AspNetCore.Extensions;

public static class Extensions
{
    public static string? BaseUrl(this HttpRequest request)
    {
        if (request == null) return null;
        var uriBuilder = new UriBuilder
        {
            Scheme = request.Scheme,
            Host = request.Host.Host,
            Port = request.Host.Port ?? -1
        };
        if (uriBuilder.Uri.IsDefaultPort)
        {
            uriBuilder.Port = -1;
        }
        return uriBuilder.Uri.AbsoluteUri;
    }

    public static string GetLocalIpAddress(this HttpContext context)
    {
        var forwardedForHeader = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedForHeader))
        {
            var ipAddresses = forwardedForHeader.Split(',');
            if (ipAddresses.Length > 0)
            {
                return ipAddresses[0].Trim();
            }
        }
        return context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
    }
}
