using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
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
    public async Task<CustomCorsPolicy> FindById(string id)
    {
        var res = await _context.CustomCorsPolicies.FindAsync(id);
        return res ?? new CustomCorsPolicy("not found");
    }

    public async Task<bool> Delete(string id)
    {
        var res = await _context.CustomCorsPolicies.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<string> Add(CustomCorsPolicy entity)
    {
        try
        {
            string? res =  await _context.Database
                .SqlQuery<string>(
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