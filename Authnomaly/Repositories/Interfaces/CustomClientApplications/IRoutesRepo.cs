using Authnomaly.Domain;

namespace Authnomaly.Repositories.Interfaces;

public interface IRoutesRepo : IRepo<CustomRouteConfig,Guid>
{
    Task<IReadOnlyList<CustomRouteConfig>> GetAll();
}