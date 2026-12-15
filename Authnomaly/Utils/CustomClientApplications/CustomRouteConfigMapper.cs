using Authnomaly.Domain;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Utils;

public class CustomRouteConfigMapper
{
    // usable as routes.Select(CustomRouteConfigMapper.ToRouteConfig)
    // needs loaded: Cluster, TimeoutPolicy, CorsPolicy, TransformsConfig.Transforms (a navigation that wasn't Include-d reads as null)
    public static RouteConfig ToRouteConfig(CustomRouteConfig route)
    {
        CustomClusterConfig cluster = route.Cluster
            ?? throw new InvalidOperationException($"Route '{route.Id}': Cluster not loaded (Include(r => r.Cluster))");
        return new RouteConfig
        {
            RouteId = route.Id.ToString(),
            Match = route.Match,
            Order = route.Order,
            ClusterId = cluster.Id.ToString(),
            MaxRequestBodySize = route.MaxRequestBodySize,
            Timeout = route.Timeout,
            // YARP takes policy NAMES; our policies are named by their Id
            TimeoutPolicy = route.TimeoutPolicy?.Id.ToString(),
            CorsPolicy = route.CorsPolicy?.Id.ToString(),
            Metadata = route.Metadata,
            Transforms = route.TransformsConfig is null ? null : CustomTransformsConfigMapper.ToTransforms(route.TransformsConfig),
            // AuthorizationPolicy, RateLimiterPolicy, OutputCachePolicy: left null, out of the thesis scope
        };
    }
}