using Microsoft.EntityFrameworkCore;

namespace WebApp.Data;

public static class DatabaseMigration
{
    // PostgreSQL advisory lock key used to serialize EF Core migrations across replicas.
    private const long AdvisoryLockKey = 0x57414C4C45544D49;

    public static async Task MigrateWithLockAsync(WalletDbContext db, CancellationToken ct = default)
    {
        var connectionOpened = false;

        try
        {
            await db.Database.OpenConnectionAsync(ct);
            connectionOpened = true;

            await ExecuteLockCommandAsync(db, "SELECT pg_advisory_lock(@key)", ct);
            await db.Database.MigrateAsync(ct);
        }
        finally
        {
            if (connectionOpened)
            {
                try
                {
                    await ExecuteLockCommandAsync(
                        db,
                        "SELECT pg_advisory_unlock(@key)",
                        CancellationToken.None);
                }
                catch
                {
                    // The lock is also released when the connection closes.
                }

                await db.Database.CloseConnectionAsync();
            }
        }
    }

    private static async Task ExecuteLockCommandAsync(
        WalletDbContext db,
        string sql,
        CancellationToken ct)
    {
        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.CommandText = sql;
        command.CommandTimeout = 0;

        var key = command.CreateParameter();
        key.ParameterName = "key";
        key.Value = AdvisoryLockKey;
        command.Parameters.Add(key);

        await command.ExecuteScalarAsync(ct);
    }
}
