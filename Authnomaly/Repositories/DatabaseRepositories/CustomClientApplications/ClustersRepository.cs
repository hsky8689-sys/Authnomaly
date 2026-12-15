using System.Collections.Immutable;
using Authnomaly.Domain;
using Authnomaly.Utils;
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
    public async Task<CustomClusterConfig> FindById(Guid id)
    {
        var found = await _context.CustomClusterConfigs.FindAsync(id);
        return found ?? new CustomClusterConfig(Guid.Empty);
    }

    public async Task<bool> Delete(Guid id)
    {
        return await _context.CustomClusterConfigs
            .Where(cf => cf.Id.Equals(id))
            .ExecuteDeleteAsync() == 1;
    }
    public async Task<Guid> Add(CustomClusterConfig entity)
    {
        try
        {
            Guid activeHealthCheckId = entity.ActiveHealthCheck!=null ? entity.ActiveHealthCheck.Id : EntityIds.DefaultActiveHealthCheck;
            Guid passiveHealthCheckId = entity.PassiveHealthCheck!=null ? entity.PassiveHealthCheck.Id : EntityIds.DefaultPassiveHealthCheck;
            Guid customHttpClientConfigId = entity.CustomHttpClientConfig!=null ? entity.CustomHttpClientConfig.Id : EntityIds.DefaultHttpClientConfig;
            Guid customHttpRequestConfigId = entity.CustomHttpRequestConfig!=null ? entity.CustomHttpRequestConfig.Id : EntityIds.DefaultHttpRequestConfig;
            Guid customSessionAffinityId = entity.CustomSessionAffinity != null ? entity.CustomSessionAffinity.Id : EntityIds.DefaultSessionAffinity;
            //de schimbat valorile
            Guid res =  await _context.Database
                .SqlQuery<Guid>(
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
            return res;
        }
        catch (PostgresException e)
        {
            _context.Entry(entity).State = EntityState.Detached;
            return e.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation => Guid.Empty,
                PostgresErrorCodes.ForeignKeyViolation => Guid.Empty,
                _ => Guid.Empty
            };
        }
    }

    public async Task<IReadOnlyList<CustomClusterConfig>> GetAll()
    {
        var res = await _context.CustomClusterConfigs.AsAsyncEnumerable().ToListAsync();
        return res.ToImmutableList();
    }
}