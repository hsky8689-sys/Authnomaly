namespace Authnomaly.Utils;

// Rows users create get a UUID v7, whose first 48 bits are the creation time (never zero).
// The default rows every database starts with get a fixed id, set in .env (DEFAULT_*_ID): first 64 bits zero,
// last 64 bits the start of the SHA-256 of the entity's class name.
// They have to match the ids the yarp_ids_to_uuid migration inserts
public static class EntityIds
{
    private const string DefaultPrefix = "0000000000000000";

    public static readonly Guid DefaultActiveHealthCheck = ReadDefaultId("DEFAULT_ACTIVE_HEALTH_CHECK_ID");
    public static readonly Guid DefaultPassiveHealthCheck = ReadDefaultId("DEFAULT_PASSIVE_HEALTH_CHECK_ID");
    public static readonly Guid DefaultHttpClientConfig = ReadDefaultId("DEFAULT_HTTP_CLIENT_CONFIG_ID");
    public static readonly Guid DefaultHttpRequestConfig = ReadDefaultId("DEFAULT_HTTP_REQUEST_CONFIG_ID");
    public static readonly Guid DefaultSessionAffinity = ReadDefaultId("DEFAULT_SESSION_AFFINITY_ID");
    public static readonly Guid DefaultCorsPolicy = ReadDefaultId("DEFAULT_CORS_POLICY_ID");
    public static readonly Guid DefaultTimeoutPolicy = ReadDefaultId("DEFAULT_TIMEOUT_POLICY_ID");
    public static readonly Guid DefaultTransformsConfig = ReadDefaultId("DEFAULT_TRANSFORMS_CONFIG_ID");

    public static bool IsDefault(Guid id)
    {
        return id != Guid.Empty && id.ToString("N").StartsWith(DefaultPrefix);
    }

    // an id without the zero prefix would count as a normal row, and Delete would no longer refuse it
    private static Guid ReadDefaultId(string variable)
    {
        string value = Environment.GetEnvironmentVariable(variable) ?? throw new ArgumentException($"NO {variable} SET");
        Guid id = Guid.Parse(value);
        return IsDefault(id) ? id : throw new ArgumentException($"{variable} MUST START WITH 16 ZEROS");
    }
}
