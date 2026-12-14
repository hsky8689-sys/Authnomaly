using Authnomaly.Domain;
using Authnomaly.Repositories;
using Authnomaly.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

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
        CustomRouteConfig mockConfig = new CustomRouteConfig("not found");
        return new RegisteredClientApplication(0, mockConfig, mockUser);
    }
    public async Task<RegisteredClientApplication> FindById(long id)
    {
        RegisteredClientApplication? found = await _context.RegisteredClientApplications
            .Where(rc => rc.Owner.Id == id)
            .FirstOrDefaultAsync();
        return found ?? BadResponse();
    }

    public async Task<bool> Delete(long id)
    {
        return await _context.RegisteredClientApplications.Where(rc => rc.Id == id)
            .ExecuteDeleteAsync() == 1;
    }

    public async Task<long> Add(RegisteredClientApplication entity)
    {
        return 0L;
    }

    public async Task<IList<RegisteredClientApplication>> GetAllClientApplications(long userId)
    {
        IList<RegisteredClientApplication> all = await _context.RegisteredClientApplications
            .Where(rc => rc.Owner.Id == userId)
            .ToListAsync();
        return all;
    }
}