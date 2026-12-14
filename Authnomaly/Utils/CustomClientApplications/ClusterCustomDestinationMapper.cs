using Authnomaly.Domain;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Utils;

public class ClusterCustomDestinationMapper
{
    // YARP's Destinations dictionary: key = DestinationId (unique per cluster in the DB)
    public static IReadOnlyDictionary<string, DestinationConfig> ToDestinations(IEnumerable<ClusterCustomDestination> destinations)
    {
        return destinations.ToDictionary(d => d.DestinationId, ToDestinationConfig);
    }

    public static DestinationConfig ToDestinationConfig(ClusterCustomDestination destination)
    {
        return new DestinationConfig
        {
            Address = destination.Address,
            Health = destination.Health,
            Host = destination.Host,
            Metadata = destination.Metadata,
        };
    }
}