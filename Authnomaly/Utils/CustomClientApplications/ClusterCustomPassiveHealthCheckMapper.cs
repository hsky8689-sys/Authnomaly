using Authnomaly.Domain;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Utils;

public class ClusterCustomPassiveHealthCheckMapper
{
    public static PassiveHealthCheckConfig? ToPassiveHealthCheckConfig(ClusterCustomPassiveHealthCheck? passive)
    {
        if (passive is null) return null;
        return new PassiveHealthCheckConfig
        {
            Enabled = passive.Enabled,
            Policy = passive.Policy,
            ReactivationPeriod = passive.ReactivationPeriod,
        };
    }
}