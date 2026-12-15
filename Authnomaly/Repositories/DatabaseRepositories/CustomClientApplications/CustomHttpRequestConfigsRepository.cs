using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Authnomaly.Utils;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class CustomHttpRequestConfigsRepository : IUserCustomHttpRequestConfigsRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public CustomHttpRequestConfigsRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }
    public async Task<ClusterCustomHttpRequestConfig> FindById(Guid id)
    {
        var res = await _context.ClusterCustomHttpRequestConfigs.FindAsync(id);
        return res ?? new ClusterCustomHttpRequestConfig(Guid.Empty);
    }

    public async Task<bool> Delete(Guid id)
    {
        if (EntityIds.IsDefault(id))
            return false;
        var res = await _context.ClusterCustomHttpRequestConfigs.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<Guid> Add(ClusterCustomHttpRequestConfig entity)
    {
        try
        {
            Guid res =  await _context.Database
                .SqlQuery<Guid>(
                    $@"
                    SELECT add_cluster_custom_http_request_config({entity.Id},
                                                                  {entity.ActivityTimeout},
                                                                  {entity.Version?.ToString()},
                                                                  {(int?)entity.HttpVersionPolicy}) 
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