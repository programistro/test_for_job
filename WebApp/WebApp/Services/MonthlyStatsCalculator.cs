using System.Globalization;
using WebApp.Dtos;
using WebApp.Models;

namespace WebApp.Services;

/// <summary>
/// Monthly stats rules:
/// - months are cut in UTC;
/// - FAILED and HELD transactions are ignored, only COMPLETED count;
/// - transfers between the user's own accounts are excluded;
/// - refunds/reversals reduce the income or expense of the original transaction,
///   chargebacks (same direction as the root transaction) add to it;
/// - stats are grouped per (month, currency) because accounts may use different currencies.
/// </summary>
public static class MonthlyStatsCalculator
{
    public static IReadOnlyList<MonthlyStatDto> Calculate(
        IReadOnlyDictionary<int, string> userAccounts,
        IReadOnlyCollection<Transaction> transactions)
    {
        var byId = transactions.ToDictionary(t => t.Id);
        var buckets = new Dictionary<(string Month, string Currency), (decimal Income, decimal Expense, int Count)>();

        foreach (var transaction in transactions)
        {
            if (transaction.Status != TransactionStatus.COMPLETED)
            {
                continue;
            }

            var fromOwn = transaction.AccountFromId is int fromId && userAccounts.ContainsKey(fromId);
            var toOwn = transaction.AccountToId is int toId && userAccounts.ContainsKey(toId);

            // Transfers between the user's own accounts are internal and excluded.
            if (fromOwn == toOwn)
            {
                continue;
            }

            var directionOut = fromOwn;
            var currency = fromOwn
                ? userAccounts[transaction.AccountFromId!.Value]
                : userAccounts[transaction.AccountToId!.Value];

            // Follow the chain of completed parents; a HELD parent marks a hold capture
            // (normal transaction), not a refund.
            var root = transaction;
            while (root.ParentId is int parentId
                   && byId.TryGetValue(parentId, out var parent)
                   && parent.Status == TransactionStatus.COMPLETED)
            {
                root = parent;
            }

            var rootFromOwn = root.AccountFromId is int rootFrom && userAccounts.ContainsKey(rootFrom);
            var rootToOwn = root.AccountToId is int rootTo && userAccounts.ContainsKey(rootTo);

            bool expense;
            bool positive;

            if (rootFromOwn != rootToOwn)
            {
                var rootDirectionOut = rootFromOwn;
                expense = rootDirectionOut;
                positive = directionOut == rootDirectionOut;
            }
            else
            {
                expense = directionOut;
                positive = true;
            }

            var signedAmount = positive ? transaction.Amount : -transaction.Amount;
            var month = transaction.CreatedAt.UtcDateTime.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            var key = (month, currency);

            buckets.TryGetValue(key, out var current);
            if (expense)
            {
                current.Expense += signedAmount;
            }
            else
            {
                current.Income += signedAmount;
            }

            current.Count += 1;
            buckets[key] = current;
        }

        return buckets
            .OrderBy(entry => entry.Key.Month, StringComparer.Ordinal)
            .ThenBy(entry => entry.Key.Currency, StringComparer.Ordinal)
            .Select(entry => new MonthlyStatDto(
                entry.Key.Month,
                entry.Key.Currency,
                entry.Value.Income,
                entry.Value.Expense,
                entry.Value.Count))
            .ToList();
    }
}
