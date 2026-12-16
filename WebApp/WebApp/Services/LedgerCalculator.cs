using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Services;

public readonly record struct AccountBalance(decimal Balance, decimal Available);

public static class LedgerCalculator
{
    public static AccountBalance Calculate(
        IEnumerable<Transaction> transactions,
        int accountId,
        IReadOnlySet<int> resolvedHoldIds)
    {
        var balance = 0m;
        var activeHolds = 0m;

        foreach (var transaction in transactions)
        {
            if (transaction.Status == TransactionStatus.COMPLETED)
            {
                if (transaction.AccountToId == accountId)
                {
                    balance += transaction.Amount;
                }

                if (transaction.AccountFromId == accountId)
                {
                    balance -= transaction.Amount;
                }
            }
            else if (transaction.Status == TransactionStatus.HELD
                     && transaction.AccountFromId == accountId
                     && !resolvedHoldIds.Contains(transaction.Id))
            {
                activeHolds += transaction.Amount;
            }
        }

        return new AccountBalance(balance, balance - activeHolds);
    }

    public static async Task<HashSet<int>> GetResolvedHoldIdsAsync(WalletDbContext db, CancellationToken ct) =>
        await db.Transactions
            .AsNoTracking()
            .Where(t => t.ParentId != null)
            .Select(t => t.ParentId!.Value)
            .Distinct()
            .ToHashSetAsync(ct);
}
