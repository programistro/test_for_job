using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Dtos;

namespace WebApp.Services;

public sealed class MonthlyStatsService(WalletDbContext db) : IMonthlyStatsService
{
    public async Task<IReadOnlyList<MonthlyStatDto>> GetForUserAsync(int userId, CancellationToken ct)
    {
        var accounts = await db.Accounts
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .Select(a => new { a.Id, a.Currency })
            .ToListAsync(ct);

        if (accounts.Count == 0)
        {
            return [];
        }

        var currenciesByAccountId = accounts.ToDictionary(a => a.Id, a => a.Currency);
        var accountIds = currenciesByAccountId.Keys.ToList();

        var transactions = await db.Transactions
            .AsNoTracking()
            .Where(t => (t.AccountFromId != null && accountIds.Contains(t.AccountFromId.Value))
                     || (t.AccountToId != null && accountIds.Contains(t.AccountToId.Value)))
            .ToListAsync(ct);

        return MonthlyStatsCalculator.Calculate(currenciesByAccountId, transactions);
    }
}
