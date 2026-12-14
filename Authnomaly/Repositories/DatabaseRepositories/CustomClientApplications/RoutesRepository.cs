using System.Collections.Immutable;
using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class RoutesRepository : IRoutesRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public RoutesRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }

    public Task<CustomRouteConfig> FindById(string id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Delete(string id)
    {
        throw new NotImplementedException();
    }

    public Task<string> Add(CustomRouteConfig entity)
    {
        throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<CustomRouteConfig>> GetAll()
    {
        var res = await _context.CustomRouteConfigs.ToListAsync();
        return res.ToImmutableList();
    }
}