using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261229190655_UpdateAuctionMapping : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Users_Auctions_AuctionId",
            table: "Users");

        migrationBuilder.DropIndex(
            name: "IX_Users_AuctionId",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "AuctionId",
            table: "Users");

        migrationBuilder.RenameColumn(
            name: "AuctionDuration_Duration",
            table: "Auctions",
            newName: "Duration_Duration");

        migrationBuilder.AddColumn<DateTime>(
            name: "StartTime",
            table: "Auctions",
            type: "TEXT",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.CreateTable(
            name: "AuctionBidders",
            columns: table => new
            {
                AuctionId = table.Column<int>(type: "INTEGER", nullable: false),
                BiddersId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuctionBidders", x => new { x.AuctionId, x.BiddersId });
                table.ForeignKey(
                    name: "FK_AuctionBidders_Auctions_AuctionId",
                    column: x => x.AuctionId,
                    principalTable: "Auctions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AuctionBidders_Users_BiddersId",
                    column: x => x.BiddersId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AuctionBidders_BiddersId",
            table: "AuctionBidders",
            column: "BiddersId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AuctionBidders");

        migrationBuilder.DropColumn(
            name: "StartTime",
            table: "Auctions");

        migrationBuilder.RenameColumn(
            name: "Duration_Duration",
            table: "Auctions",
            newName: "AuctionDuration_Duration");

        migrationBuilder.AddColumn<int>(
            name: "AuctionId",
            table: "Users",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_AuctionId",
            table: "Users",
            column: "AuctionId");

        migrationBuilder.AddForeignKey(
            name: "FK_Users_Auctions_AuctionId",
            table: "Users",
            column: "AuctionId",
            principalTable: "Auctions",
            principalColumn: "Id");
    }
}
