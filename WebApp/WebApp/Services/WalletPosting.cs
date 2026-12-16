using Microsoft.EntityFrameworkCore;
using Npgsql;
using WebApp.Data;
using WebApp.Dtos;
using WebApp.Models;

namespace WebApp.Services;

public static class WalletPosting
{
    public const string RequestIdIndexName = "ux_transactions_request_id";


    public static Guid ResolveRequestId(Guid? requestId)
    {
        if (requestId is null)
        {
            return Guid.NewGuid();
        }

        if (requestId.Value == Guid.Empty)
        {
            throw WalletErrors.Validation("RequestId must not be empty.");
        }

        return requestId.Value;
    }

    public static async Task<TransactionPayload?> GetExistingResultAsync(
        WalletDbContext db,
        Guid requestId,
        int? accountFromId,
        int? accountToId,
        decimal amount,
        int payloadAccountId,
        CancellationToken ct)
    {
        var existing = await db.Transactions
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.RequestId == requestId, ct);

        if (existing is null)
        {
            return null;
        }

        if (existing.AccountFromId != accountFromId
            || existing.AccountToId != accountToId
            || existing.Amount != amount)
        {
            throw WalletErrors.RequestIdConflict(requestId);
        }

        var balance = await GetBalanceAsync(db, payloadAccountId, ct);

        return new TransactionPayload(
            existing.Id,
            existing.Amount,
            balance.Balance,
            balance.Available,
            existing.CreatedAt);
    }

    public static bool IsRequestIdUniqueViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: RequestIdIndexName,
        };

    public static async Task<Account?> LockAccountAsync(
        WalletDbContext db,
        int accountId,
        CancellationToken ct)
    {
        var accounts = await db.Accounts
            .FromSql($"SELECT * FROM accounts WHERE id = {accountId} FOR UPDATE")
            .ToListAsync(ct);

        return accounts.FirstOrDefault();
    }

    public static async Task<List<Account>> LockAccountsAsync(
        WalletDbContext db,
        int firstAccountId,
        int secondAccountId,
        CancellationToken ct)
        => await db.Accounts
            .FromSql(
                $"SELECT * FROM accounts WHERE id IN ({firstAccountId}, {secondAccountId}) ORDER BY id FOR UPDATE")
            .ToListAsync(ct);

    public static async Task<AccountBalance> GetBalanceAsync(
        WalletDbContext db,
        int accountId,
        CancellationToken ct)
    {
        var transactions = await db.Transactions
            .AsNoTracking()
            .Where(t => t.AccountFromId == accountId || t.AccountToId == accountId)
            .ToListAsync(ct);

        var resolvedHoldIds = await LedgerCalculator.GetResolvedHoldIdsAsync(db, ct);

        return LedgerCalculator.Calculate(transactions, accountId, resolvedHoldIds);
    }

    public static DateTimeOffset UtcNow(TimeProvider timeProvider)
    {
        var now = timeProvider.GetUtcNow();
        var ticks = now.Ticks - (now.Ticks % TimeSpan.TicksPerMillisecond);

        return new DateTimeOffset(ticks, TimeSpan.Zero);
    }
}
