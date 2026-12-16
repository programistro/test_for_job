using HotChocolate;
using WebApp.Models;

namespace WebApp.Dtos;

[GraphQLName("Transaction")]
public sealed record TransactionDto(
    int Id,
    int? AccountFromId,
    int? AccountToId,
    decimal Amount,
    TransactionStatus Status,
    Guid RequestId,
    int? ParentId,
    DateTimeOffset CreatedAt)
{
    public static TransactionDto From(Transaction transaction) =>
        new(
            transaction.Id,
            transaction.AccountFromId,
            transaction.AccountToId,
            transaction.Amount,
            transaction.Status,
            transaction.RequestId,
            transaction.ParentId,
            transaction.CreatedAt);
}
