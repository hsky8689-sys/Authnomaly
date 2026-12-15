using System.Collections.Immutable;
using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class RoutesRepository : IRoutesRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public RoutesRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }
    public async Task<CustomRouteConfig> FindById(string id)
    {
        var res = await _context.CustomRouteConfigs.FindAsync(id);
        return res ?? new CustomRouteConfig("not found");
    }

    public async Task<bool> Delete(string id)
    {   
        var res = await _context.CustomRouteConfigs.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<string> Add(CustomRouteConfig entity)
    {
        try
        {
            var timeoutPolicyId = entity.TimeoutPolicy != null ? entity.TimeoutPolicy.Id : "default_value idk";
            var corsPolicyId = entity.CorsPolicy != null ? entity.CorsPolicy.Id : "default_value idk";
            string? res =  await _context.Database
                .SqlQuery<string>(
                    $@"
                    SELECT add_custom_route_config({entity.Id},
                                                   {entity.MaxRequestBodySize},
                                                   {entity.Order},
                                                   {entity.Match},{entity.Cluster.Id},
                                                   {entity.Metadata},{entity.TransformsConfig},
                                                   {timeoutPolicyId},{corsPolicyId},{entity.Timeout}) 
                    AS ""Value"" ")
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

    public async Task<IReadOnlyList<CustomRouteConfig>> GetAll()
    {
        var res = await _context.CustomRouteConfigs.ToListAsync();
        return res.ToImmutableList();
    }
}