using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class CustomSessionAffinityConfigsRepository : IUserCustomSessionAffinityConfigsRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public CustomSessionAffinityConfigsRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }
    public async Task<ClusterCustomSessionAffinity> FindById(string id)
    {
        Dictionary<string, string> keyValues = new (){ ["Id"] = id };
        var res = await _context.ClusterCustomSessionAffinities.FindAsync(keyValues);
        return res ?? new ClusterCustomSessionAffinity("not found");
    }

    public async Task<bool> Delete(string id)
    {
        var res = await _context.ClusterCustomSessionAffinities.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<string> Add(ClusterCustomSessionAffinity entity)
    {
        try
        {
            string? res =  await _context.Database
                .SqlQuery<string>(
                    $@"
                    SELECT add_cluster_custom_session_affinity({entity.Id},
                                                               {entity.Enabled},
                                                               {entity.Policy},
                                                               {entity.FailurePolicy},
                                                               {entity.AffinityKeyName},
                                                               {entity.CookiePath},
                                                               {entity.CookieDomain},
                                                               {entity.CookieHttpOnly},
                                                               {(int?)entity.CookieSecurePolicy},
                                                               {(int?)entity.CookieSameSiteMode},
                                                               {entity.CookieExpiration},
                                                               {entity.CookieMaxAge},
                                                               {entity.CookieIsEssential}) 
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