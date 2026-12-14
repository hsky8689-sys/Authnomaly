using Authnomaly.Domain;

namespace Authnomaly.Utils;

public class CustomTransformsConfigMapper
{
    // YARP's RouteConfig.Transforms: the list's rows in Order
    public static IReadOnlyList<IReadOnlyDictionary<string, string>> ToTransforms(CustomTransformsConfig transforms)
    {
        return transforms.Transforms
            .OrderBy(t => t.Order)
            .Select(CustomRouteTransformMapper.ToTransform)
            .ToList();
    }
}