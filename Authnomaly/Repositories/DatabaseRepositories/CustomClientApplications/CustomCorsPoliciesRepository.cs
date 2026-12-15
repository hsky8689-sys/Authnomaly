using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Authnomaly.Utils;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class CustomCorsPoliciesRepository : IUsersCustomCorsPoliciesRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public CustomCorsPoliciesRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }
    public async Task<CustomCorsPolicy> FindById(Guid id)
    {
        var res = await _context.CustomCorsPolicies.FindAsync(id);
        return res ?? new CustomCorsPolicy(Guid.Empty);
    }

    public async Task<bool> Delete(Guid id)
    {
        if (EntityIds.IsDefault(id))
            return false;
        var res = await _context.CustomCorsPolicies.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<Guid> Add(CustomCorsPolicy entity)
    {
        try
        {
            Guid res =  await _context.Database
                .SqlQuery<Guid>(
                    $@"
                    SELECT add_custom_cors_policy({entity.Id},
                                                  {entity.Origins.ToArray()},
                                                  {entity.Methods.ToArray()},
                                                  {entity.Headers.ToArray()},
                                                  {entity.ExposedHeaders.ToArray()},
                                                  {entity.AllowCredentials},
                                                  {entity.AllowWildcardSubdomains},
                                                  {entity.PreflightMaxAge}) 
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