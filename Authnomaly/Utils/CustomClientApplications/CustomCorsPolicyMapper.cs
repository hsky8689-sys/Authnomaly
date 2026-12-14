using Authnomaly.Domain;
using Microsoft.AspNetCore.Cors.Infrastructure;

namespace Authnomaly.Utils;

public class CustomCorsPolicyMapper
{
    // ASP.NET Core's CorsPolicy (what ICorsPolicyProvider returns for the name in RouteConfig.CorsPolicy)
    // Build() throws InvalidOperationException for origin "*" together with AllowCredentials
    public static CorsPolicy ToCorsPolicy(CustomCorsPolicy policy)
    {
        var builder = new CorsPolicyBuilder()
            .WithOrigins(policy.Origins.ToArray())
            .WithMethods(policy.Methods.ToArray())
            .WithHeaders(policy.Headers.ToArray())
            .WithExposedHeaders(policy.ExposedHeaders.ToArray());
        if (policy.AllowWildcardSubdomains)
            builder.SetIsOriginAllowedToAllowWildcardSubdomains();
        if (policy.AllowCredentials)
            builder.AllowCredentials();
        else
            builder.DisallowCredentials();
        if (policy.PreflightMaxAge is { } maxAge)
            builder.SetPreflightMaxAge(maxAge);
        return builder.Build();
    }
}