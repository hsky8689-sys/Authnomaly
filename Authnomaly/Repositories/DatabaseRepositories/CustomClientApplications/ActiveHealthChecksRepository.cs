using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Authnomaly.Utils;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class ActiveHealthChecksRepository : IUserActiveHealthChecksRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public ActiveHealthChecksRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }
    public async Task<ClusterCustomActiveHealthCheck> FindById(Guid id)
    {
        var res = await _context.ClusterCustomActiveHealthChecks.FindAsync(id);
        return res ?? new ClusterCustomActiveHealthCheck(Guid.Empty);
    }

    public async Task<bool> Delete(Guid id)
    {
        if (EntityIds.IsDefault(id))
            return false;
        var res = await _context.ClusterCustomActiveHealthChecks.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<Guid> Add(ClusterCustomActiveHealthCheck entity)
    {
        try
        {
            Guid res =  await _context.Database
                .SqlQuery<Guid>(
                    $@"
                    SELECT add_cluster_custom_active_health_check({entity.Id},
                                                                  {entity.Enabled},
                                                                  {entity.Interval},
                                                                  {entity.Timeout},
                                                                  {entity.Policy},
                                                                  {entity.Path},
                                                                  {entity.Query}) 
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
}