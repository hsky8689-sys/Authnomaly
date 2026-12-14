using Authnomaly.Domain;

namespace Authnomaly.Utils;

public class CustomRouteTransformMapper
{
    // one YARP transform is just its parameter dictionary, e.g. {"PathPrefix": "/api"}
    public static IReadOnlyDictionary<string, string> ToTransform(CustomRouteTransform transform)
    {
        return transform.Parameters;
    }
}