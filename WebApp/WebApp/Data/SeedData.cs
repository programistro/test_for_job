using WebApp.Models;

namespace WebApp.Data;

/// <summary>
/// Seed data carried over from the original template migrations.
/// </summary>
public static class SeedData
{
    public static readonly User[] Users =
    [
        new() { Id = 1, Name = "Alice" },
        new() { Id = 2, Name = "Bob" },
        new() { Id = 3, Name = "Charlie" },
        new() { Id = 4, Name = "alice" },
        new() { Id = 5, Name = "Charlotte" },
        new() { Id = 6, Name = "Dave" },
        new() { Id = 7, Name = "Acme Payroll" },
        new() { Id = 8, Name = "Corner Store" },
        new() { Id = 9, Name = "FX Desk" },
        new() { Id = 10, Name = "Alice Jr" },
    ];

    public static readonly Account[] Accounts =
    [
        new() { Id = 101, UserId = 1, Currency = "USD" },
        new() { Id = 102, UserId = 1, Currency = "USD" },
        new() { Id = 103, UserId = 1, Currency = "EUR" },
        new() { Id = 104, UserId = 1, Currency = "GBP" },
        new() { Id = 201, UserId = 2, Currency = "USD" },
        new() { Id = 202, UserId = 2, Currency = "EUR" },
        new() { Id = 203, UserId = 2, Currency = "EUR" },
        new() { Id = 301, UserId = 3, Currency = "USD" },
        new() { Id = 302, UserId = 3, Currency = "GBP" },
        new() { Id = 401, UserId = 4, Currency = "USD" },
        new() { Id = 501, UserId = 5, Currency = "USD" },
        new() { Id = 701, UserId = 7, Currency = "USD" },
        new() { Id = 702, UserId = 7, Currency = "EUR" },
        new() { Id = 801, UserId = 8, Currency = "USD" },
        new() { Id = 802, UserId = 8, Currency = "EUR" },
        new() { Id = 901, UserId = 9, Currency = "USD" },
        new() { Id = 902, UserId = 9, Currency = "EUR" },
        new() { Id = 903, UserId = 9, Currency = "GBP" },
        new() { Id = 1001, UserId = 10, Currency = "USD" },
    ];

