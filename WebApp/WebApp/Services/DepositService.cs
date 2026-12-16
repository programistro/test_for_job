using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Dtos;
using WebApp.Models;

namespace WebApp.Services;

public sealed class DepositService(WalletDbContext db, TimeProvider timeProvider) : IDepositService
{
    public async Task<TransactionPayload> DepositAsync(
        int accountId,
        decimal amount,
        Guid requestId,
        CancellationToken ct)
    {
        WalletErrors.EnsureValidAmount(amount);

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var account = await WalletPosting.LockAccountAsync(db, accountId, ct);
        if (account is null)
        {
            throw WalletErrors.AccountNotFound(accountId);
        }

        var existing = await WalletPosting.GetExistingResultAsync(
            db,
            requestId,
            accountFromId: null,
            accountToId: accountId,
            amount,
            payloadAccountId: accountId,
            ct);
        if (existing is not null)
        {
            await tx.CommitAsync(ct);
            return existing;
        }

        var createdAt = WalletPosting.UtcNow(timeProvider);
        var transaction = new Transaction
        {
            AccountFromId = null,
            AccountToId = accountId,
            Amount = amount,
            Status = TransactionStatus.COMPLETED,
            RequestId = requestId,
            CreatedAt = createdAt,
        };

        try
        {
            db.Transactions.Add(transaction);
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (WalletPosting.IsRequestIdUniqueViolation(ex))
        {
            await tx.RollbackAsync(ct);
            db.ChangeTracker.Clear();

            var concurrent = await WalletPosting.GetExistingResultAsync(
                db,
                requestId,
                accountFromId: null,
                accountToId: accountId,
                amount,
                payloadAccountId: accountId,
                ct);

            if (concurrent is not null)
            {
                return concurrent;
            }

            throw;
        }

        var balance = await WalletPosting.GetBalanceAsync(db, accountId, ct);
        await tx.CommitAsync(ct);

        return new TransactionPayload(
            transaction.Id,
            transaction.Amount,
            balance.Balance,
            balance.Available,
            transaction.CreatedAt);
    }
}
