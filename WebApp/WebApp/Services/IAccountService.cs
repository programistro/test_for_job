using WebApp.Dtos;

namespace WebApp.Services;

public interface IAccountService
{
    Task<IReadOnlyList<AccountDto>> GetByUserIdAsync(int userId, CancellationToken ct);

    Task<AccountBalance> GetBalanceAsync(int accountId, CancellationToken ct);
}
