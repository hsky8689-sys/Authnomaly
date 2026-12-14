using Authnomaly.Domain;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Utils;

public class ClusterCustomActiveHealthCheckMapper
{
    public static ActiveHealthCheckConfig? ToActiveHealthCheckConfig(ClusterCustomActiveHealthCheck? active)
    {
        if (active is null) return null;
        return new ActiveHealthCheckConfig
        {
            Enabled = active.Enabled,
            Interval = active.Interval,
            Timeout = active.Timeout,
            Policy = active.Policy,
            Path = active.Path,
            Query = active.Query,
        };
    }
}