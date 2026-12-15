using System.Collections.Immutable;
using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class ClustersRepository : IClustersRepo
{
    private readonly AuthnomalyDatabaseContext _context;
    public ClustersRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }
    public async Task<CustomClusterConfig> FindById(string id)
    {
        var found = await _context.CustomClusterConfigs.FindAsync(id);
        return found ?? new CustomClusterConfig("not found");
    }

    public async Task<bool> Delete(string id)
    {
        return await _context.CustomClusterConfigs
            .Where(cf => cf.Id.Equals(id))
            .ExecuteDeleteAsync() == 1;
    }
    public async Task<string> Add(CustomClusterConfig entity)
    {
        try
        {
            string activeHealthCheckId = entity.ActiveHealthCheck!=null ? entity.ActiveHealthCheck.Id : "default_id";
            string passiveHealthCheckId = entity.PassiveHealthCheck!=null ? entity.PassiveHealthCheck.Id : "default_id";
            string customHttpClientConfigId = entity.CustomHttpClientConfig!=null ? entity.CustomHttpClientConfig.Id : "default_id";
            string customHttpRequestConfigId = entity.CustomHttpRequestConfig!=null ? entity.CustomHttpRequestConfig.Id : "default_id";
            string customSessionAffinityId = entity.CustomSessionAffinity != null ? entity.CustomSessionAffinity.Id : "default_id";
            //de schimbat valorile
            string? res =  await _context.Database
                .SqlQuery<string>(
                    $@"
                    SELECT add_custom_cluster_configuration({entity.Id},
                                                   {entity.LoadBalancingPolicy},
                                                   {passiveHealthCheckId},
                                                   {activeHealthCheckId},
                                                   {customHttpClientConfigId},
                                                   {customHttpRequestConfigId},
                                                   {customSessionAffinityId},
                                                   {entity.AvailableDestinationsPolicy},
                                                   {entity.Metadata}) 
                    AS ""Value""")
                .SingleOrDefaultAsync();
            return res ?? "not found";
        }
        catch (PostgresException e)
        {
            _context.Entry(entity).State = EntityState.Detached;
            return e.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation => "unique key violated",
                PostgresErrorCodes.ForeignKeyViolation => "bad value to foreign key",
                _ => e.SqlState
            };
        }
    }

    public async Task<IReadOnlyList<CustomClusterConfig>> GetAll()
    {
        var res = await _context.CustomClusterConfigs.AsAsyncEnumerable().ToListAsync();
        return res.ToImmutableList();
    }
}