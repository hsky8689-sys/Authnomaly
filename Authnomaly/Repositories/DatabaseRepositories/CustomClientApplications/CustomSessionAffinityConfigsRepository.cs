using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Authnomaly.Utils;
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
    public async Task<ClusterCustomSessionAffinity> FindById(Guid id)
    {
        var res = await _context.ClusterCustomSessionAffinities.FindAsync(id);
        return res ?? new ClusterCustomSessionAffinity(Guid.Empty);
    }

    public async Task<bool> Delete(Guid id)
    {
        if (EntityIds.IsDefault(id))
            return false;
        var res = await _context.ClusterCustomSessionAffinities.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<Guid> Add(ClusterCustomSessionAffinity entity)
    {
        try
        {
            Guid res =  await _context.Database
                .SqlQuery<Guid>(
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