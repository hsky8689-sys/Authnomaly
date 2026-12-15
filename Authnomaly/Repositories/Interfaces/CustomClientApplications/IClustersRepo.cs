using Authnomaly.Domain;

namespace Authnomaly.Repositories.Interfaces;

public interface IClustersRepo : IRepo<CustomClusterConfig,Guid>
{
    Task<IReadOnlyList<CustomClusterConfig>> GetAll(); 
}