using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Authnomaly.Utils;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class CustomTimeoutPoliciesRepository : IUsersCustomTimeoutPoliciesRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public CustomTimeoutPoliciesRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }
    public async Task<CustomTimeoutPolicy> FindById(Guid id)
    {
        var res = await _context.CustomTimeoutPolicies.FindAsync(id);
        return res ?? new CustomTimeoutPolicy(Guid.Empty);
    }

    public async Task<bool> Delete(Guid id)
    {
        if (EntityIds.IsDefault(id))
            return false;
        var res = await _context.CustomTimeoutPolicies.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<Guid> Add(CustomTimeoutPolicy entity)
    {
        try
        {
            Guid res =  await _context.Database
                .SqlQuery<Guid>(
                    $@"
                    SELECT add_custom_timeout_policy({entity.Id},
                                                     {entity.Timeout},
                                                     {(int?)entity.ResponseCode},
                                                     {entity.TimeoutMessage}) 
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