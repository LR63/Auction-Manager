using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261218084430_InitializeDatabase : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Auctions",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                SellerId = table.Column<int>(type: "INTEGER", nullable: false),
                AuctionDuration_Duration = table.Column<TimeSpan>(type: "TEXT", nullable: false),
                CurrentBid_AmountInCurrency = table.Column<decimal>(type: "TEXT", nullable: false),
                CurrentBid_Currency = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Auctions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                Password = table.Column<string>(type: "TEXT", nullable: false),
                AuctionId = table.Column<int>(type: "INTEGER", nullable: true),
                Email_Address = table.Column<string>(type: "TEXT", nullable: false),
                Email_Host = table.Column<string>(type: "TEXT", nullable: false),
                Email_User = table.Column<string>(type: "TEXT", nullable: false),
                Money_AmountInCurrency = table.Column<decimal>(type: "TEXT", nullable: false),
                Money_Currency = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
                table.ForeignKey(
                    name: "FK_Users_Auctions_AuctionId",
                    column: x => x.AuctionId,
                    principalTable: "Auctions",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Transactions",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                SenderId = table.Column<int>(type: "INTEGER", nullable: false),
                ReceiverId = table.Column<int>(type: "INTEGER", nullable: false),
                TransactionDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                Amount_AmountInCurrency = table.Column<decimal>(type: "TEXT", nullable: false),
                Amount_Currency = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Transactions", x => x.Id);
                table.ForeignKey(
                    name: "FK_Transactions_Users_ReceiverId",
                    column: x => x.ReceiverId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Transactions_Users_SenderId",
                    column: x => x.SenderId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Auctions_SellerId",
            table: "Auctions",
            column: "SellerId");

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_ReceiverId",
            table: "Transactions",
            column: "ReceiverId");

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_SenderId",
            table: "Transactions",
            column: "SenderId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_AuctionId",
            table: "Users",
            column: "AuctionId");

        migrationBuilder.AddForeignKey(
            name: "FK_Auctions_Users_SellerId",
            table: "Auctions",
            column: "SellerId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Auctions_Users_SellerId",
            table: "Auctions");

        migrationBuilder.DropTable(
            name: "Transactions");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "Auctions");
    }
}