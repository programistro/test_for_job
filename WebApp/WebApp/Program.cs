using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using WebApp;
using WebApp.Data;
using WebApp.Models;
using WebApp.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString =
    Environment.GetEnvironmentVariable("DATABASE_URL") is { Length: > 0 } fromEnvironment
        ? fromEnvironment
        : builder.Configuration.GetConnectionString("Wallet");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Database connection string is not configured. " +
        "Set ConnectionStrings:Wallet in appsettings.json or the DATABASE_URL environment variable.");
}

builder.Services.AddDbContext<WalletDbContext>(options =>
    options.UseNpgsql(connectionString, npgsql => npgsql.MapEnum<TransactionStatus>("transaction_status")));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IMonthlyStatsService, MonthlyStatsService>();
builder.Services.AddScoped<IDepositService, DepositService>();
builder.Services.AddScoped<IWithdrawService, WithdrawService>();
builder.Services.AddScoped<ITransferService, TransferService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Wallet API", Version = "v1" });
});
var allowGraphQLIntrospection =
    builder.Configuration.GetValue<bool?>("GraphQL:AllowIntrospection")
    ?? builder.Environment.IsDevelopment();

builder.Services.AddWalletGraphQl(builder.Environment, allowGraphQLIntrospection);

var app = builder.Build();

if (!EF.IsDesignTime)
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<WalletDbContext>();
    await DatabaseMigration.MigrateWithLockAsync(db);
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Wallet API v1");
});

app.MapScalarApiReference(options =>
{
    options
        .WithTitle("Wallet API")
        .WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json");
});

app.MapGet("/ping", () => "pong")
    .WithName("Ping")
    .WithSummary("Health probe")
    .WithTags("Health");
app.MapGraphQL("/graphql");

app.Run();
