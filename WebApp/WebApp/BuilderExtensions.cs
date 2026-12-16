using WebApp.GraphQL;
using WebApp.Schema;

namespace WebApp;

public static class BuilderExtensions
{
    public static IServiceCollection AddWalletGraphQl(
        this IServiceCollection services,
        IHostEnvironment environment,
        bool allowIntrospection)
    {
        services
            .AddGraphQLServer()
            .AddQueryType<Query>()
            .AddMutationType<Mutation>()
            .AddType<UserExtensions>()
            .DisableIntrospection(!allowIntrospection)
            .AddMaxExecutionDepthRule(maxAllowedExecutionDepth: 10)
            .ModifyParserOptions(options =>
            {
                options.MaxAllowedFields = 1000;
                options.MaxAllowedTokens = 5000;
                options.MaxAllowedNodes = 5000;
                options.MaxAllowedRecursionDepth = 15;
            })
            .ModifyRequestOptions(options =>
            {
                options.ExecutionTimeout = TimeSpan.FromSeconds(15);
                options.IncludeExceptionDetails = environment.IsDevelopment();
            })
            .AddApplicationService<ILogger<GraphQLErrorFilter>>()
            .AddApplicationService<ILogger<GraphQLLoggingDiagnosticEventListener>>()
            .AddErrorFilter(sp => new GraphQLErrorFilter(
                sp.GetRequiredService<ILogger<GraphQLErrorFilter>>(),
                environment))
            .AddDiagnosticEventListener<GraphQLLoggingDiagnosticEventListener>();

        return services;
    }
}