using Authnomaly.Domain;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Utils;

public class ClusterCustomSessionAffinityMapper
{
    public static SessionAffinityConfig? ToSessionAffinityConfig(ClusterCustomSessionAffinity? affinity)
    {
        if (affinity is null) return null;
        bool anyCookieSetting = affinity.CookiePath is not null || affinity.CookieDomain is not null
                                || affinity.CookieHttpOnly is not null || affinity.CookieSecurePolicy is not null
                                || affinity.CookieSameSiteMode is not null || affinity.CookieExpiration is not null
                                || affinity.CookieMaxAge is not null || affinity.CookieIsEssential is not null;
        return new SessionAffinityConfig
        {
            Enabled = affinity.Enabled,
            Policy = affinity.Policy,
            FailurePolicy = affinity.FailurePolicy,
            AffinityKeyName = affinity.AffinityKeyName,
            // no cookie column set = no Cookie object, YARP uses its defaults
            Cookie = anyCookieSetting
                ? new SessionAffinityCookieConfig
                {
                    Path = affinity.CookiePath,
                    Domain = affinity.CookieDomain,
                    HttpOnly = affinity.CookieHttpOnly,
                    SecurePolicy = affinity.CookieSecurePolicy,
                    SameSite = affinity.CookieSameSiteMode,
                    Expiration = affinity.CookieExpiration,
                    MaxAge = affinity.CookieMaxAge,
                    IsEssential = affinity.CookieIsEssential,
                }
                : null,
        };
    }
}