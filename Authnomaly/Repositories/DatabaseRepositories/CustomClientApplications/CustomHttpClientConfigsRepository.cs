using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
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
    public async Task<ClusterCustomHttpClientConfig> FindById(string id)
    {
        var res = await _context.ClusterCustomHttpClientConfigs.FindAsync(id);
        return res ?? new ClusterCustomHttpClientConfig("not found");
    }

    public async Task<bool> Delete(string id)
    {
        var res = await _context.ClusterCustomHttpClientConfigs.Where(p=>p.Id.Equals(id)).ExecuteDeleteAsync();
        return res == 1;
    }
    public async Task<string> Add(ClusterCustomHttpClientConfig entity)
    {
        try
        {
            string? res =  await _context.Database
                .SqlQuery<string>(
                    $@"
                    SELECT add_cluster_custom_http_client_config({entity.Id},
                                                                 {(int?)entity.SslProtocols},
                                                                 {entity.AcceptAnyServerCertificate},
                                                                 {entity.MaxConnectionsPerServer},
                                                                 {entity.RequestHeaderEncoding},
                                                                 {entity.ResponseHeaderEncoding},
                                                                 {entity.ProxyAddress?.ToString()},
                                                                 {entity.ProxyBypassOnLocal},
                                                                 {entity.ProxyUseDefaultCredentials}) 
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