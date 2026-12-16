using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Dtos;
using WebApp.Models;

namespace WebApp.Services;

public sealed class TransferService(WalletDbContext db, TimeProvider timeProvider) : ITransferService
{
    public async Task<TransactionPayload> TransferAsync(
        int accountFromId,
        int accountToId,
        decimal amount,
        Guid requestId,
        CancellationToken ct)
    {
        WalletErrors.EnsureValidAmount(amount);

        if (accountFromId == accountToId)
        {
            throw WalletErrors.Validation("Source and destination accounts must differ.");
        }

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        // Lock both rows in id order so concurrent opposite transfers cannot deadlock.
        var accounts = await WalletPosting.LockAccountsAsync(db, accountFromId, accountToId, ct);
        var from = accounts.FirstOrDefault(a => a.Id == accountFromId)
            ?? throw WalletErrors.AccountNotFound(accountFromId);
        var to = accounts.FirstOrDefault(a => a.Id == accountToId)
            ?? throw WalletErrors.AccountNotFound(accountToId);

        var existing = await WalletPosting.GetExistingResultAsync(
            db,
            requestId,
            accountFromId: accountFromId,
            accountToId: accountToId,
            amount,
            payloadAccountId: accountFromId,
            ct);
        if (existing is not null)
        {
            await tx.CommitAsync(ct);
            return existing;
        }

        if (!string.Equals(from.Currency, to.Currency, StringComparison.Ordinal))
        {
            throw WalletErrors.CurrencyMismatch(from.Currency, to.Currency);
        }

        var before = await WalletPosting.GetBalanceAsync(db, accountFromId, ct);
        if (before.Available < amount)
        {
            throw WalletErrors.InsufficientFunds(before.Available);
        }

        var createdAt = WalletPosting.UtcNow(timeProvider);
        var transaction = new Transaction
        {
            AccountFromId = accountFromId,
            AccountToId = accountToId,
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
                accountFromId: accountFromId,
                accountToId: accountToId,
                amount,
                payloadAccountId: accountFromId,
                ct);

            if (concurrent is not null)
            {
                return concurrent;
            }

            throw;
        }

        var after = await WalletPosting.GetBalanceAsync(db, accountFromId, ct);
        await tx.CommitAsync(ct);

        return new TransactionPayload(
            transaction.Id,
            transaction.Amount,
            after.Balance,
            after.Available,
            transaction.CreatedAt);
    }
}
