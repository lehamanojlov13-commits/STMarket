using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace STMarket.server.Migrations;

/// <inheritdoc />
public partial class _20261226220938_AddAuctionLotDetails : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "LotEndTime",
            table: "PriceSnapshots",
            type: "timestamp with time zone",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<DateTime>(
            name: "LotStartTime",
            table: "PriceSnapshots",
            type: "timestamp with time zone",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<decimal>(
            name: "StartPrice",
            table: "PriceSnapshots",
            type: "numeric",
            nullable: false,
            defaultValue: 0m);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "LotEndTime",
            table: "PriceSnapshots");

        migrationBuilder.DropColumn(
            name: "LotStartTime",
            table: "PriceSnapshots");

        migrationBuilder.DropColumn(
            name: "StartPrice",
            table: "PriceSnapshots");
    }
}
