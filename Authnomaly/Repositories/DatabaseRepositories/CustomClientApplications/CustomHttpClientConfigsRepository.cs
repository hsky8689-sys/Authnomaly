using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Authnomaly.Utils;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class CustomHttpClientConfigsRepository : IUserCustomHttpClientConfigsRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public CustomHttpClientConfigsRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }
    public async Task<ClusterCustomHttpClientConfig> FindById(Guid id)
    {
        var res = await _context.ClusterCustomHttpClientConfigs.FindAsync(id);
        return res ?? new ClusterCustomHttpClientConfig(Guid.Empty);
    }

    public async Task<bool> Delete(Guid id)
    {
        if (EntityIds.IsDefault(id))
            return false;
        var res = await _context.ClusterCustomHttpClientConfigs.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<Guid> Add(ClusterCustomHttpClientConfig entity)
    {
        try
        {
            Guid res =  await _context.Database
                .SqlQuery<Guid>(
                    $@"
                    SELECT add_cluster_custom_http_client_config({entity.Id},
                                                                 {(int?)entity.SslProtocols},
                                                                 {entity.AcceptAnyServerCertificate},
                                                                 {entity.MaxConnectionsPerServer},
                                                                 {entity.EnableMultipleHttp2Connections},
                                                                 {entity.RequestHeaderEncoding},
                                                                 {entity.ResponseHeaderEncoding},
                                                                 {entity.ProxyAddress?.ToString()},
                                                                 {entity.ProxyBypassOnLocal},
                                                                 {entity.ProxyUseDefaultCredentials}) 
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