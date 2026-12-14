using Authnomaly.Domain;

namespace Authnomaly.Repositories.Interfaces;

public interface IClustersRepo : IRepo<CustomClusterConfig,string>
{
    Task<IReadOnlyList<CustomClusterConfig>> GetAll(); 
}