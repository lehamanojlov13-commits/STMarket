using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace STMarket.server.Migrations;

/// <inheritdoc />
public partial class _20261226215511_AddPriceSnapshotIndex : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_PriceSnapshots_ItemId_RecordedAt",
            table: "PriceSnapshots",
            columns: new[] { "ItemId", "RecordedAt" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_PriceSnapshots_ItemId_RecordedAt",
            table: "PriceSnapshots");
    }
}
