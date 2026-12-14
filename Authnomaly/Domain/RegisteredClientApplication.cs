using System.ComponentModel.DataAnnotations.Schema;
using System.Net;
using System.Security.Authentication;
using Microsoft.EntityFrameworkCore;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Domain;
[Table("ClusterCustomSessionAffinityConfigurations")]
[PrimaryKey("Id")]
public class ClusterCustomSessionAffinity : Entity<string>
{
    private bool? _enabled;
    private string? _policy;
    private string? _failurePolicy;
    private string _affinityKeyName;
    // cookie settings
    private string? _cookiePath;
    private string? _cookieDomain;
    private bool? _cookieHttpOnly;
    private CookieSecurePolicy? _cookieSecurePolicy;
    private SameSiteMode? _cookieSameSiteMode;
    private TimeSpan? _cookieExpiration;
    private TimeSpan? _cookieMaxAge;
    private bool? _cookieIsEssential;

    public bool? Enabled
    {
        get => _enabled;
        set => _enabled = value;
    }

    public string? Policy
    {
        get => _policy;
        set => _policy = value;
    }

    public string? FailurePolicy
    {
        get => _failurePolicy;
        set => _failurePolicy = value;
    }

    public string AffinityKeyName
    {
        get => _affinityKeyName;
        set => _affinityKeyName = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string? CookiePath
    {
        get => _cookiePath;
        set => _cookiePath = value;
    }

    public string? CookieDomain
    {
        get => _cookieDomain;
        set => _cookieDomain = value;
    }

    public bool? CookieHttpOnly
    {
        get => _cookieHttpOnly;
        set => _cookieHttpOnly = value;
    }

    public CookieSecurePolicy? CookieSecurePolicy
    {
        get => _cookieSecurePolicy;
        set => _cookieSecurePolicy = value;
    }

    public SameSiteMode? CookieSameSiteMode
    {
        get => _cookieSameSiteMode;
        set => _cookieSameSiteMode = value;
    }

    public TimeSpan? CookieExpiration
    {
        get => _cookieExpiration;
        set => _cookieExpiration = value;
    }

    public TimeSpan? CookieMaxAge
    {
        get => _cookieMaxAge;
        set => _cookieMaxAge = value;
    }

    public bool? CookieIsEssential
    {
        get => _cookieIsEssential;
        set => _cookieIsEssential = value;
    }

    public ClusterCustomSessionAffinity(string id) : base(id)
    {
    }

    public ClusterCustomSessionAffinity(string id,
                                        bool? enabled,
                                        string? policy,
                                        string? failurePolicy,
                                        string affinityKeyName,
                                        string? cookiePath,
                                        string? cookieDomain,
                                        bool? cookieHttpOnly,
                                        CookieSecurePolicy? cookieSecurePolicy,
                                        SameSiteMode? cookieSameSiteMode,
                                        TimeSpan? cookieExpiration,
                                        TimeSpan? cookieMaxAge,
                                        bool? cookieIsEssential) : base(id)
    {
        Enabled = enabled;
        Policy = policy;
        FailurePolicy = failurePolicy;
        AffinityKeyName = affinityKeyName;
        CookiePath = cookiePath;
        CookieDomain = cookieDomain;
        CookieHttpOnly = cookieHttpOnly;
        CookieSecurePolicy = cookieSecurePolicy;
        CookieSameSiteMode = cookieSameSiteMode;
        CookieExpiration = cookieExpiration;
        CookieMaxAge = cookieMaxAge;
        CookieIsEssential = cookieIsEssential;
    }
}
[Table("ClusterCustomActiveHealthCheckConfigurations")]
[PrimaryKey("Id")]
public class ClusterCustomActiveHealthCheck : Entity<string>
{
    private bool? _enabled;
    private TimeSpan? _interval, _timeout;
    private string? _policy;
    private string? _path, _query;

    public bool? Enabled
    {
        get => _enabled;
        set => _enabled = value;
    }

    public TimeSpan? Interval
    {
        get => _interval;
        set => _interval = value;
    }

    public TimeSpan? Timeout
    {
        get => _timeout;
        set => _timeout = value;
    }

    public string? Policy
    {
        get => _policy;
        set => _policy = value;
    }

    public string? Path
    {
        get => _path;
        set => _path = value;
    }

    public string? Query
    {
        get => _query;
        set => _query = value;
    }

    public ClusterCustomActiveHealthCheck(string id) : base(id)
    {
    }

