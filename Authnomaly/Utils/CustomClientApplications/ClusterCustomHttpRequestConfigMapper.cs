using Authnomaly.Domain;
using Yarp.ReverseProxy.Forwarder;

namespace Authnomaly.Utils;

public class ClusterCustomHttpRequestConfigMapper
{
    public static ForwarderRequestConfig? ToForwarderRequestConfig(ClusterCustomHttpRequestConfig? request)
    {
        if (request is null) return null;
        return new ForwarderRequestConfig
        {
            ActivityTimeout = request.ActivityTimeout,
            Version = request.Version,
            VersionPolicy = request.HttpVersionPolicy,
            // AllowResponseBuffering: left null (YARP default: no buffering)
        };
    }
}