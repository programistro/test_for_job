using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Dtos;

namespace WebApp.Services;

public sealed class AccountService(WalletDbContext db) : IAccountService
{
    public async Task<IReadOnlyList<AccountDto>> GetByUserIdAsync(int userId, CancellationToken ct)
    {
        var accounts = await db.Accounts
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderBy(a => a.Id)
            .ToListAsync(ct);

        if (accounts.Count == 0)
        {
            return [];
        }

        var accountIds = accounts.Select(a => a.Id).ToList();

        var transactions = await db.Transactions
            .AsNoTracking()
            .Where(t => (t.AccountFromId != null && accountIds.Contains(t.AccountFromId.Value))
                     || (t.AccountToId != null && accountIds.Contains(t.AccountToId.Value)))
            .ToListAsync(ct);

        var resolvedHoldIds = await LedgerCalculator.GetResolvedHoldIdsAsync(db, ct);

        var result = new List<AccountDto>(accounts.Count);
        foreach (var account in accounts)
        {
            var accountTransactions = transactions
                .Where(t => t.AccountFromId == account.Id || t.AccountToId == account.Id)
                .OrderByDescending(t => t.CreatedAt)
                .ThenByDescending(t => t.Id)
                .ToList();

            var balance = LedgerCalculator.Calculate(accountTransactions, account.Id, resolvedHoldIds);

            result.Add(new AccountDto(
                account.Id,
                account.Currency,
                balance.Balance,
                balance.Available,
                accountTransactions.Select(TransactionDto.From).ToList()));
        }

        return result;
    }

    public async Task<AccountBalance> GetBalanceAsync(int accountId, CancellationToken ct)
    {
        var transactions = await db.Transactions
            .AsNoTracking()
            .Where(t => t.AccountFromId == accountId || t.AccountToId == accountId)
            .ToListAsync(ct);

        var resolvedHoldIds = await LedgerCalculator.GetResolvedHoldIdsAsync(db, ct);

        return LedgerCalculator.Calculate(transactions, accountId, resolvedHoldIds);
    }
}