    public ClusterCustomActiveHealthCheck(string id,
                                          bool? enabled,
                                          TimeSpan? interval,
                                          TimeSpan? timeout,
                                          string? policy,
                                          string? path,
                                          string? query) : base(id)
    {
        Enabled = enabled;
        Interval = interval;
        Timeout = timeout;
        Policy = policy;
        Path = path;
        Query = query;
    }
}
[Table("ClusterCustomPassiveHealthCheckConfigurations")]
[PrimaryKey("Id")]
public class ClusterCustomPassiveHealthCheck : Entity<string>
{
    private bool? _enabled;
    private string? _policy;
    private TimeSpan? _reactivationPeriod;

    public bool? Enabled
    {
        get => _enabled;
        set => _enabled = value;
    }

    public string? Policy
    {
        get => _policy;
        set => _policy = value;
    }

    public TimeSpan? ReactivationPeriod
    {
        get => _reactivationPeriod;
        set => _reactivationPeriod = value;
    }

    public ClusterCustomPassiveHealthCheck(string id) : base(id)
    {
    }

    public ClusterCustomPassiveHealthCheck(string id,
                                           bool? enabled,
                                           string? policy,
                                           TimeSpan? reactivationPeriod) : base(id)
    {
        Enabled = enabled;
        Policy = policy;
        ReactivationPeriod = reactivationPeriod;
    }
}
[Table("ClusterCustomHttpClientConfigurations")]
[PrimaryKey("Id")]
public class ClusterCustomHttpClientConfig : Entity<string>
{
    private SslProtocols? _sslProtocols;
    private bool? _acceptAnyServerCertificate;
    private int? _maxConnectionsPerServer;
    private bool? _enableMultipleHttp2Connections;
    private string? _requestHeaderEncoding;
    private string? _responseHeaderEncoding;
    // config for the web proxy (ProxyAddress null = no web proxy)
    private Uri? _proxyAddress;
    private bool? _proxyBypassOnLocal;
    private bool? _proxyUseDefaultCredentials;

    public SslProtocols? SslProtocols
    {
        get => _sslProtocols;
        set => _sslProtocols = value;
    }

    public bool? AcceptAnyServerCertificate
    {
        get => _acceptAnyServerCertificate;
        set => _acceptAnyServerCertificate = value;
    }

    public int? MaxConnectionsPerServer
    {
        get => _maxConnectionsPerServer;
        set => _maxConnectionsPerServer = value;
    }

    public bool? EnableMultipleHttp2Connections
    {
        get => _enableMultipleHttp2Connections;
        set => _enableMultipleHttp2Connections = value;
    }

    public string? RequestHeaderEncoding
    {
        get => _requestHeaderEncoding;
        set => _requestHeaderEncoding = value;
    }

    public string? ResponseHeaderEncoding
    {
        get => _responseHeaderEncoding;
        set => _responseHeaderEncoding = value;
    }

    public Uri? ProxyAddress
    {
        get => _proxyAddress;
        set => _proxyAddress = value;
    }

    public bool? ProxyBypassOnLocal
    {
        get => _proxyBypassOnLocal;
        set => _proxyBypassOnLocal = value;
    }

    public bool? ProxyUseDefaultCredentials
    {
        get => _proxyUseDefaultCredentials;
        set => _proxyUseDefaultCredentials = value;
    }

    public ClusterCustomHttpClientConfig(string id) : base(id)
    {
    }

    public ClusterCustomHttpClientConfig(string id,
                                        SslProtocols? sslProtocols,
                                        bool? acceptAnyServerCertificate,
                                        int? maxConnectionsPerServer,
                                        bool? enableMultipleHttp2Connections,
                                        string? requestHeaderEncoding,
                                        string? responseHeaderEncoding,
                                        Uri? proxyAddress,
                                        bool? proxyBypassOnLocal,
                                        bool? proxyUseDefaultCredentials) : base(id)
    {
        SslProtocols = sslProtocols;
        AcceptAnyServerCertificate = acceptAnyServerCertificate;
        MaxConnectionsPerServer = maxConnectionsPerServer;
        EnableMultipleHttp2Connections = enableMultipleHttp2Connections;
        RequestHeaderEncoding = requestHeaderEncoding;
        ResponseHeaderEncoding = responseHeaderEncoding;
        ProxyAddress = proxyAddress;
        ProxyBypassOnLocal = proxyBypassOnLocal;
        ProxyUseDefaultCredentials = proxyUseDefaultCredentials;
    }
}
[Table("ClusterCustomHttpRequestConfigurations")]
[PrimaryKey("Id")]
public class ClusterCustomHttpRequestConfig : Entity<string>
{
    private TimeSpan? _activityTimeout;
    private Version? _version;
    private HttpVersionPolicy? _httpVersionPolicy;

