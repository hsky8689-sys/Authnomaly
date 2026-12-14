using Authnomaly.Domain;

namespace Authnomaly.Repositories.Interfaces;

public interface IRoutesRepo : IRepo<CustomRouteConfig,string>
{
    Task<IReadOnlyList<CustomRouteConfig>> GetAll();
}