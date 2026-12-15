using System.Text.Json;
using Authnomaly.Domain;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Repositories;

public class AuthnomalyDatabaseContext : DbContext,IDataProtectionKeyContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<AuthCredentials> AuthCredentials { get; set; }
    public DbSet<LoginAttempt> LoginAttempts { get; set; }
    public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }
    public DbSet<SigningKey> SigningKeys { get; set; }
    public DbSet<EndpointLimitData> EndpointLimitDatas { get; set; }
    public DbSet<RegisteredClientApplication> RegisteredClientApplications { get; set; }
    public DbSet<CustomClusterConfig> CustomClusterConfigs { get; set; }
    public DbSet<CustomRouteConfig> CustomRouteConfigs { get; set; }
    public DbSet<CustomCorsPolicy> CustomCorsPolicies { get; set; }
    public DbSet<CustomTimeoutPolicy> CustomTimeoutPolicies { get; set; }
    public DbSet<ClusterCustomHttpClientConfig> ClusterCustomHttpClientConfigs { get; set; }
    public DbSet<ClusterCustomHttpRequestConfig> ClusterCustomHttpRequestConfigs { get; set; }
    public DbSet<ClusterCustomSessionAffinity> ClusterCustomSessionAffinities { get; set; }
    public DbSet<ClusterCustomActiveHealthCheck> ClusterCustomActiveHealthChecks { get; set; }
    public DbSet<ClusterCustomPassiveHealthCheck> ClusterCustomPassiveHealthChecks { get; set; }
    public DbSet<CustomTransformsConfig> CustomTransformsConfigs { get; set; }
    public DbSet<CustomRouteTransform> CustomRouteTransforms { get; set; }
    public DbSet<ClusterCustomDestination> ClusterCustomDestinations { get; set; }
    /*to be added for the next entities*/
    public AuthnomalyDatabaseContext(DbContextOptions<AuthnomalyDatabaseContext> options):base(options)
    {
        
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var password = Environment.GetEnvironmentVariable("AUTHNOMALY_DB_PASSWORD") ?? ""; 
            string databaseHost = Environment.GetEnvironmentVariable("DB_HOST") ?? "";
            string databaseName = Environment.GetEnvironmentVariable("DB_MAIN_NAME") ?? "";
            string databaseUsername = Environment.GetEnvironmentVariable("DB_LOGIN_USERNAME") ?? "";
            optionsBuilder.UseNpgsql($"Host={databaseHost};Database={databaseName};Username={databaseUsername};Password={password}");
            base.OnConfiguring(optionsBuilder);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuthCredentials>()
            .HasOne(a => a.Owner)
            .WithOne()
            .HasForeignKey<AuthCredentials>(a => a.Id)
            .IsRequired();
        modelBuilder.Entity<SigningKey>()
            .HasIndex(s => s.CreatedAt);
        modelBuilder.Entity<SigningKey>()
            .HasIndex(s => s.IsCurrent)
            .IsUnique()
            .HasFilter("\"IsCurrent\"= true");
        modelBuilder.Entity<User>()
            .Property(u => u.Id)
            .ValueGeneratedOnAdd()
            .UseIdentityColumn();
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();
        modelBuilder.Entity<EndpointLimitData>()
            .HasIndex(u => new { u.Method, u.Path, u.Order })
            .IsUnique();
        modelBuilder.Entity<EndpointLimitData>()
            .Property(e => e.Method)
            .HasConversion(
                m => m.ToString(),
                m=>HttpMethod.Parse(m)
                );
        modelBuilder.Entity<RegisteredClientApplication>()
            .HasOne<User>(a => a.Owner)
            .WithMany()
            .HasForeignKey("OwnerId")
            .IsRequired();
        modelBuilder.Entity<EndpointLimitData>()
            .Property(u => u.Id)
            .ValueGeneratedOnAdd()
            .UseIdentityColumn();
        // System.Version has no EF mapping: store it as text ("2.0")
        modelBuilder.Entity<ClusterCustomHttpRequestConfig>()
            .Property(r => r.Version)
            .HasConversion(
                v => v!.ToString(),
                s => Version.Parse(s));
        // YARP's RouteMatch can't be an EF complex type (its collections are IReadOnlyList, EF wants IList):
        // the whole object goes into one jsonb column; enums are stored as numbers
        modelBuilder.Entity<CustomRouteConfig>()
            .Property(r => r.Match)
            .HasColumnType("jsonb")
            .HasConversion(
                m => JsonSerializer.Serialize(m, JsonSerializerOptions.Default),
                s => JsonSerializer.Deserialize<RouteMatch>(s, JsonSerializerOptions.Default)!);
        // routes point to a reusable transforms list (FK "TransformsConfigId" on the route, found by convention);
        // the list's rows belong to the list: FK "TransformsConfigId" on each row, deleted with the list
        modelBuilder.Entity<CustomTransformsConfig>()
            .HasMany(c => c.Transforms)
            .WithOne()
            .HasForeignKey("TransformsConfigId")
            .IsRequired();
        // one transform per position in a list
        modelBuilder.Entity<CustomRouteTransform>()
            .HasIndex("TransformsConfigId", nameof(CustomRouteTransform.Order))
            .IsUnique();
        // a cluster's destinations belong to it: FK "ClusterId" on each row, deleted with the cluster
        modelBuilder.Entity<CustomClusterConfig>()
            .HasMany(c => c.Destinations)
            .WithOne()
            .HasForeignKey("ClusterId")
            .IsRequired();
        // DestinationId is the key in YARP's Destinations dictionary: unique per cluster.
        // Nothing here stops the same Address in different clusters (the squatting question is still open)
        modelBuilder.Entity<ClusterCustomDestination>()
            .HasIndex("ClusterId", nameof(ClusterCustomDestination.DestinationId))
            .IsUnique();
        // clusters are not reusable: at most one route per cluster
        modelBuilder.Entity<CustomRouteConfig>()
            .HasIndex("ClusterId")
            .IsUnique();
        // shared configs: deleting one that is still referenced fails (ON DELETE RESTRICT),
        // instead of deleting the routes/clusters that use it or nulling their FK
        modelBuilder.Entity<CustomRouteConfig>()
            .HasOne(r => r.CorsPolicy).WithMany().OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CustomRouteConfig>()
            .HasOne(r => r.TimeoutPolicy).WithMany().OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CustomRouteConfig>()
            .HasOne(r => r.TransformsConfig).WithMany().OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CustomClusterConfig>()
            .HasOne(c => c.PassiveHealthCheck).WithMany().OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CustomClusterConfig>()
            .HasOne(c => c.ActiveHealthCheck).WithMany().OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CustomClusterConfig>()
            .HasOne(c => c.CustomHttpClientConfig).WithMany().OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CustomClusterConfig>()
            .HasOne(c => c.CustomHttpRequestConfig).WithMany().OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CustomClusterConfig>()
            .HasOne(c => c.CustomSessionAffinity).WithMany().OnDelete(DeleteBehavior.Restrict);
        // Npgsql can't read text[] straight into an ISet: the column stays text[], the entity gets a HashSet back;
        // the comparer lets EF notice an item added to / removed from the set
        var stringSetComparer = new ValueComparer<ISet<string>>(
            (a, b) => a!.SetEquals(b!),
            s => s.Aggregate(0, (hash, item) => hash ^ item.GetHashCode()),
            s => new HashSet<string>(s));
        foreach (string property in new[] { nameof(CustomCorsPolicy.Origins), nameof(CustomCorsPolicy.Methods),
                     nameof(CustomCorsPolicy.Headers), nameof(CustomCorsPolicy.ExposedHeaders) })
        {
            modelBuilder.Entity<CustomCorsPolicy>()
                .Property<ISet<string>>(property)
                .HasConversion(
                    set => set.ToArray(),
                    array => new HashSet<string>(array),
                    stringSetComparer);
        }
    }
}