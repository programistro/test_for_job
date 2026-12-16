using System.Diagnostics;
using HotChocolate;
using HotChocolate.Execution;
using HotChocolate.Execution.Instrumentation;

namespace WebApp.GraphQL;

/// <summary>
/// Logs every GraphQL request with its operation name and duration,
/// and reports failures that happen before execution starts.
/// </summary>
public sealed class GraphQLLoggingDiagnosticEventListener(
    ILogger<GraphQLLoggingDiagnosticEventListener> logger)
    : ExecutionDiagnosticEventListener
{
    public override IDisposable ExecuteRequest(RequestContext context)
    {
        var operationName = context.Request.OperationName ?? "anonymous";
        var stopwatch = Stopwatch.StartNew();

        return new RequestScope(logger, operationName, stopwatch);
    }

    public override void RequestError(RequestContext context, Exception exception)
    {
        logger.LogError(exception, "GraphQL request failed before execution.");
    }

    private sealed class RequestScope(
        ILogger logger,
        string operationName,
        Stopwatch stopwatch) : IDisposable
    {
        public void Dispose()
        {
            stopwatch.Stop();

            logger.LogInformation(
                "GraphQL operation {OperationName} finished in {ElapsedMilliseconds} ms.",
                operationName,
                stopwatch.ElapsedMilliseconds);
        }
    }
}
