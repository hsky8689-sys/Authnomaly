using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class PassiveHealthChecksRepository : IUserPassiveHealthChecksRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public PassiveHealthChecksRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }
    public async Task<ClusterCustomPassiveHealthCheck> FindById(string id)
    {
        Dictionary<string, string> keyValues = new (){ ["Id"] = id };
        var res = await _context.ClusterCustomPassiveHealthChecks.FindAsync(keyValues);
        return res ?? new ClusterCustomPassiveHealthCheck("not found");
    }

    public async Task<bool> Delete(string id)
    {
        var res = await _context.ClusterCustomPassiveHealthChecks.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<string> Add(ClusterCustomPassiveHealthCheck entity)
    {
        try
        {
            string? res =  await _context.Database
                .SqlQuery<string>(
                    $@"
                    SELECT add_cluster_custom_passive_health_check({entity.Id},
                                                                   {entity.Enabled},
                                                                   {entity.Policy},
                                                                   {entity.ReactivationPeriod}) 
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
}