using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using Konscious.Security.Cryptography;

namespace Authnomaly.Utils;

public class QueueFullException : Exception
{ 
    public QueueFullException(string message) : base(message) { }
}
public class Encryption
{
    private static ConcurrencyLimiter _limiter = new ConcurrencyLimiter(new ConcurrencyLimiterOptions
    {
        PermitLimit = Int32.Parse(Environment.GetEnvironmentVariable("PASSWORD_HASH_LIMIT") ?? throw new ArgumentException("PASSWORD HASH LIMIT MISSING")),
        QueueLimit = Int32.Parse(Environment.GetEnvironmentVariable("PASSWORD_HASH_QUEUE_LIMIT") ?? throw new ArgumentException("PASSWORD HASH QUEUE LIMIT MISSING")),
        QueueProcessingOrder = QueueProcessingOrder.OldestFirst
    });
    public static (byte[] Hash, byte[] Salt) HashPassword(string password)
    {
            using var lease = _limiter.AttemptAcquire();
            if (!lease.IsAcquired)
            {
                throw new QueueFullException("Too much clients waiting to hash passwords");
            }
            var plainPassword = Encoding.UTF8.GetBytes(password); 
            try
            {
                byte[] salt = RandomNumberGenerator.GetBytes(16);
                using var argon2 = new Argon2id(plainPassword)
                {
                    Salt = salt,
                    DegreeOfParallelism = 1,
                    Iterations = 2,
                    MemorySize = 19456
                };
                byte[] hash = argon2.GetBytes(32);
                return (hash, salt);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(plainPassword);
            }
    }
    public static bool VerifyPassword(string password, byte[] storedHash, byte[] storedSalt)
    {
        using var lease = _limiter.AttemptAcquire();
        if (!lease.IsAcquired)
        {
            throw new QueueFullException("Too much clients waiting to verify passwords");
        }
        var plainPassword = Encoding.UTF8.GetBytes(password); 
        try
        {
            using var argon2 = new Argon2id(plainPassword)
            {
                Salt = storedSalt,
                DegreeOfParallelism = 1,
                Iterations = 2,
                MemorySize = 19456
            };
            byte[] candidateHash = argon2.GetBytes(32);
            return CryptographicOperations.FixedTimeEquals(candidateHash, storedHash);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(plainPassword);
        }
    }

    public static void DeleteFromRam(byte[] storedHash, byte[] storedSalt)
    {
        //zerorizes hashed passwords from RAM MEMORY
        CryptographicOperations.ZeroMemory(storedHash);
        CryptographicOperations.ZeroMemory(storedSalt);
    }
}