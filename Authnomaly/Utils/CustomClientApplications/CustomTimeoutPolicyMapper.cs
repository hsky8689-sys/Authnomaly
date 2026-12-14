using Authnomaly.Domain;
using Microsoft.AspNetCore.Http.Timeouts;

namespace Authnomaly.Utils;

public class CustomTimeoutPolicyMapper
{
    // ASP.NET Core's RequestTimeoutPolicy (registered under the name used in RouteConfig.TimeoutPolicy)
    // note: on proxied routes YARP 2.3.0 answers 400 with an empty body when the timeout fires,
    // so TimeoutStatusCode and WriteTimeoutResponse only show up on non-proxied endpoints (tested)
    public static RequestTimeoutPolicy ToRequestTimeoutPolicy(CustomTimeoutPolicy policy)
    {
        string? message = policy.TimeoutMessage;
        return new RequestTimeoutPolicy
        {
            Timeout = policy.Timeout,
            TimeoutStatusCode = (int?)policy.ResponseCode,
            WriteTimeoutResponse = message is null ? null : context => context.Response.WriteAsync(message),
        };
    }
}