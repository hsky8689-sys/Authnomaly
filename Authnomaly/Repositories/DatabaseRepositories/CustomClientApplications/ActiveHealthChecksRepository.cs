using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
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
    public async Task<ClusterCustomActiveHealthCheck> FindById(string id)
    {
        var res = await _context.ClusterCustomActiveHealthChecks.FindAsync(id);
        return res ?? new ClusterCustomActiveHealthCheck("not found");
    }

    public async Task<bool> Delete(string id)
    {
        var res = await _context.ClusterCustomActiveHealthChecks.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<string> Add(ClusterCustomActiveHealthCheck entity)
    {
        try
        {
            string? res =  await _context.Database
                .SqlQuery<string>(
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