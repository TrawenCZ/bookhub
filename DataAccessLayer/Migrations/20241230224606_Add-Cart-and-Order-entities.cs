using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddCartandOrderentities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PurchaseItem");

            migrationBuilder.DropTable(
                name: "Purchases");

            migrationBuilder.CreateTable(
                name: "CartItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    BookId = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartItem_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItem_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TotalPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OrderId = table.Column<int>(type: "integer", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    BookId = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CreatedAt", "Deleted", "TotalPrice", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 1 },
                    { 2, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 1 },
                    { 3, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 2 },
                    { 4, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 2 },
                    { 5, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 3 },
                    { 6, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 4 },
                    { 7, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 5 },
                    { 8, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 5 },
                    { 9, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 5 },
                    { 10, new DateTime(2023, 8, 7, 17, 57, 21, 325, DateTimeKind.Utc).AddTicks(6946), false, 754m, new DateTime(2023, 8, 11, 17, 12, 16, 17, DateTimeKind.Utc).AddTicks(4944), 5 },
                    { 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 7 },
                    { 12, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 7 },
                    { 13, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 7 },
                    { 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 9 },
                    { 15, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 9 },
                    { 16, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 9 },
                    { 17, new DateTime(2023, 8, 7, 17, 57, 21, 325, DateTimeKind.Utc).AddTicks(6946), false, 754m, new DateTime(2023, 8, 11, 17, 12, 16, 17, DateTimeKind.Utc).AddTicks(4944), 9 },
                    { 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 11 },
                    { 19, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 11 },
                    { 20, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 11 },
                    { 21, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 12 },
                    { 22, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 12 },
                    { 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 13 },
                    { 24, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 13 },
                    { 25, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 13 },
                    { 26, new DateTime(2023, 8, 7, 17, 57, 21, 325, DateTimeKind.Utc).AddTicks(6946), false, 754m, new DateTime(2023, 8, 11, 17, 12, 16, 17, DateTimeKind.Utc).AddTicks(4944), 13 },
                    { 27, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 14 },
                    { 28, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 14 },
                    { 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 15 },
                    { 30, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 15 },
                    { 31, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 15 },
                    { 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 19 },
                    { 33, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 19 },
                    { 34, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 19 },
                    { 35, new DateTime(2023, 8, 7, 17, 57, 21, 325, DateTimeKind.Utc).AddTicks(6946), false, 754m, new DateTime(2023, 8, 11, 17, 12, 16, 17, DateTimeKind.Utc).AddTicks(4944), 19 },
                    { 36, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 20 },
                    { 37, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 21 },
                    { 38, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 21 },
                    { 39, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 21 },
                    { 40, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 22 },
                    { 41, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 22 },
                    { 42, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 24 },
                    { 43, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 24 },
                    { 44, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 25 },
                    { 45, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 26 },
                    { 46, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 26 },
                    { 47, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 27 },
                    { 48, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 27 },
                    { 49, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 27 },
                    { 50, new DateTime(2023, 8, 7, 17, 57, 21, 325, DateTimeKind.Utc).AddTicks(6946), false, 754m, new DateTime(2023, 8, 11, 17, 12, 16, 17, DateTimeKind.Utc).AddTicks(4944), 27 },
                    { 51, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 28 },
                    { 52, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 28 },
                    { 53, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 28 },
                    { 54, new DateTime(2023, 8, 7, 17, 57, 21, 325, DateTimeKind.Utc).AddTicks(6946), false, 754m, new DateTime(2023, 8, 11, 17, 12, 16, 17, DateTimeKind.Utc).AddTicks(4944), 28 },
                    { 55, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 29 },
                    { 56, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 29 },
                    { 57, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 29 },
                    { 58, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 30 },
                    { 59, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 30 }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "Id", "BookId", "CreatedAt", "Deleted", "OrderId", "Price", "Quantity", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 6, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 1, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 2, 7, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 1, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 3, 8, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 1, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 4, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 2, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 5, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 2, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 6, 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 2, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 7, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 8, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 9, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 10, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 11, 31, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 12, 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 13, 10, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 14, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 15, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 16, 13, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 17, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 18, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 19, 10, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 20, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 21, 33, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 22, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 23, 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 10, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 24, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 10, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 25, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 11, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 26, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 11, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 27, 19, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 11, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 28, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 12, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 29, 35, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 12, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 30, 36, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 12, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 31, 4, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 13, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 32, 5, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 13, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 33, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 14, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 34, 13, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 14, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 35, 28, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 15, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 36, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 15, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 37, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 16, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 38, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 17, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 39, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 18, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 40, 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 18, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 41, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 18, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 42, 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 19, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 43, 2, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 19, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 44, 3, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 19, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 45, 4, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 19, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 46, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 20, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 47, 22, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 21, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 48, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 21, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 49, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 21, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 50, 25, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 21, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 51, 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 22, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 52, 33, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 22, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 53, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 22, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 54, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 23, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 55, 35, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 23, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 56, 36, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 23, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 57, 20, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 24, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 58, 21, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 24, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 59, 22, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 24, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 60, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 24, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 61, 7, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 25, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 62, 8, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 25, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 63, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 26, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 64, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 26, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 65, 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 26, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 66, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 26, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 67, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 27, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 68, 19, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 27, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 69, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 28, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 70, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 28, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 71, 37, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 29, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 72, 38, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 29, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 73, 39, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 29, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 74, 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 30, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 75, 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 31, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 76, 8, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 32, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 77, 70, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 33, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 78, 71, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 33, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 79, 72, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 33, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 80, 73, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 33, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 81, 48, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 34, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 82, 49, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 34, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 83, 50, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 34, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 84, 71, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 35, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 85, 72, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 35, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 86, 73, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 35, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 87, 22, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 36, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 88, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 36, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 89, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 36, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 90, 21, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 37, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 91, 22, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 37, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 92, 77, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 38, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 93, 78, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 38, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 94, 79, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 38, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 95, 80, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 38, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 96, 40, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 39, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 97, 41, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 39, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 98, 42, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 39, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 99, 43, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 39, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 100, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 40, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 101, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 40, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 102, 31, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 40, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 103, 13, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 41, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 104, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 41, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 105, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 42, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 106, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 42, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 107, 31, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 42, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 108, 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 42, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 109, 28, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 43, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 110, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 43, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 111, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 43, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 112, 46, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 44, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 113, 47, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 44, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 114, 48, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 44, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 115, 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 45, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 116, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 45, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 117, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 45, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 118, 27, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 46, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 119, 28, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 46, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 120, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 46, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 121, 62, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 47, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 122, 63, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 47, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 123, 64, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 47, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 124, 65, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 47, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 125, 66, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 48, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 126, 67, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 48, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 127, 68, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 48, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 128, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 49, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 129, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 49, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 130, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 50, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 131, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 51, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 132, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 51, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 133, 49, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 52, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 134, 50, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 52, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 135, 35, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 53, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 136, 81, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 54, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 137, 82, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 54, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 138, 83, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 54, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 139, 74, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 55, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 140, 75, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 55, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 141, 76, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 55, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 142, 77, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 55, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 143, 13, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 56, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 144, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 56, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 145, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 56, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 146, 53, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 57, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 147, 79, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 58, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 148, 80, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 58, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 149, 81, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 58, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 150, 9, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 59, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 151, 10, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 59, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 152, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 59, 123m, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartItem_BookId",
                table: "CartItem",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItem_UserId",
                table: "CartItem",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItem");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.CreateTable(
                name: "Purchases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Purchases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Purchases_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BookId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    PurchaseId = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseItem_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseItem_Purchases_PurchaseId",
                        column: x => x.PurchaseId,
                        principalTable: "Purchases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Purchases",
                columns: new[] { "Id", "CreatedAt", "Deleted", "TotalPrice", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 1 },
                    { 2, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 1 },
                    { 3, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 2 },
                    { 4, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 2 },
                    { 5, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 3 },
                    { 6, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 4 },
                    { 7, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 5 },
                    { 8, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 5 },
                    { 9, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 5 },
                    { 10, new DateTime(2023, 8, 7, 17, 57, 21, 325, DateTimeKind.Utc).AddTicks(6946), false, 754m, new DateTime(2023, 8, 11, 17, 12, 16, 17, DateTimeKind.Utc).AddTicks(4944), 5 },
                    { 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 7 },
                    { 12, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 7 },
                    { 13, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 7 },
                    { 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 9 },
                    { 15, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 9 },
                    { 16, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 9 },
                    { 17, new DateTime(2023, 8, 7, 17, 57, 21, 325, DateTimeKind.Utc).AddTicks(6946), false, 754m, new DateTime(2023, 8, 11, 17, 12, 16, 17, DateTimeKind.Utc).AddTicks(4944), 9 },
                    { 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 11 },
                    { 19, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 11 },
                    { 20, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 11 },
                    { 21, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 12 },
                    { 22, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 12 },
                    { 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 13 },
                    { 24, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 13 },
                    { 25, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 13 },
                    { 26, new DateTime(2023, 8, 7, 17, 57, 21, 325, DateTimeKind.Utc).AddTicks(6946), false, 754m, new DateTime(2023, 8, 11, 17, 12, 16, 17, DateTimeKind.Utc).AddTicks(4944), 13 },
                    { 27, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 14 },
                    { 28, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 14 },
                    { 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 15 },
                    { 30, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 15 },
                    { 31, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 15 },
                    { 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 19 },
                    { 33, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 19 },
                    { 34, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 19 },
                    { 35, new DateTime(2023, 8, 7, 17, 57, 21, 325, DateTimeKind.Utc).AddTicks(6946), false, 754m, new DateTime(2023, 8, 11, 17, 12, 16, 17, DateTimeKind.Utc).AddTicks(4944), 19 },
                    { 36, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 20 },
                    { 37, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 21 },
                    { 38, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 21 },
                    { 39, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 21 },
                    { 40, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 22 },
                    { 41, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 22 },
                    { 42, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 24 },
                    { 43, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 24 },
                    { 44, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 25 },
                    { 45, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 26 },
                    { 46, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 26 },
                    { 47, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 27 },
                    { 48, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 27 },
                    { 49, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 27 },
                    { 50, new DateTime(2023, 8, 7, 17, 57, 21, 325, DateTimeKind.Utc).AddTicks(6946), false, 754m, new DateTime(2023, 8, 11, 17, 12, 16, 17, DateTimeKind.Utc).AddTicks(4944), 27 },
                    { 51, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 28 },
                    { 52, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 28 },
                    { 53, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 28 },
                    { 54, new DateTime(2023, 8, 7, 17, 57, 21, 325, DateTimeKind.Utc).AddTicks(6946), false, 754m, new DateTime(2023, 8, 11, 17, 12, 16, 17, DateTimeKind.Utc).AddTicks(4944), 28 },
                    { 55, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 29 },
                    { 56, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 29 },
                    { 57, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 499m, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 29 },
                    { 58, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 156m, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 30 },
                    { 59, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 1912m, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 30 }
                });

            migrationBuilder.InsertData(
                table: "PurchaseItem",
                columns: new[] { "Id", "BookId", "CreatedAt", "Deleted", "Price", "PurchaseId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 6, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 1, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 2, 7, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 1, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 3, 8, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 1, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 4, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 2, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 5, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 2, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 6, 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 2, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 7, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 3, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 8, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 3, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 9, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 4, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 10, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 4, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 11, 31, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 4, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 12, 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 4, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 13, 10, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 5, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 14, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 5, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 15, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 5, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 16, 13, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 5, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 17, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 6, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 18, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 7, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 19, 10, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 8, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 20, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 8, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 21, 33, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 9, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 22, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 9, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 23, 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 10, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 24, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 10, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 25, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 11, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 26, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 11, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 27, 19, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 11, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 28, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 12, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 29, 35, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 12, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 30, 36, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 12, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 31, 4, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 13, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 32, 5, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 13, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 33, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 14, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 34, 13, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 14, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 35, 28, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 15, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 36, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 15, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 37, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 16, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 38, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 17, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 39, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 18, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 40, 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 18, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 41, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 18, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 42, 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 19, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 43, 2, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 19, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 44, 3, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 19, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 45, 4, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 19, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 46, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 20, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 47, 22, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 21, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 48, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 21, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 49, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 21, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 50, 25, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 21, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 51, 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 22, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 52, 33, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 22, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 53, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 22, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 54, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 23, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 55, 35, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 23, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 56, 36, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 23, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 57, 20, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 24, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 58, 21, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 24, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 59, 22, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 24, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 60, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 24, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 61, 7, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 25, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 62, 8, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 25, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 63, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 26, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 64, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 26, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 65, 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 26, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 66, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 26, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 67, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 27, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 68, 19, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 27, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 69, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 28, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 70, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 28, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 71, 37, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 29, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 72, 38, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 29, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 73, 39, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 29, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 74, 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 30, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 75, 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 31, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 76, 8, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 32, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 77, 70, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 33, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 78, 71, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 33, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 79, 72, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 33, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 80, 73, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 33, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 81, 48, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 34, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 82, 49, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 34, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 83, 50, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 34, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 84, 71, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 35, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 85, 72, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 35, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 86, 73, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 35, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 87, 22, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 36, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 88, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 36, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 89, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 36, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 90, 21, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 37, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 91, 22, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 37, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 92, 77, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 38, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 93, 78, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 38, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 94, 79, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 38, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 95, 80, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 38, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 96, 40, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 39, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 97, 41, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 39, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 98, 42, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 39, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 99, 43, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 39, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 100, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 40, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 101, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 40, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 102, 31, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 40, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 103, 13, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 41, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 104, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 41, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 105, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 42, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 106, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 42, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 107, 31, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 42, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 108, 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 42, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 109, 28, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 43, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 110, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 43, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 111, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 43, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 112, 46, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 44, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 113, 47, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 44, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 114, 48, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 44, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 115, 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 45, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 116, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 45, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 117, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 45, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 118, 27, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 46, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 119, 28, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 46, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 120, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 46, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 121, 62, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 47, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 122, 63, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 47, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 123, 64, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 47, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 124, 65, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 47, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 125, 66, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 48, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 126, 67, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 48, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 127, 68, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 48, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 128, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 49, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 129, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 49, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 130, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 50, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 131, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 51, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 132, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 51, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 133, 49, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 52, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 134, 50, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 52, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 135, 35, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 53, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 136, 81, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 54, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 137, 82, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 54, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 138, 83, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 54, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 139, 74, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 55, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 140, 75, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 55, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 141, 76, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 55, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 142, 77, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 55, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 143, 13, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 56, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 144, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 56, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 145, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 56, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 146, 53, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 57, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 147, 79, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 58, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 148, 80, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 58, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 149, 81, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 58, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 150, 9, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 59, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 151, 10, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 59, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 152, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 123m, 59, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseItem_BookId",
                table: "PurchaseItem",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseItem_PurchaseId",
                table: "PurchaseItem",
                column: "PurchaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_UserId",
                table: "Purchases",
                column: "UserId");
        }
    }
}
