using HotChocolate;

namespace WebApp.Services;

internal static class WalletErrors
{
    public static void EnsureValidAmount(decimal amount)
    {
        if (amount <= 0)
        {
            throw Validation("Amount must be greater than zero.");
        }

        if (decimal.Round(amount, 4) != amount)
        {
            throw Validation("Amount must have at most 4 decimal places.");
        }
    }

    public static GraphQLException Validation(string message) =>
        Error("INVALID_INPUT", message);

    public static GraphQLException AccountNotFound(int accountId) =>
        Error(
            "ACCOUNT_NOT_FOUND",
            $"Account {accountId} not found.",
            new Dictionary<string, object> { ["accountId"] = accountId });

    public static GraphQLException InsufficientFunds(decimal available) =>
        Error(
            "INSUFFICIENT_FUNDS",
            "Insufficient funds.",
            new Dictionary<string, object> { ["available"] = available });

    public static GraphQLException RequestIdConflict(Guid requestId) =>
        Error(
            "REQUEST_ID_CONFLICT",
            $"RequestId {requestId} was already used for a different operation.",
            new Dictionary<string, object> { ["requestId"] = requestId });

    public static GraphQLException CurrencyMismatch(string fromCurrency, string toCurrency) =>
        Error(
            "CURRENCY_MISMATCH",
            $"Currency mismatch: {fromCurrency} to {toCurrency} is not supported.",
            new Dictionary<string, object>
            {
                ["fromCurrency"] = fromCurrency,
                ["toCurrency"] = toCurrency,
            });

    private static GraphQLException Error(
        string code,
        string message,
        IReadOnlyDictionary<string, object>? extensions = null)
    {
        var builder = ErrorBuilder.New()
            .SetMessage(message)
            .SetCode(code);

        if (extensions is not null)
        {
            foreach (var (key, value) in extensions)
            {
                builder.SetExtension(key, value);
            }
        }

        return new GraphQLException(builder.Build());
    }
}
