using System.Net;
using Microsoft.AspNetCore.HttpOverrides;

namespace Devora.Api.Extensions;

public static class ProxyExtensions
{
    public static WebApplicationBuilder AddStagingProxy(this WebApplicationBuilder builder)
    {
        var proxyAddress = builder.Configuration["ReverseProxy:Address"];
        if (string.IsNullOrWhiteSpace(proxyAddress))
        {
            return builder;
        }

        var trustedProxy = IPAddress.Parse(proxyAddress);
        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.ForwardLimit = 1;
            options.RequireHeaderSymmetry = true;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
            options.KnownProxies.Add(trustedProxy);
        });

        return builder;
    }
}