    public static readonly Transaction[] Transactions =
    [
        Tx(1, 701, 101, 2500.10m, TransactionStatus.COMPLETED, null, At(2025, 12, 15, 9, 0, 0)),
        Tx(2, null, 101, 0.10m, TransactionStatus.COMPLETED, null, At(2026, 1, 2, 10, 0, 0)),
        Tx(3, null, 101, 0.20m, TransactionStatus.COMPLETED, null, At(2026, 1, 2, 10, 5, 0)),
        Tx(4, 101, 801, 45.67m, TransactionStatus.HELD, null, At(2026, 1, 5, 18, 0, 0)),
        Tx(5, 101, 801, 45.67m, TransactionStatus.COMPLETED, 4, At(2026, 1, 6, 3, 0, 0)),
        Tx(6, 101, 102, 1000.00m, TransactionStatus.COMPLETED, null, At(2026, 1, 10, 12, 0, 0)),
        Tx(7, 701, 101, 2500.10m, TransactionStatus.COMPLETED, null, At(2026, 1, 15, 9, 0, 0)),
        Tx(8, 101, 801, 199.99m, TransactionStatus.COMPLETED, null, At(2026, 1, 20, 14, 0, 0)),
        Tx(9, 801, 101, 50.00m, TransactionStatus.COMPLETED, 8, At(2026, 1, 25, 11, 0, 0)),
        Tx(10, 101, null, 20.00m, TransactionStatus.COMPLETED, null, At(2026, 1, 31, 23, 59, 59, 999)),
        Tx(11, 101, 801, 12.34m, TransactionStatus.COMPLETED, null, At(2026, 1, 31, 23, 30, 0, 0, -5)),
        Tx(12, null, 101, 0.30m, TransactionStatus.COMPLETED, null, At(2026, 2, 1, 0, 0, 0)),
        Tx(13, 801, 101, 49.99m, TransactionStatus.COMPLETED, 8, At(2026, 2, 3, 11, 0, 0)),
        Tx(14, 101, 401, 33.33m, TransactionStatus.COMPLETED, null, At(2026, 2, 10, 10, 0, 0)),
        Tx(15, 101, 401, 33.33m, TransactionStatus.COMPLETED, null, At(2026, 2, 11, 10, 0, 0)),
        Tx(16, 101, 401, 33.33m, TransactionStatus.COMPLETED, null, At(2026, 2, 12, 10, 0, 0)),
        Tx(17, 101, 201, 150.00m, TransactionStatus.FAILED, null, At(2026, 2, 14, 10, 0, 0)),
        Tx(18, 201, 101, 75.25m, TransactionStatus.COMPLETED, null, At(2026, 2, 15, 10, 0, 0)),
        Tx(19, 101, 901, 1100.00m, TransactionStatus.COMPLETED, null, At(2026, 2, 20, 12, 0, 0)),
        Tx(20, 902, 103, 1012.00m, TransactionStatus.COMPLETED, null, At(2026, 2, 20, 12, 0, 0)),
        Tx(21, 801, 101, 100.00m, TransactionStatus.COMPLETED, 8, At(2026, 3, 1, 1, 0, 0, 0, 3)),
        Tx(22, 101, 801, 300.00m, TransactionStatus.HELD, null, At(2026, 3, 5, 10, 0, 0)),
        Tx(23, 101, 801, 80.00m, TransactionStatus.HELD, null, At(2026, 3, 6, 10, 0, 0)),
        Tx(24, 101, 801, 64.50m, TransactionStatus.COMPLETED, 23, At(2026, 3, 7, 10, 0, 0)),
        Tx(25, 101, 801, 25.00m, TransactionStatus.HELD, null, At(2026, 3, 8, 10, 0, 0)),
        Tx(26, 101, 801, 25.00m, TransactionStatus.FAILED, 25, At(2026, 3, 9, 10, 0, 0)),
        Tx(27, null, 101, 1000.00m, TransactionStatus.HELD, null, At(2026, 3, 10, 10, 0, 0)),
        Tx(28, 701, 101, 2500.10m, TransactionStatus.COMPLETED, null, At(2026, 3, 12, 9, 0, 0)),
        Tx(29, 101, 801, 9.97m, TransactionStatus.COMPLETED, null, At(2026, 12, 1, 8, 0, 0)),
        Tx(30, null, 102, 1.23m, TransactionStatus.COMPLETED, null, At(2026, 2, 1, 0, 0, 1)),
        Tx(31, 102, 101, 500.00m, TransactionStatus.COMPLETED, null, At(2026, 3, 20, 12, 0, 0)),
        Tx(32, 102, 101, 200.00m, TransactionStatus.HELD, null, At(2026, 4, 1, 12, 0, 0)),
        Tx(33, 103, 802, 19.99m, TransactionStatus.COMPLETED, null, At(2026, 2, 22, 10, 0, 0)),
        Tx(34, 103, 802, 19.99m, TransactionStatus.COMPLETED, null, At(2026, 2, 23, 10, 0, 0)),
        Tx(35, 103, 802, 19.99m, TransactionStatus.COMPLETED, null, At(2026, 2, 24, 10, 0, 0)),
        Tx(36, 802, 103, 19.99m, TransactionStatus.COMPLETED, 34, At(2026, 3, 3, 10, 0, 0)),
        Tx(37, 202, 103, 0.70m, TransactionStatus.COMPLETED, null, At(2026, 3, 25, 10, 0, 0)),
        Tx(38, 103, 202, 0.10m, TransactionStatus.COMPLETED, null, At(2026, 3, 26, 10, 0, 0)),
        Tx(39, 103, null, 500.00m, TransactionStatus.FAILED, null, At(2026, 4, 2, 10, 0, 0)),
        Tx(40, 701, 201, 1800.00m, TransactionStatus.COMPLETED, null, At(2026, 1, 15, 9, 0, 0)),
        Tx(41, 201, 301, 250.00m, TransactionStatus.COMPLETED, null, At(2026, 1, 20, 10, 0, 0)),
        Tx(42, 301, 201, 125.00m, TransactionStatus.COMPLETED, null, At(2026, 2, 2, 10, 0, 0)),
        Tx(43, 201, 901, 500.00m, TransactionStatus.COMPLETED, null, At(2026, 2, 18, 12, 0, 0)),
        Tx(44, 902, 202, 460.00m, TransactionStatus.COMPLETED, null, At(2026, 2, 18, 12, 0, 0)),
        Tx(45, 201, 801, 88.88m, TransactionStatus.COMPLETED, null, At(2026, 2, 28, 23, 59, 59, 999, -8)),
        Tx(46, 201, 801, 400.00m, TransactionStatus.COMPLETED, null, At(2026, 3, 10, 10, 0, 0)),
        Tx(47, 201, null, 0.10m, TransactionStatus.COMPLETED, null, At(2026, 3, 15, 10, 0, 0)),
        Tx(48, 201, null, 0.10m, TransactionStatus.COMPLETED, null, At(2026, 3, 16, 10, 0, 0)),
        Tx(49, 201, null, 0.10m, TransactionStatus.COMPLETED, null, At(2026, 3, 17, 10, 0, 0)),
        Tx(50, 201, 801, 60.00m, TransactionStatus.HELD, null, At(2026, 3, 18, 10, 0, 0)),
        Tx(51, 401, 201, 10.00m, TransactionStatus.COMPLETED, null, At(2026, 3, 19, 10, 0, 0)),
        Tx(52, 801, 201, 400.00m, TransactionStatus.COMPLETED, 46, At(2026, 4, 5, 10, 0, 0)),
        Tx(53, 201, 801, 400.00m, TransactionStatus.COMPLETED, 52, At(2026, 4, 20, 10, 0, 0)),
        Tx(54, 202, 203, 200.00m, TransactionStatus.COMPLETED, null, At(2026, 2, 19, 10, 0, 0)),
        Tx(55, 203, 202, 50.00m, TransactionStatus.COMPLETED, null, At(2026, 3, 1, 10, 0, 0)),
        Tx(56, 203, 802, 33.33m, TransactionStatus.HELD, null, At(2026, 3, 2, 10, 0, 0)),
        Tx(57, null, 203, 100.00m, TransactionStatus.FAILED, null, At(2026, 3, 4, 10, 0, 0)),
        Tx(58, null, 301, 1000.00m, TransactionStatus.COMPLETED, null, At(2025, 12, 31, 23, 0, 0, 0, -2)),
        Tx(59, 301, 501, 77.77m, TransactionStatus.COMPLETED, null, At(2026, 1, 22, 10, 0, 0)),
        Tx(60, 301, 801, 120.00m, TransactionStatus.HELD, null, At(2026, 2, 5, 10, 0, 0)),
        Tx(61, 301, 801, 120.00m, TransactionStatus.COMPLETED, 60, At(2026, 2, 6, 10, 0, 0)),
        Tx(62, 801, 301, 120.00m, TransactionStatus.COMPLETED, 61, At(2026, 3, 2, 10, 0, 0)),
        Tx(63, 301, null, 5000.00m, TransactionStatus.FAILED, null, At(2026, 3, 3, 10, 0, 0)),
        Tx(64, null, 302, 300.00m, TransactionStatus.HELD, null, At(2026, 3, 4, 10, 0, 0)),
        Tx(65, null, 302, 300.00m, TransactionStatus.FAILED, null, At(2026, 3, 5, 10, 0, 0)),
        Tx(66, null, 401, 50.00m, TransactionStatus.COMPLETED, null, At(2026, 1, 3, 10, 0, 0)),
        Tx(67, null, 1001, 999.99m, TransactionStatus.COMPLETED, null, At(2026, 1, 4, 10, 0, 0)),
        Tx(68, null, 501, 42.00m, TransactionStatus.COMPLETED, null, At(2026, 1, 5, 10, 0, 0)),
        Tx(69, null, 701, 10000.00m, TransactionStatus.COMPLETED, null, At(2025, 11, 1, 0, 0, 0)),
        Tx(70, null, 902, 2000.00m, TransactionStatus.COMPLETED, null, At(2025, 11, 1, 0, 0, 0)),
    ];

    private static Transaction Tx(
        int id,
        int? accountFromId,
        int? accountToId,
        decimal amount,
        TransactionStatus status,
        int? parentId,
        DateTimeOffset createdAt) =>
        new()
        {
            Id = id,
            AccountFromId = accountFromId,
            AccountToId = accountToId,
            Amount = amount,
            Status = status,
            ParentId = parentId,
            CreatedAt = createdAt,
        };

    private static DateTimeOffset At(
        int year,
        int month,
        int day,
        int hour,
        int minute,
        int second,
        int millisecond = 0,
        int offsetHours = 0) =>
        new(year, month, day, hour, minute, second, millisecond, TimeSpan.FromHours(offsetHours));
}
