using System.Data;
using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class UsersRepository : IUsersRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public UsersRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }

    public async Task<long> Add(User entity)
    {
        try
        {
            return await _context.Database
                .SqlQuery<long>($@"SELECT add_user({entity.Username},{entity.Email}) AS ""Value""")
                .SingleOrDefaultAsync();
        }
        catch (PostgresException e)
        {
            _context.Entry(entity).State = EntityState.Detached;
            return e.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation => 0,
                PostgresErrorCodes.ForeignKeyViolation => 0,
                _ => 0
            };
        }
        catch (SystemException e) when (e.InnerException is ArgumentNullException | 
                                  e.InnerException is InvalidOperationException |
                                  e.InnerException is OperationCanceledException)
        {
            _context.Entry(entity).State = EntityState.Detached; 
            return 0;
        }
        catch (Exception e)
        {
            throw;
        }
    }

    public async Task<User> FindById(long id)
    {
        try
        {
            return (await _context.Users.AsNoTracking()
                .Where(u => u.Id.Equals(id))
                .SingleOrDefaultAsync()) ?? new User(0, "", "");
        }
        catch
        {
            throw;
        }
    }

    public async Task<bool> Delete(long id)
    {
        try
        {
            return await _context.Users
                                 .Where(u => u.Id.Equals(id))
                                 .ExecuteDeleteAsync() == 1;
        }
        catch
        {
            throw;
        }
    }

    public async Task<User> FindByUsername(string username)
    {
            return (await _context.Users
                .Where(u => u.Username.Equals(username))
                .SingleOrDefaultAsync()) ?? new User(0, "", "");
    }

    public async Task<bool> ChangeUsername(long userId, string oldUsername,string newUsername)
    {
        try
        {
            return await _context.Users.Where(u => u.Id == userId && u.Username.Equals(oldUsername))
                       .ExecuteUpdateAsync(setters => setters.SetProperty(u => u.Username, newUsername)) == 1;
        }
        catch (PostgresException pe)
        {
            return false;
        }
    }
}