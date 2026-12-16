using WebApp.Dtos;

namespace WebApp.Services;

public interface ITransferService
{
    Task<TransactionPayload> TransferAsync(
        int accountFromId,
        int accountToId,
        decimal amount,
        Guid requestId,
        CancellationToken ct);
}