    public TimeSpan? ActivityTimeout
    {
        get => _activityTimeout;
        set => _activityTimeout = value;
    }

    
    public Version? Version
    {
        get => _version;
        set => _version = value;
    }

    public HttpVersionPolicy? HttpVersionPolicy
    {
        get => _httpVersionPolicy;
        set => _httpVersionPolicy = value;
    }

    public ClusterCustomHttpRequestConfig(string id) : base(id)
    {
    }

    public ClusterCustomHttpRequestConfig(string id,
                                          TimeSpan? activityTimeout,
                                          Version? version,
                                          HttpVersionPolicy? httpVersionPolicy) : base(id)
    {
        ActivityTimeout = activityTimeout;
        Version = version;
        HttpVersionPolicy = httpVersionPolicy;
    }
}
[Table("CustomCorsPolicies")]
[PrimaryKey("Id")]
public class CustomCorsPolicy : Entity<string>
{
    private ISet<string> _origins, _methods, _headers, _exposedHeaders;
    private bool _allowCredentials;
    private bool _allowWildcardSubdomains;
    private TimeSpan? _preflightMaxAge;

    public ISet<string> Origins
    {
        get => _origins;
        set => _origins = value ?? throw new ArgumentNullException(nameof(value));
    }

    public ISet<string> Methods
    {
        get => _methods;
        set => _methods = value ?? throw new ArgumentNullException(nameof(value));
    }

    public ISet<string> Headers
    {
        get => _headers;
        set => _headers = value ?? throw new ArgumentNullException(nameof(value));
    }

    public ISet<string> ExposedHeaders
    {
        get => _exposedHeaders;
        set => _exposedHeaders = value ?? throw new ArgumentNullException(nameof(value));
    }

    public bool AllowCredentials
    {
        get => _allowCredentials;
        set => _allowCredentials = value;
    }

    public bool AllowWildcardSubdomains
    {
        get => _allowWildcardSubdomains;
        set => _allowWildcardSubdomains = value;
    }

    public TimeSpan? PreflightMaxAge
    {
        get => _preflightMaxAge;
        set => _preflightMaxAge = value;
    }

    public CustomCorsPolicy(string id) : base(id)
    {
    }

    public CustomCorsPolicy(string id,
                            ISet<string> origins,
                            ISet<string> methods,
                            ISet<string> headers,
                            ISet<string> exposedHeaders,
                            bool allowCredentials,
                            bool allowWildcardSubdomains,
                            TimeSpan? preflightMaxAge) : base(id)
    {
        Origins = origins;
        Methods = methods;
        Headers = headers;
        ExposedHeaders = exposedHeaders;
        AllowCredentials = allowCredentials;
        AllowWildcardSubdomains = allowWildcardSubdomains;
        PreflightMaxAge = preflightMaxAge;
    }
}
[Table("CustomTimeoutPolicies")]
[PrimaryKey("Id")]
public class CustomTimeoutPolicy : Entity<string>
{
    private TimeSpan? _timeout;
    private HttpStatusCode? _responseCode;
    private string? _timeoutMessage;
    public TimeSpan? Timeout
    {
        get => _timeout;
        set => _timeout = value;
    }
    public HttpStatusCode? ResponseCode
    {
        get => _responseCode;
        set => _responseCode = value;
    }
    public string? TimeoutMessage
    {
        get => _timeoutMessage;
        set => _timeoutMessage = value;
    }

    public CustomTimeoutPolicy(string id) : base(id)
    {
    }

    public CustomTimeoutPolicy(string id, TimeSpan? timeout, HttpStatusCode? responseCode, string? timeoutMessage) : base(id)
    {
        Timeout = timeout;
        ResponseCode = responseCode;
        TimeoutMessage = timeoutMessage;
    }
}
[Table("CustomClustersConfigurations")]
[PrimaryKey("Id")]
public class CustomClusterConfig : Entity<string>
{
    private string? _loadBalancingPolicy;
    private ClusterCustomPassiveHealthCheck? _passiveHealthCheck;
    private ClusterCustomActiveHealthCheck? _activeHealthCheck;
    private ClusterCustomHttpClientConfig? _customHttpClientConfig;
    private ClusterCustomHttpRequestConfig? _customHttpRequestConfig;
    private ClusterCustomSessionAffinity? _customSessionAffinity;
    // YARP's HealthCheckConfig.AvailableDestinationsPolicy, applies to active and passive checks:
    // "HealthyAndUnknown" (YARP default when null) or "HealthyOrPanic"; any other name fails YARP's validation
    private string? _availableDestinationsPolicy;
    private Dictionary<string, string>? _metadata; // hstore column (Npgsql maps Dictionary<string,string>, not the interfaces)
    private List<ClusterCustomDestination> _destinations = []; // rows in ClusterCustomDestinations, deleted with the cluster

