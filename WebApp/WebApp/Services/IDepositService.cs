using WebApp.Dtos;

namespace WebApp.Services;

public interface IDepositService
{
    Task<TransactionPayload> DepositAsync(
        int accountId,
        decimal amount,
        Guid requestId,
        CancellationToken ct);
}