using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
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
    public async Task<CustomTimeoutPolicy> FindById(string id)
    {
        Dictionary<string, string> keyValues = new (){ ["Id"] = id };
        var res = await _context.CustomTimeoutPolicies.FindAsync(keyValues);
        return res ?? new CustomTimeoutPolicy("not found");
    }

    public async Task<bool> Delete(string id)
    {
        var res = await _context.CustomTimeoutPolicies.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<string> Add(CustomTimeoutPolicy entity)
    {
        try
        {
            string? res =  await _context.Database
                .SqlQuery<string>(
                    $@"
                    SELECT add_custom_timeout_policy({entity.Id},
                                                     {entity.Timeout},
                                                     {(int?)entity.ResponseCode},
                                                     {entity.TimeoutMessage}) 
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