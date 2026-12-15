using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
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
    public async Task<ClusterCustomHttpRequestConfig> FindById(string id)
    {
        Dictionary<string, string> keyValues = new (){ ["Id"] = id };
        var res = await _context.ClusterCustomHttpRequestConfigs.FindAsync(keyValues);
        return res ?? new ClusterCustomHttpRequestConfig("not found");
    }

    public async Task<bool> Delete(string id)
    {
        var res = await _context.ClusterCustomHttpRequestConfigs.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<string> Add(ClusterCustomHttpRequestConfig entity)
    {
        try
        {
            string? res =  await _context.Database
                .SqlQuery<string>(
                    $@"
                    SELECT add_cluster_custom_http_request_config({entity.Id},
                                                                  {entity.ActivityTimeout},
                                                                  {entity.Version?.ToString()},
                                                                  {(int?)entity.HttpVersionPolicy}) 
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