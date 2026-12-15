using Authnomaly.Domain;
using Authnomaly.Repositories;
using Authnomaly.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

public class RegisteredClientApplicationRepository : IRegisteredClientApplicationsRepository
{
    private AuthnomalyDatabaseContext _context;
    public RegisteredClientApplicationRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    } 
    private RegisteredClientApplication BadResponse()
    {
        User mockUser = new User(0,"","");
        CustomRouteConfig mockConfig = new CustomRouteConfig(Guid.Empty);
        return new RegisteredClientApplication(mockConfig, mockUser);
    }
    public async Task<RegisteredClientApplication> FindById(Guid id)
    {
        RegisteredClientApplication? found = await _context.RegisteredClientApplications.FindAsync(id);
        return found ?? BadResponse();
    }
    public async Task<bool> Delete(Guid id)
    {
        return await _context.RegisteredClientApplications.Where(rc => rc.Id == id)
            .ExecuteDeleteAsync() == 1;
    }
    public async Task<Guid> Add(RegisteredClientApplication entity)
    {
        try
        {
            var res =  await _context.Database
                .SqlQuery<Guid>(
                    $@"SELECT add_registered_client_application({entity.Id},{entity.RouteConfig.Id},{entity.Owner.Id}) AS ""Value""")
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

    public async Task<IList<RegisteredClientApplication>> GetAllClientApplications(long userId)
    {
        IList<RegisteredClientApplication> all = await _context.RegisteredClientApplications
            .Where(rc => rc.Owner.Id == userId)
            .ToListAsync();
        return all;
    }
}