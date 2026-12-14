using Authnomaly.Domain;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Utils;

public class ClusterCustomHttpClientConfigMapper
{
    public static HttpClientConfig? ToHttpClientConfig(ClusterCustomHttpClientConfig? client)
    {
        if (client is null) return null;
        return new HttpClientConfig
        {
            SslProtocols = client.SslProtocols,
            DangerousAcceptAnyServerCertificate = client.AcceptAnyServerCertificate,
            MaxConnectionsPerServer = client.MaxConnectionsPerServer,
            EnableMultipleHttp2Connections = client.EnableMultipleHttp2Connections,
            RequestHeaderEncoding = client.RequestHeaderEncoding,
            ResponseHeaderEncoding = client.ResponseHeaderEncoding,
            // ProxyAddress null = no web proxy
            WebProxy = client.ProxyAddress is null
                ? null
                : new WebProxyConfig
                {
                    Address = client.ProxyAddress,
                    BypassOnLocal = client.ProxyBypassOnLocal,
                    UseDefaultCredentials = client.ProxyUseDefaultCredentials,
                },
        };
    }
}