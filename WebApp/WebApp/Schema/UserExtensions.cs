using HotChocolate;
using WebApp.Dtos;
using WebApp.Services;

namespace WebApp.Schema;

[ExtendObjectType(typeof(UserDto))]
public sealed class UserExtensions
{
    public async Task<IReadOnlyList<AccountDto>> GetAccounts(
        [Parent] UserDto user,
        [Service] IAccountService accounts,
        CancellationToken ct)
        => await accounts.GetByUserIdAsync(user.Id, ct);

    public async Task<IReadOnlyList<MonthlyStatDto>> GetMonthlyStats(
        [Parent] UserDto user,
        [Service] IMonthlyStatsService stats,
        CancellationToken ct)
        => await stats.GetForUserAsync(user.Id, ct);
}
