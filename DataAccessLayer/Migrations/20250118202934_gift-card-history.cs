using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class giftcardhistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRedeemed",
                table: "GiftCardCodes");

            migrationBuilder.AddColumn<int>(
                name: "RedeemedAtOrderId",
                table: "GiftCardCodes",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GiftCardCodeUser",
                columns: table => new
                {
                    AppliedById = table.Column<int>(type: "integer", nullable: false),
                    AppliedGiftCardCodesId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiftCardCodeUser", x => new { x.AppliedById, x.AppliedGiftCardCodesId });
                    table.ForeignKey(
                        name: "FK_GiftCardCodeUser_GiftCardCodes_AppliedGiftCardCodesId",
                        column: x => x.AppliedGiftCardCodesId,
                        principalTable: "GiftCardCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_GiftCardCodeUser_Users_AppliedById",
                        column: x => x.AppliedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_BookId",
                table: "OrderItems",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_GiftCardCodes_RedeemedAtOrderId",
                table: "GiftCardCodes",
                column: "RedeemedAtOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_GiftCardCodeUser_AppliedGiftCardCodesId",
                table: "GiftCardCodeUser",
                column: "AppliedGiftCardCodesId");

            migrationBuilder.AddForeignKey(
                name: "FK_GiftCardCodes_Orders_RedeemedAtOrderId",
                table: "GiftCardCodes",
                column: "RedeemedAtOrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Books_BookId",
                table: "OrderItems",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GiftCardCodes_Orders_RedeemedAtOrderId",
                table: "GiftCardCodes");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Books_BookId",
                table: "OrderItems");

            migrationBuilder.DropTable(
                name: "GiftCardCodeUser");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_BookId",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_GiftCardCodes_RedeemedAtOrderId",
                table: "GiftCardCodes");

            migrationBuilder.DropColumn(
                name: "RedeemedAtOrderId",
                table: "GiftCardCodes");

            migrationBuilder.AddColumn<bool>(
                name: "IsRedeemed",
                table: "GiftCardCodes",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