    public string? LoadBalancingPolicy
    {
        get => _loadBalancingPolicy;
        set => _loadBalancingPolicy = value;
    }

    public ClusterCustomPassiveHealthCheck? PassiveHealthCheck
    {
        get => _passiveHealthCheck;
        set => _passiveHealthCheck = value;
    }

    public ClusterCustomActiveHealthCheck? ActiveHealthCheck
    {
        get => _activeHealthCheck;
        set => _activeHealthCheck = value;
    }

    public ClusterCustomHttpClientConfig? CustomHttpClientConfig
    {
        get => _customHttpClientConfig;
        set => _customHttpClientConfig = value;
    }

    public ClusterCustomHttpRequestConfig? CustomHttpRequestConfig
    {
        get => _customHttpRequestConfig;
        set => _customHttpRequestConfig = value;
    }

    public ClusterCustomSessionAffinity? CustomSessionAffinity
    {
        get => _customSessionAffinity;
        set => _customSessionAffinity = value;
    }

    public string? AvailableDestinationsPolicy
    {
        get => _availableDestinationsPolicy;
        set => _availableDestinationsPolicy = value;
    }

    public Dictionary<string, string>? Metadata
    {
        get => _metadata;
        set => _metadata = value;
    }

    public List<ClusterCustomDestination> Destinations
    {
        get => _destinations;
        set => _destinations = value ?? throw new ArgumentNullException(nameof(value));
    }

    public CustomClusterConfig(string id) : base(id)
    {
    }

    public CustomClusterConfig(string id,
                               string? loadBalancingPolicy,
                               ClusterCustomPassiveHealthCheck? passiveHealthCheck,
                               ClusterCustomActiveHealthCheck? activeHealthCheck,
                               ClusterCustomHttpClientConfig? customHttpClientConfig,
                               ClusterCustomHttpRequestConfig? customHttpRequestConfig,
                               ClusterCustomSessionAffinity? customSessionAffinity,
                               Dictionary<string, string>? metadata,
                               string? availableDestinationsPolicy) : base(id)
    {
        LoadBalancingPolicy = loadBalancingPolicy;
        PassiveHealthCheck = passiveHealthCheck;
        ActiveHealthCheck = activeHealthCheck;
        CustomHttpClientConfig = customHttpClientConfig;
        CustomHttpRequestConfig = customHttpRequestConfig;
        CustomSessionAffinity = customSessionAffinity;
        Metadata = metadata;
        AvailableDestinationsPolicy = availableDestinationsPolicy;
    }
}
// one backend of a cluster: YARP's DestinationConfig, keyed by DestinationId inside ClusterConfig.Destinations
[Table("ClusterCustomDestinations")]
[PrimaryKey("Id")]
public class ClusterCustomDestination : Entity<long>
{
    // the key in ClusterConfig.Destinations; unique per cluster. Session affinity follows this id, not the address,
    // so it must stay the same across edits/reloads
    private string _destinationId;
    private string _address; // e.g. "https://10.0.0.5:8443"
    private string? _health; // separate address for active health checks; null = Address
    private string? _host; // Host header sent to this destination; null = YARP's default
    private Dictionary<string, string>? _metadata; // hstore column

