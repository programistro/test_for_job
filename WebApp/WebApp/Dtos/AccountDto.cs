using HotChocolate;

namespace WebApp.Dtos;

[GraphQLName("Account")]
public sealed record AccountDto(
    int Id,
    string Currency,
    decimal Balance,
    decimal Available,
    IReadOnlyList<TransactionDto> Transactions);
