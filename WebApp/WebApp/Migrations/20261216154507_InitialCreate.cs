using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using WebApp.Models;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApp.Migrations;

/// <inheritdoc />
public partial class _20261216154507_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:Enum:transaction_status", "completed,failed,held");

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "accounts",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<int>(type: "integer", nullable: false),
                currency = table.Column<string>(type: "char(3)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_accounts", x => x.id);
                table.ForeignKey(
                    name: "FK_accounts_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "transactions",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                account_from = table.Column<int>(type: "integer", nullable: true),
                account_to = table.Column<int>(type: "integer", nullable: true),
                amount = table.Column<double>(type: "double precision", nullable: false),
                status = table.Column<TransactionStatus>(type: "transaction_status", nullable: false),
                parent_id = table.Column<int>(type: "integer", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp(3) with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_transactions", x => x.id);
                table.ForeignKey(
                    name: "FK_transactions_accounts_account_from",
                    column: x => x.account_from,
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_transactions_accounts_account_to",
                    column: x => x.account_to,
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_transactions_transactions_parent_id",
                    column: x => x.parent_id,
                    principalTable: "transactions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.InsertData(
            table: "users",
            columns: new[] { "id", "name" },
            values: new object[,]
            {
                { 1, "Alice" },
                { 2, "Bob" },
                { 3, "Charlie" },
                { 4, "alice" },
                { 5, "Charlotte" },
                { 6, "Dave" },
                { 7, "Acme Payroll" },
                { 8, "Corner Store" },
                { 9, "FX Desk" },
                { 10, "Alice Jr" }
            });

        migrationBuilder.InsertData(
            table: "accounts",
            columns: new[] { "id", "currency", "user_id" },
            values: new object[,]
            {
                { 101, "USD", 1 },
                { 102, "USD", 1 },
                { 103, "EUR", 1 },
                { 104, "GBP", 1 },
                { 201, "USD", 2 },
                { 202, "EUR", 2 },
                { 203, "EUR", 2 },
                { 301, "USD", 3 },
                { 302, "GBP", 3 },
                { 401, "USD", 4 },
                { 501, "USD", 5 },
                { 701, "USD", 7 },
                { 702, "EUR", 7 },
                { 801, "USD", 8 },
                { 802, "EUR", 8 },
                { 901, "USD", 9 },
                { 902, "EUR", 9 },
                { 903, "GBP", 9 },
                { 1001, "USD", 10 }
            });

        migrationBuilder.InsertData(
            table: "transactions",
            columns: new[] { "id", "account_from", "account_to", "amount", "created_at", "parent_id", "status" },
            values: new object[,]
            {
                { 1, 701, 101, 2500.0999999999999, new DateTimeOffset(new DateTime(2025, 12, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 2, null, 101, 0.10000000000000001, new DateTimeOffset(new DateTime(2026, 1, 2, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 3, null, 101, 0.20000000000000001, new DateTimeOffset(new DateTime(2026, 1, 2, 10, 5, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 4, 101, 801, 45.670000000000002, new DateTimeOffset(new DateTime(2026, 1, 5, 18, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.HELD },
                { 6, 101, 102, 1000.0, new DateTimeOffset(new DateTime(2026, 1, 10, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 7, 701, 101, 2500.0999999999999, new DateTimeOffset(new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 8, 101, 801, 199.99000000000001, new DateTimeOffset(new DateTime(2026, 1, 20, 14, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 10, 101, null, 20.0, new DateTimeOffset(new DateTime(2026, 1, 31, 23, 59, 59, 999, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 11, 101, 801, 12.34, new DateTimeOffset(new DateTime(2026, 1, 31, 23, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, -5, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 12, null, 101, 0.29999999999999999, new DateTimeOffset(new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 14, 101, 401, 33.329999999999998, new DateTimeOffset(new DateTime(2026, 2, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 15, 101, 401, 33.329999999999998, new DateTimeOffset(new DateTime(2026, 2, 11, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 16, 101, 401, 33.329999999999998, new DateTimeOffset(new DateTime(2026, 2, 12, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 17, 101, 201, 150.0, new DateTimeOffset(new DateTime(2026, 2, 14, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.FAILED },
                { 18, 201, 101, 75.25, new DateTimeOffset(new DateTime(2026, 2, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 19, 101, 901, 1100.0, new DateTimeOffset(new DateTime(2026, 2, 20, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 20, 902, 103, 1012.0, new DateTimeOffset(new DateTime(2026, 2, 20, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 22, 101, 801, 300.0, new DateTimeOffset(new DateTime(2026, 3, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.HELD },
                { 23, 101, 801, 80.0, new DateTimeOffset(new DateTime(2026, 3, 6, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.HELD },
                { 25, 101, 801, 25.0, new DateTimeOffset(new DateTime(2026, 3, 8, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.HELD },
                { 27, null, 101, 1000.0, new DateTimeOffset(new DateTime(2026, 3, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.HELD },
                { 28, 701, 101, 2500.0999999999999, new DateTimeOffset(new DateTime(2026, 3, 12, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 29, 101, 801, 9.9700000000000006, new DateTimeOffset(new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 30, null, 102, 1.23, new DateTimeOffset(new DateTime(2026, 2, 1, 0, 0, 1, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 31, 102, 101, 500.0, new DateTimeOffset(new DateTime(2026, 3, 20, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 32, 102, 101, 200.0, new DateTimeOffset(new DateTime(2026, 4, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.HELD },
                { 33, 103, 802, 19.989999999999998, new DateTimeOffset(new DateTime(2026, 2, 22, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 34, 103, 802, 19.989999999999998, new DateTimeOffset(new DateTime(2026, 2, 23, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 35, 103, 802, 19.989999999999998, new DateTimeOffset(new DateTime(2026, 2, 24, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 37, 202, 103, 0.69999999999999996, new DateTimeOffset(new DateTime(2026, 3, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 38, 103, 202, 0.10000000000000001, new DateTimeOffset(new DateTime(2026, 3, 26, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 39, 103, null, 500.0, new DateTimeOffset(new DateTime(2026, 4, 2, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.FAILED },
                { 40, 701, 201, 1800.0, new DateTimeOffset(new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 41, 201, 301, 250.0, new DateTimeOffset(new DateTime(2026, 1, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 42, 301, 201, 125.0, new DateTimeOffset(new DateTime(2026, 2, 2, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 43, 201, 901, 500.0, new DateTimeOffset(new DateTime(2026, 2, 18, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 44, 902, 202, 460.0, new DateTimeOffset(new DateTime(2026, 2, 18, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 45, 201, 801, 88.879999999999995, new DateTimeOffset(new DateTime(2026, 2, 28, 23, 59, 59, 999, DateTimeKind.Unspecified), new TimeSpan(0, -8, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 46, 201, 801, 400.0, new DateTimeOffset(new DateTime(2026, 3, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 47, 201, null, 0.10000000000000001, new DateTimeOffset(new DateTime(2026, 3, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 48, 201, null, 0.10000000000000001, new DateTimeOffset(new DateTime(2026, 3, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 49, 201, null, 0.10000000000000001, new DateTimeOffset(new DateTime(2026, 3, 17, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 50, 201, 801, 60.0, new DateTimeOffset(new DateTime(2026, 3, 18, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.HELD },
                { 51, 401, 201, 10.0, new DateTimeOffset(new DateTime(2026, 3, 19, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 54, 202, 203, 200.0, new DateTimeOffset(new DateTime(2026, 2, 19, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 55, 203, 202, 50.0, new DateTimeOffset(new DateTime(2026, 3, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 56, 203, 802, 33.329999999999998, new DateTimeOffset(new DateTime(2026, 3, 2, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.HELD },
                { 57, null, 203, 100.0, new DateTimeOffset(new DateTime(2026, 3, 4, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.FAILED },
                { 58, null, 301, 1000.0, new DateTimeOffset(new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, -2, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 59, 301, 501, 77.769999999999996, new DateTimeOffset(new DateTime(2026, 1, 22, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 60, 301, 801, 120.0, new DateTimeOffset(new DateTime(2026, 2, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.HELD },
                { 63, 301, null, 5000.0, new DateTimeOffset(new DateTime(2026, 3, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.FAILED },
                { 64, null, 302, 300.0, new DateTimeOffset(new DateTime(2026, 3, 4, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.HELD },
                { 65, null, 302, 300.0, new DateTimeOffset(new DateTime(2026, 3, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.FAILED },
                { 66, null, 401, 50.0, new DateTimeOffset(new DateTime(2026, 1, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 67, null, 1001, 999.99000000000001, new DateTimeOffset(new DateTime(2026, 1, 4, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 68, null, 501, 42.0, new DateTimeOffset(new DateTime(2026, 1, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 69, null, 701, 10000.0, new DateTimeOffset(new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 70, null, 902, 2000.0, new DateTimeOffset(new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, TransactionStatus.COMPLETED },
                { 5, 101, 801, 45.670000000000002, new DateTimeOffset(new DateTime(2026, 1, 6, 3, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 4, TransactionStatus.COMPLETED },
                { 9, 801, 101, 50.0, new DateTimeOffset(new DateTime(2026, 1, 25, 11, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 8, TransactionStatus.COMPLETED },
                { 13, 801, 101, 49.990000000000002, new DateTimeOffset(new DateTime(2026, 2, 3, 11, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 8, TransactionStatus.COMPLETED },
                { 21, 801, 101, 100.0, new DateTimeOffset(new DateTime(2026, 3, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 3, 0, 0, 0)), 8, TransactionStatus.COMPLETED },
                { 24, 101, 801, 64.5, new DateTimeOffset(new DateTime(2026, 3, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 23, TransactionStatus.COMPLETED },
                { 26, 101, 801, 25.0, new DateTimeOffset(new DateTime(2026, 3, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 25, TransactionStatus.FAILED },
                { 36, 802, 103, 19.989999999999998, new DateTimeOffset(new DateTime(2026, 3, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 34, TransactionStatus.COMPLETED },
                { 52, 801, 201, 400.0, new DateTimeOffset(new DateTime(2026, 4, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 46, TransactionStatus.COMPLETED },
                { 61, 301, 801, 120.0, new DateTimeOffset(new DateTime(2026, 2, 6, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 60, TransactionStatus.COMPLETED },
                { 53, 201, 801, 400.0, new DateTimeOffset(new DateTime(2026, 4, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 52, TransactionStatus.COMPLETED },
                { 62, 801, 301, 120.0, new DateTimeOffset(new DateTime(2026, 3, 2, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 61, TransactionStatus.COMPLETED }
            });

        migrationBuilder.CreateIndex(
            name: "IX_accounts_user_id",
            table: "accounts",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_transactions_account_from",
            table: "transactions",
            column: "account_from");

        migrationBuilder.CreateIndex(
            name: "IX_transactions_account_to",
            table: "transactions",
            column: "account_to");

        migrationBuilder.CreateIndex(
            name: "IX_transactions_parent_id",
            table: "transactions",
            column: "parent_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "transactions");

        migrationBuilder.DropTable(
            name: "accounts");

        migrationBuilder.DropTable(
            name: "users");

        migrationBuilder.AlterDatabase()
            .OldAnnotation("Npgsql:Enum:transaction_status", "completed,failed,held");
    }
}
