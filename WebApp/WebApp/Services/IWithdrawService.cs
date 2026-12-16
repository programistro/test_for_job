using WebApp.Dtos;

namespace WebApp.Services;

public interface IWithdrawService
{
    Task<TransactionPayload> WithdrawAsync(
        int accountId,
        decimal amount,
        Guid requestId,
        CancellationToken ct);
}
