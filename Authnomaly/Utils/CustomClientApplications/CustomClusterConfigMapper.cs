using Authnomaly.Domain;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Utils;

public class CustomClusterConfigMapper
{
    // usable as clusters.Select(CustomClusterConfigMapper.ToClusterConfig)
    // needs loaded: Destinations, PassiveHealthCheck, ActiveHealthCheck, CustomHttpClientConfig, CustomHttpRequestConfig, CustomSessionAffinity
    // (Destinations not Include-d = an empty list = a cluster with no backend, YARP answers 503)
    public static ClusterConfig ToClusterConfig(CustomClusterConfig cluster)
    {
        return new ClusterConfig
        {
            ClusterId = cluster.Id.ToString(),
            LoadBalancingPolicy = cluster.LoadBalancingPolicy,
            SessionAffinity = ClusterCustomSessionAffinityMapper.ToSessionAffinityConfig(cluster.CustomSessionAffinity),
            HealthCheck = ToHealthCheckConfig(cluster),
            HttpClient = ClusterCustomHttpClientConfigMapper.ToHttpClientConfig(cluster.CustomHttpClientConfig),
            HttpRequest = ClusterCustomHttpRequestConfigMapper.ToForwarderRequestConfig(cluster.CustomHttpRequestConfig),
            Metadata = cluster.Metadata,
            Destinations = ClusterCustomDestinationMapper.ToDestinations(cluster.Destinations),
        };
    }

    // HealthCheckConfig has no entity of its own: active + passive + AvailableDestinationsPolicy from the cluster
    private static HealthCheckConfig? ToHealthCheckConfig(CustomClusterConfig cluster)
    {
        if (cluster.ActiveHealthCheck is null && cluster.PassiveHealthCheck is null && cluster.AvailableDestinationsPolicy is null)
            return null;
        return new HealthCheckConfig
        {
            Active = ClusterCustomActiveHealthCheckMapper.ToActiveHealthCheckConfig(cluster.ActiveHealthCheck),
            Passive = ClusterCustomPassiveHealthCheckMapper.ToPassiveHealthCheckConfig(cluster.PassiveHealthCheck),
            AvailableDestinationsPolicy = cluster.AvailableDestinationsPolicy,
        };
    }
}