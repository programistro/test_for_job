namespace WebApp.Dtos;

[GraphQLName("TransactionPayload")]
public sealed record TransactionPayload(
    int TransactionId,
    decimal Amount,
    decimal Balance,
    decimal Available,
    DateTimeOffset CreatedAt);