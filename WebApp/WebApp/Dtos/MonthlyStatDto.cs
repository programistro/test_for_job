using HotChocolate;

namespace WebApp.Dtos;

[GraphQLName("MonthlyStats")]
public sealed record MonthlyStatDto(
    string Month,
    string Currency,
    decimal Income,
    decimal Expense,
    int Count);
