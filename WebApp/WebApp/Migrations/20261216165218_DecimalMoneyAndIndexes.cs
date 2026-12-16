using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.Migrations;

/// <inheritdoc />
public partial class _20261216165218_DecimalMoneyAndIndexes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameIndex(
            name: "IX_transactions_parent_id",
            table: "transactions",
            newName: "ix_transactions_parent_id");

        migrationBuilder.RenameIndex(
            name: "IX_transactions_account_to",
            table: "transactions",
            newName: "ix_transactions_account_to");

        migrationBuilder.RenameIndex(
            name: "IX_transactions_account_from",
            table: "transactions",
            newName: "ix_transactions_account_from");

        migrationBuilder.AlterColumn<decimal>(
            name: "amount",
            table: "transactions",
            type: "numeric(19,4)",
            precision: 19,
            scale: 4,
            nullable: false,
            oldClrType: typeof(double),
            oldType: "double precision");

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 1,
            column: "amount",
            value: 2500.10m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 2,
            column: "amount",
            value: 0.10m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 3,
            column: "amount",
            value: 0.20m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 4,
            column: "amount",
            value: 45.67m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 5,
            column: "amount",
            value: 45.67m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 6,
            column: "amount",
            value: 1000.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 7,
            column: "amount",
            value: 2500.10m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 8,
            column: "amount",
            value: 199.99m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 9,
            column: "amount",
            value: 50.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 10,
            column: "amount",
            value: 20.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 11,
            column: "amount",
            value: 12.34m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 12,
            column: "amount",
            value: 0.30m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 13,
            column: "amount",
            value: 49.99m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 14,
            column: "amount",
            value: 33.33m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 15,
            column: "amount",
            value: 33.33m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 16,
            column: "amount",
            value: 33.33m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 17,
            column: "amount",
            value: 150.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 18,
            column: "amount",
            value: 75.25m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 19,
            column: "amount",
            value: 1100.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 20,
            column: "amount",
            value: 1012.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 21,
            column: "amount",
            value: 100.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 22,
            column: "amount",
            value: 300.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 23,
            column: "amount",
            value: 80.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 24,
            column: "amount",
            value: 64.50m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 25,
            column: "amount",
            value: 25.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 26,
            column: "amount",
            value: 25.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 27,
            column: "amount",
            value: 1000.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 28,
            column: "amount",
            value: 2500.10m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 29,
            column: "amount",
            value: 9.97m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 30,
            column: "amount",
            value: 1.23m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 31,
            column: "amount",
            value: 500.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 32,
            column: "amount",
            value: 200.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 33,
            column: "amount",
            value: 19.99m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 34,
            column: "amount",
            value: 19.99m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 35,
            column: "amount",
            value: 19.99m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 36,
            column: "amount",
            value: 19.99m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 37,
            column: "amount",
            value: 0.70m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 38,
            column: "amount",
            value: 0.10m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 39,
            column: "amount",
            value: 500.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 40,
            column: "amount",
            value: 1800.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 41,
            column: "amount",
            value: 250.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 42,
            column: "amount",
            value: 125.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 43,
            column: "amount",
            value: 500.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 44,
            column: "amount",
            value: 460.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 45,
            column: "amount",
            value: 88.88m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 46,
            column: "amount",
            value: 400.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 47,
            column: "amount",
            value: 0.10m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 48,
            column: "amount",
            value: 0.10m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 49,
            column: "amount",
            value: 0.10m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 50,
            column: "amount",
            value: 60.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 51,
            column: "amount",
            value: 10.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 52,
            column: "amount",
            value: 400.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 53,
            column: "amount",
            value: 400.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 54,
            column: "amount",
            value: 200.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 55,
            column: "amount",
            value: 50.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 56,
            column: "amount",
            value: 33.33m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 57,
            column: "amount",
            value: 100.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 58,
            column: "amount",
            value: 1000.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 59,
            column: "amount",
            value: 77.77m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 60,
            column: "amount",
            value: 120.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 61,
            column: "amount",
            value: 120.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 62,
            column: "amount",
            value: 120.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 63,
            column: "amount",
            value: 5000.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 64,
            column: "amount",
            value: 300.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 65,
            column: "amount",
            value: 300.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 66,
            column: "amount",
            value: 50.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 67,
            column: "amount",
            value: 999.99m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 68,
            column: "amount",
            value: 42.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 69,
            column: "amount",
            value: 10000.00m);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 70,
            column: "amount",
            value: 2000.00m);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameIndex(
            name: "ix_transactions_parent_id",
            table: "transactions",
            newName: "IX_transactions_parent_id");

        migrationBuilder.RenameIndex(
            name: "ix_transactions_account_to",
            table: "transactions",
            newName: "IX_transactions_account_to");

        migrationBuilder.RenameIndex(
            name: "ix_transactions_account_from",
            table: "transactions",
            newName: "IX_transactions_account_from");

        migrationBuilder.AlterColumn<double>(
            name: "amount",
            table: "transactions",
            type: "double precision",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "numeric(19,4)",
            oldPrecision: 19,
            oldScale: 4);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 1,
            column: "amount",
            value: 2500.0999999999999);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 2,
            column: "amount",
            value: 0.10000000000000001);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 3,
            column: "amount",
            value: 0.20000000000000001);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 4,
            column: "amount",
            value: 45.670000000000002);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 5,
            column: "amount",
            value: 45.670000000000002);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 6,
            column: "amount",
            value: 1000.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 7,
            column: "amount",
            value: 2500.0999999999999);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 8,
            column: "amount",
            value: 199.99000000000001);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 9,
            column: "amount",
            value: 50.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 10,
            column: "amount",
            value: 20.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 11,
            column: "amount",
            value: 12.34);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 12,
            column: "amount",
            value: 0.29999999999999999);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 13,
            column: "amount",
            value: 49.990000000000002);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 14,
            column: "amount",
            value: 33.329999999999998);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 15,
            column: "amount",
            value: 33.329999999999998);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 16,
            column: "amount",
            value: 33.329999999999998);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 17,
            column: "amount",
            value: 150.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 18,
            column: "amount",
            value: 75.25);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 19,
            column: "amount",
            value: 1100.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 20,
            column: "amount",
            value: 1012.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 21,
            column: "amount",
            value: 100.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 22,
            column: "amount",
            value: 300.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 23,
            column: "amount",
            value: 80.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 24,
            column: "amount",
            value: 64.5);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 25,
            column: "amount",
            value: 25.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 26,
            column: "amount",
            value: 25.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 27,
            column: "amount",
            value: 1000.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 28,
            column: "amount",
            value: 2500.0999999999999);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 29,
            column: "amount",
            value: 9.9700000000000006);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 30,
            column: "amount",
            value: 1.23);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 31,
            column: "amount",
            value: 500.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 32,
            column: "amount",
            value: 200.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 33,
            column: "amount",
            value: 19.989999999999998);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 34,
            column: "amount",
            value: 19.989999999999998);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 35,
            column: "amount",
            value: 19.989999999999998);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 36,
            column: "amount",
            value: 19.989999999999998);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 37,
            column: "amount",
            value: 0.69999999999999996);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 38,
            column: "amount",
            value: 0.10000000000000001);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 39,
            column: "amount",
            value: 500.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 40,
            column: "amount",
            value: 1800.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 41,
            column: "amount",
            value: 250.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 42,
            column: "amount",
            value: 125.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 43,
            column: "amount",
            value: 500.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 44,
            column: "amount",
            value: 460.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 45,
            column: "amount",
            value: 88.879999999999995);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 46,
            column: "amount",
            value: 400.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 47,
            column: "amount",
            value: 0.10000000000000001);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 48,
            column: "amount",
            value: 0.10000000000000001);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 49,
            column: "amount",
            value: 0.10000000000000001);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 50,
            column: "amount",
            value: 60.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 51,
            column: "amount",
            value: 10.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 52,
            column: "amount",
            value: 400.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 53,
            column: "amount",
            value: 400.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 54,
            column: "amount",
            value: 200.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 55,
            column: "amount",
            value: 50.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 56,
            column: "amount",
            value: 33.329999999999998);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 57,
            column: "amount",
            value: 100.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 58,
            column: "amount",
            value: 1000.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 59,
            column: "amount",
            value: 77.769999999999996);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 60,
            column: "amount",
            value: 120.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 61,
            column: "amount",
            value: 120.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 62,
            column: "amount",
            value: 120.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 63,
            column: "amount",
            value: 5000.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 64,
            column: "amount",
            value: 300.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 65,
            column: "amount",
            value: 300.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 66,
            column: "amount",
            value: 50.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 67,
            column: "amount",
            value: 999.99000000000001);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 68,
            column: "amount",
            value: 42.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 69,
            column: "amount",
            value: 10000.0);

        migrationBuilder.UpdateData(
            table: "transactions",
            keyColumn: "id",
            keyValue: 70,
            column: "amount",
            value: 2000.0);
    }
}
