using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.Migrations;

/// <inheritdoc />
public partial class _20261216172844_AddTransactionRequestId : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "request_id",
            table: "transactions",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));







































































        migrationBuilder.CreateIndex(
            name: "ux_transactions_request_id",
            table: "transactions",
            column: "request_id",
            unique: true,
            filter: "request_id <> '00000000-0000-0000-0000-000000000000'");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ux_transactions_request_id",
            table: "transactions");

        migrationBuilder.DropColumn(
            name: "request_id",
            table: "transactions");
    }
}
