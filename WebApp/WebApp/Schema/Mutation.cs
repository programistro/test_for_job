using HotChocolate;
using WebApp.Dtos;
using WebApp.Inputs;
using WebApp.Services;

namespace WebApp.GraphQL;

public class Mutation
{
    public async Task<TransactionPayload> Deposit(
        DepositInput input,
        [Service] IDepositService deposits,
        CancellationToken ct)
        => await deposits.DepositAsync(
            input.AccountId,
            input.Amount,
            WalletPosting.ResolveRequestId(input.RequestId),
            ct);

    public async Task<TransactionPayload> Withdraw(
        WithdrawInput input,
        [Service] IWithdrawService withdrawals,
        CancellationToken ct)
        => await withdrawals.WithdrawAsync(
            input.AccountId,
            input.Amount,
            WalletPosting.ResolveRequestId(input.RequestId),
            ct);

    public async Task<TransactionPayload> Transfer(
        TransferInput input,
        [Service] ITransferService transfers,
        CancellationToken ct)
        => await transfers.TransferAsync(
            input.AccountFromId,
            input.AccountToId,
            input.Amount,
            WalletPosting.ResolveRequestId(input.RequestId),
            ct);
}