    public string DestinationId
    {
        get => _destinationId;
        set => _destinationId = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string Address
    {
        get => _address;
        set => _address = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string? Health
    {
        get => _health;
        set => _health = value;
    }

    public string? Host
    {
        get => _host;
        set => _host = value;
    }

    public Dictionary<string, string>? Metadata
    {
        get => _metadata;
        set => _metadata = value;
    }

    public ClusterCustomDestination(long id) : base(id)
    {
    }

    public ClusterCustomDestination(long id,
                                    string destinationId,
                                    string address,
                                    string? health,
                                    string? host,
                                    Dictionary<string, string>? metadata) : base(id)
    {
        DestinationId = destinationId;
        Address = address;
        Health = health;
        Host = host;
        Metadata = metadata;
    }
}
[Table("CustomRoutesConfigurations")]
[PrimaryKey("Id")]
public class CustomRouteConfig : Entity<string>
{
    private long? _maxRequestBodySize;
    private int? _order;
    private RouteMatch _match;
    private CustomClusterConfig _cluster;
    private Dictionary<string, string>? _metadata; // hstore column (Npgsql maps Dictionary<string,string>, not the interfaces)
    private CustomTransformsConfig? _transformsConfig; // reusable list; FK "TransformsConfigId" lives on the route
    private CustomTimeoutPolicy? _timeoutPolicy;
    private CustomCorsPolicy? _corsPolicy;
    // YARP's RouteConfig.Timeout: must be > 0, and YARP rejects a route that sets both Timeout and TimeoutPolicy
    private TimeSpan? _timeout;
    public long? MaxRequestBodySize
    {
        get => _maxRequestBodySize;
        set => _maxRequestBodySize = value;
    }

    public int? Order
    {
        get => _order;
        set => _order = value;
    }

    public RouteMatch Match
    {
        get => _match;
        set => _match = value ?? throw new ArgumentNullException(nameof(value));
    }

    public CustomClusterConfig Cluster
    {
        get => _cluster;
        set => _cluster = value ?? throw new ArgumentNullException(nameof(value));
    }

    public Dictionary<string, string>? Metadata
    {
        get => _metadata;
        set => _metadata = value;
    }

    public CustomTransformsConfig? TransformsConfig
    {
        get => _transformsConfig;
        set => _transformsConfig = value;
    }

    public CustomTimeoutPolicy? TimeoutPolicy
    {
        get => _timeoutPolicy;
        set => _timeoutPolicy = value;
    }

    public CustomCorsPolicy? CorsPolicy
    {
        get => _corsPolicy;
        set => _corsPolicy = value;
    }

    public TimeSpan? Timeout
    {
        get => _timeout;
        set => _timeout = value;
    }

    public CustomRouteConfig(string id,
                             long? maxRequestBodySize,
                             int? order,
                             RouteMatch match,
                             CustomClusterConfig cluster,
                             Dictionary<string, string>? metadata,
                             CustomTransformsConfig? transformsConfig,
                             TimeSpan? timeout) : base(id)
    {
        MaxRequestBodySize = maxRequestBodySize;
        Order = order;
        Match = match;
        Cluster = cluster;
        Metadata = metadata;
        TransformsConfig = transformsConfig;
        Timeout = timeout;
    }
    public CustomRouteConfig(string id) : base(id)
    {

    }
}
// an ordered list of transforms that several routes can point to
[Table("CustomTransformsConfigurations")]
[PrimaryKey("Id")]
public class CustomTransformsConfig : Entity<string>
{
    private List<CustomRouteTransform> _transforms = []; // rows in CustomRouteTransforms; YARP applies them by Order

    public List<CustomRouteTransform> Transforms
    {
        get => _transforms;
        set => _transforms = value ?? throw new ArgumentNullException(nameof(value));
    }

    public CustomTransformsConfig(string id) : base(id)
    {
    }

    public CustomTransformsConfig(string id, List<CustomRouteTransform> transforms) : base(id)
    {
        Transforms = transforms;
    }
}
[Table("CustomRouteTransforms")]
[PrimaryKey("Id")]
public class CustomRouteTransform : Entity<long>
{
    private int _order;
    // one YARP transform, e.g. {"RequestHeader":"X-A","Set":"1"}; hstore column, keys are case-sensitive
    private Dictionary<string, string> _parameters;

    public int Order
    {
        get => _order;
        set => _order = value;
    }

    public Dictionary<string, string> Parameters
    {
        get => _parameters;
        set => _parameters = value ?? throw new ArgumentNullException(nameof(value));
    }

    public CustomRouteTransform(long id) : base(id)
    {
    }

    public CustomRouteTransform(long id, int order, Dictionary<string, string> parameters) : base(id)
    {
        Order = order;
        Parameters = parameters;
    }
}
[Table("RegisteredClientApplications")]
[PrimaryKey("Id")]
public class RegisteredClientApplication : Entity<long>
{
    private CustomRouteConfig _routeConfig;
    private User _owner;

    public CustomRouteConfig RouteConfig
    {
        get => _routeConfig;
        set => _routeConfig = value ?? throw new ArgumentNullException(nameof(value));
    }
    public User Owner
    {
        get => _owner;
        set => _owner = value ?? throw new ArgumentNullException(nameof(value));
    }
    
    private RegisteredClientApplication(long id) : base(id)
    {
    }

    public RegisteredClientApplication(long id,CustomRouteConfig routeConfig,User owner) : base(id)
    {
        Owner = owner;
        RouteConfig = routeConfig;
    }
}
