using Microsoft.Data.SqlClient;

namespace Core.Backend;

/// <summary>
/// await using var db = await database.Open(); then SqlCommand with @parameters. Never build SQL from input.
/// </summary>
public class Database
{
    // Retries errors that pass by themselves, such as a serverless database that is still waking up.
    private static readonly SqlRetryLogicBaseProvider Retry = SqlConfigurableRetryFactory.CreateExponentialRetryProvider(
        new SqlRetryLogicOption
        {
            NumberOfTries = 5,
            DeltaTime = TimeSpan.FromSeconds(5),
            MaxTimeInterval = TimeSpan.FromSeconds(20),
        });

    public static string ConnectionString =>
        Environment.GetEnvironmentVariable("DATABASE_URL") ?? "Server=localhost;Database=app";

    public async Task<SqlConnection> Open(CancellationToken cancel = default)
    {
        var connection = new SqlConnection(ConnectionString) { RetryLogicProvider = Retry };
        await connection.OpenAsync(cancel);
        return connection;
    }
}
