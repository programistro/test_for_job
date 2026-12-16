using HotChocolate;
using HotChocolate.Execution;

namespace WebApp.GraphQL;

/// <summary>
/// Logs GraphQL errors and hides internal exception details outside Development.
/// Expected domain errors (with an explicit code) are passed through unchanged.
/// </summary>
public sealed class GraphQLErrorFilter(
    ILogger<GraphQLErrorFilter> logger,
    IHostEnvironment environment) : IErrorFilter
{
    public IError OnError(IError error)
    {
        if (error.Code is { Length: > 0 })
        {
            logger.LogWarning(
                "GraphQL error {Code}: {Message}",
                error.Code,
                error.Message);

            return error;
        }

        if (error.Exception is not null)
        {
            logger.LogError(
                error.Exception,
                "Unhandled exception while executing a GraphQL request.");

            if (!environment.IsDevelopment())
            {
                return ErrorBuilder.New()
                    .SetMessage("Internal server error.")
                    .SetCode("INTERNAL_SERVER_ERROR")
                    .SetPath(error.Path)
                    .Build();
            }

            return error;
        }

        logger.LogWarning("GraphQL error: {Message}", error.Message);

        return error;
    }
}
