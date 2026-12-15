using System.Collections.Immutable;
using System.Text.Json;
using Authnomaly.Domain;
using Authnomaly.Utils;
using Authnomaly.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class RoutesRepository : IRoutesRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public RoutesRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }
    public async Task<CustomRouteConfig> FindById(Guid id)
    {
        var res = await _context.CustomRouteConfigs.FindAsync(id);
        return res ?? new CustomRouteConfig(Guid.Empty);
    }

    public async Task<bool> Delete(Guid id)
    {   
        var res = await _context.CustomRouteConfigs.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<Guid> Add(CustomRouteConfig entity)
    {
        try
        {
            var timeoutPolicyId = entity.TimeoutPolicy != null ? entity.TimeoutPolicy.Id : EntityIds.DefaultTimeoutPolicy;
            var corsPolicyId = entity.CorsPolicy != null ? entity.CorsPolicy.Id : EntityIds.DefaultCorsPolicy;
            var transformConfigId = entity.TransformsConfig != null ? entity.TransformsConfig.Id : EntityIds.DefaultTransformsConfig;
            var matchToJson = JsonSerializer.Serialize(entity.Match);//new  NpgsqlParameter { Value = entity.Match, NpgsqlDbType = NpgsqlDbType.Jsonb } ;
            Guid res =  await _context.Database
                .SqlQuery<Guid>(
                    $@"
                    SELECT add_custom_route_config({entity.Id},
                                                   {entity.MaxRequestBodySize},
                                                   {entity.Order},
                                                   {matchToJson},{entity.Cluster.Id},
                                                   {entity.Metadata},{transformConfigId},
                                                   {timeoutPolicyId},{corsPolicyId},{entity.Timeout}) 
                    AS ""Value"" ")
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

    public async Task<IReadOnlyList<CustomRouteConfig>> GetAll()
    {
        var res = await _context.CustomRouteConfigs.ToListAsync();
        return res.ToImmutableList();
    }
}