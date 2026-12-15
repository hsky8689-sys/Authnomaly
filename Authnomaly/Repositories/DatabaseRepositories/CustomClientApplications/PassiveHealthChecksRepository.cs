using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Authnomaly.Utils;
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
    public async Task<ClusterCustomPassiveHealthCheck> FindById(Guid id)
    {
        var res = await _context.ClusterCustomPassiveHealthChecks.FindAsync(id);
        return res ?? new ClusterCustomPassiveHealthCheck(Guid.Empty);
    }

    public async Task<bool> Delete(Guid id)
    {
        if (EntityIds.IsDefault(id))
            return false;
        var res = await _context.ClusterCustomPassiveHealthChecks.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<Guid> Add(ClusterCustomPassiveHealthCheck entity)
    {
        try
        {
            Guid res =  await _context.Database
                .SqlQuery<Guid>(
                    $@"
                    SELECT add_cluster_custom_passive_health_check({entity.Id},
                                                                   {entity.Enabled},
                                                                   {entity.Policy},
                                                                   {entity.ReactivationPeriod}) 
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
}