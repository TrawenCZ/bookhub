using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "text", nullable: false),
                    EntityName = table.Column<string>(type: "text", nullable: false),
                    Action = table.Column<string>(type: "text", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Changes = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GiftCards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<decimal>(type: "numeric", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ValidUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiftCards", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GiftCardCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "text", nullable: false),
                    IsRedeemed = table.Column<bool>(type: "boolean", nullable: false),
                    GiftCardId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiftCardCodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GiftCardCodes_GiftCards_GiftCardId",
                        column: x => x.GiftCardId,
                        principalTable: "GiftCards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Discriminator = table.Column<string>(type: "character varying(21)", maxLength: 21, nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: true),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ProfilePhotoId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Authorship",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AuthorId = table.Column<int>(type: "integer", nullable: false),
                    BookId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authorship", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Authorship_Authors_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Isbn = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    PublisherId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GenreAssignment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GenreId = table.Column<int>(type: "integer", nullable: false),
                    BookId = table.Column<int>(type: "integer", nullable: false),
                    IsPrimary = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GenreAssignment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GenreAssignment_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GenreAssignment_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Images",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FilePath = table.Column<string>(type: "text", nullable: false),
                    Alt = table.Column<string>(type: "text", nullable: true),
                    BookId = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Images", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Images_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Publishers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ProfilePhotoId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publishers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Publishers_Images_ProfilePhotoId",
                        column: x => x.ProfilePhotoId,
                        principalTable: "Images",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<int>(type: "integer", nullable: false),
                    ProfilePhotoId = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Images_ProfilePhotoId",
                        column: x => x.ProfilePhotoId,
                        principalTable: "Images",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Purchases",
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
                    table.PrimaryKey("PK_Purchases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Purchases_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Ratings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StarRating = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    BookId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ratings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ratings_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Ratings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "WishlistItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BookId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WishlistItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WishlistItem_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WishlistItem_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    PurchaseId = table.Column<int>(type: "integer", nullable: false),
                    BookId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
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
                table: "Genres",
                columns: new[] { "Id", "CreatedAt", "Deleted", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Books", new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 2, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, "Shoes", new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014) },
                    { 3, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, "Games", new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860) },
                    { 4, new DateTime(2023, 8, 7, 17, 57, 21, 325, DateTimeKind.Utc).AddTicks(6946), false, "Computers", new DateTime(2023, 8, 11, 17, 12, 16, 17, DateTimeKind.Utc).AddTicks(4944) },
                    { 5, new DateTime(2022, 1, 31, 1, 15, 2, 290, DateTimeKind.Utc).AddTicks(6488), false, "Movies", new DateTime(2022, 1, 31, 22, 50, 9, 18, DateTimeKind.Utc).AddTicks(7470) },
                    { 6, new DateTime(2022, 9, 25, 14, 28, 49, 206, DateTimeKind.Utc).AddTicks(7517), false, "Shoes", new DateTime(2022, 9, 28, 0, 23, 41, 898, DateTimeKind.Utc).AddTicks(4640) },
                    { 7, new DateTime(2022, 9, 4, 20, 12, 31, 350, DateTimeKind.Utc).AddTicks(3071), false, "Jewelery", new DateTime(2022, 9, 10, 1, 26, 19, 710, DateTimeKind.Utc).AddTicks(8332) },
                    { 8, new DateTime(2021, 8, 8, 3, 14, 11, 770, DateTimeKind.Utc).AddTicks(7223), false, "Kids", new DateTime(2021, 8, 13, 15, 35, 24, 910, DateTimeKind.Utc).AddTicks(2466) },
                    { 9, new DateTime(2021, 3, 11, 17, 30, 56, 663, DateTimeKind.Utc).AddTicks(6796), false, "Kids", new DateTime(2021, 3, 17, 19, 27, 16, 787, DateTimeKind.Utc).AddTicks(6006) },
                    { 10, new DateTime(2021, 1, 21, 10, 43, 45, 147, DateTimeKind.Utc).AddTicks(5842), false, "Kids", new DateTime(2021, 1, 24, 18, 33, 36, 770, DateTimeKind.Utc).AddTicks(6250) },
                    { 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Books", new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 12, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, "Shoes", new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014) },
                    { 13, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, "Games", new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860) },
                    { 14, new DateTime(2023, 8, 7, 17, 57, 21, 325, DateTimeKind.Utc).AddTicks(6946), false, "Computers", new DateTime(2023, 8, 11, 17, 12, 16, 17, DateTimeKind.Utc).AddTicks(4944) },
                    { 15, new DateTime(2022, 1, 31, 1, 15, 2, 290, DateTimeKind.Utc).AddTicks(6488), false, "Movies", new DateTime(2022, 1, 31, 22, 50, 9, 18, DateTimeKind.Utc).AddTicks(7470) },
                    { 16, new DateTime(2022, 9, 25, 14, 28, 49, 206, DateTimeKind.Utc).AddTicks(7517), false, "Shoes", new DateTime(2022, 9, 28, 0, 23, 41, 898, DateTimeKind.Utc).AddTicks(4640) },
                    { 17, new DateTime(2022, 9, 4, 20, 12, 31, 350, DateTimeKind.Utc).AddTicks(3071), false, "Jewelery", new DateTime(2022, 9, 10, 1, 26, 19, 710, DateTimeKind.Utc).AddTicks(8332) },
                    { 18, new DateTime(2021, 8, 8, 3, 14, 11, 770, DateTimeKind.Utc).AddTicks(7223), false, "Kids", new DateTime(2021, 8, 13, 15, 35, 24, 910, DateTimeKind.Utc).AddTicks(2466) },
                    { 19, new DateTime(2021, 3, 11, 17, 30, 56, 663, DateTimeKind.Utc).AddTicks(6796), false, "Kids", new DateTime(2021, 3, 17, 19, 27, 16, 787, DateTimeKind.Utc).AddTicks(6006) },
                    { 20, new DateTime(2021, 1, 21, 10, 43, 45, 147, DateTimeKind.Utc).AddTicks(5842), false, "Kids", new DateTime(2021, 1, 24, 18, 33, 36, 770, DateTimeKind.Utc).AddTicks(6250) }
                });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "Alt", "BookId", "CreatedAt", "Deleted", "FilePath", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Refined Chicken", null, new DateTime(2023, 4, 22, 4, 57, 17, 27, DateTimeKind.Utc).AddTicks(6609), false, "/lib/unbranded_rubber_fish_hack_intelligent_metal_mouse.eps", new DateTime(2023, 4, 26, 13, 21, 24, 821, DateTimeKind.Utc).AddTicks(8472) },
                    { 2, "Tasty Hat", null, new DateTime(2022, 5, 8, 3, 6, 1, 517, DateTimeKind.Utc).AddTicks(3764), false, "/tmp/magenta_personal_loan_account_capability.dp", new DateTime(2022, 5, 12, 7, 57, 26, 373, DateTimeKind.Utc).AddTicks(185) },
                    { 3, "Tasty Shirt", null, new DateTime(2020, 12, 15, 3, 0, 47, 699, DateTimeKind.Utc).AddTicks(2434), false, "/home/user/payment_blockchains.fpx", new DateTime(2020, 12, 16, 6, 3, 2, 406, DateTimeKind.Utc).AddTicks(5042) },
                    { 4, "Rustic Salad", null, new DateTime(2020, 3, 18, 21, 36, 39, 164, DateTimeKind.Utc).AddTicks(885), false, "/opt/lib/concrete_backing_up_movies.tar", new DateTime(2020, 3, 21, 14, 3, 12, 722, DateTimeKind.Utc).AddTicks(3068) },
                    { 5, "Licensed Chicken", null, new DateTime(2023, 10, 6, 16, 1, 55, 976, DateTimeKind.Utc).AddTicks(4112), false, "/usr/include/deposit_handmade_architectures.cer", new DateTime(2023, 10, 11, 4, 23, 33, 345, DateTimeKind.Utc).AddTicks(3354) },
                    { 6, "Practical Car", null, new DateTime(2023, 12, 11, 9, 31, 23, 933, DateTimeKind.Utc).AddTicks(684), false, "/boot/forges_small_metal_chips_backing_up.iota", new DateTime(2023, 12, 17, 3, 51, 30, 93, DateTimeKind.Utc).AddTicks(3241) },
                    { 7, "Rustic Bacon", null, new DateTime(2020, 8, 15, 6, 20, 21, 879, DateTimeKind.Utc).AddTicks(5227), false, "/media/polarised_gorgeous_wooden_soap.opf", new DateTime(2020, 8, 19, 18, 10, 48, 374, DateTimeKind.Utc).AddTicks(1842) },
                    { 8, "Tasty Computer", null, new DateTime(2020, 4, 29, 11, 11, 58, 364, DateTimeKind.Utc).AddTicks(3514), false, "/media/handmade_fresh_chair.pdb", new DateTime(2020, 5, 2, 22, 35, 51, 185, DateTimeKind.Utc).AddTicks(2584) },
                    { 9, "Awesome Bacon", null, new DateTime(2021, 3, 28, 18, 55, 23, 457, DateTimeKind.Utc).AddTicks(1), false, "/rescue/withdrawal_lavender.sldm", new DateTime(2021, 3, 29, 6, 5, 22, 326, DateTimeKind.Utc).AddTicks(1235) },
                    { 10, "Generic Mouse", null, new DateTime(2021, 5, 5, 0, 45, 37, 138, DateTimeKind.Utc).AddTicks(416), false, "/bin/enterprise_wide.esa", new DateTime(2021, 5, 7, 15, 19, 39, 593, DateTimeKind.Utc).AddTicks(2251) },
                    { 11, "Rustic Fish", null, new DateTime(2021, 9, 14, 12, 23, 54, 653, DateTimeKind.Utc).AddTicks(5950), false, "/var/spool/circuit_object_based.xenc", new DateTime(2021, 9, 19, 15, 44, 58, 497, DateTimeKind.Utc).AddTicks(5200) },
                    { 12, "Intelligent Gloves", null, new DateTime(2020, 9, 16, 14, 38, 8, 875, DateTimeKind.Utc).AddTicks(2110), false, "/usr/include/way.jar", new DateTime(2020, 9, 18, 14, 27, 59, 277, DateTimeKind.Utc).AddTicks(9942) },
                    { 13, "Small Table", null, new DateTime(2021, 8, 17, 3, 53, 47, 504, DateTimeKind.Utc).AddTicks(6086), false, "/etc/namedb/montenegro.obd", new DateTime(2021, 8, 22, 8, 51, 13, 179, DateTimeKind.Utc).AddTicks(1749) },
                    { 14, "Incredible Soap", null, new DateTime(2023, 5, 12, 20, 58, 8, 464, DateTimeKind.Utc).AddTicks(6916), false, "/private/wooden_view_executive.cdf", new DateTime(2023, 5, 17, 11, 36, 38, 796, DateTimeKind.Utc).AddTicks(5555) },
                    { 15, "Handcrafted Hat", null, new DateTime(2020, 6, 29, 14, 59, 48, 186, DateTimeKind.Utc).AddTicks(3696), false, "/usr/X11R6/creative_granite.sv4cpio", new DateTime(2020, 7, 4, 23, 0, 54, 417, DateTimeKind.Utc).AddTicks(8216) },
                    { 16, "Licensed Computer", null, new DateTime(2021, 2, 25, 0, 49, 49, 420, DateTimeKind.Utc).AddTicks(5599), false, "/home/user/dir/gold_sports_&_games_costa_rica.dwf", new DateTime(2021, 2, 28, 6, 56, 11, 543, DateTimeKind.Utc).AddTicks(8646) },
                    { 17, "Tasty Ball", null, new DateTime(2021, 11, 8, 2, 56, 30, 2, DateTimeKind.Utc).AddTicks(1096), false, "/var/investment_account_hawaii_liaison.fti", new DateTime(2021, 11, 11, 14, 15, 52, 727, DateTimeKind.Utc).AddTicks(2777) },
                    { 18, "Gorgeous Bacon", null, new DateTime(2023, 8, 31, 13, 10, 2, 985, DateTimeKind.Utc).AddTicks(2715), false, "/home/user/dir/niue_squares.fxpl", new DateTime(2023, 9, 1, 16, 48, 49, 573, DateTimeKind.Utc).AddTicks(1409) },
                    { 19, "Small Pizza", null, new DateTime(2023, 9, 27, 4, 5, 28, 307, DateTimeKind.Utc).AddTicks(2048), false, "/root/bluetooth_benchmark_tasty_rubber_chips.vst", new DateTime(2023, 9, 30, 12, 53, 56, 985, DateTimeKind.Utc).AddTicks(4815) },
                    { 20, "Practical Tuna", null, new DateTime(2020, 5, 7, 17, 47, 37, 114, DateTimeKind.Utc).AddTicks(5803), false, "/media/virtual_future.dxp", new DateTime(2020, 5, 13, 8, 26, 41, 240, DateTimeKind.Utc).AddTicks(5477) },
                    { 21, "Fantastic Bacon", null, new DateTime(2020, 8, 5, 17, 27, 13, 164, DateTimeKind.Utc).AddTicks(1877), false, "/usr/bin/frozen.ufd", new DateTime(2020, 8, 8, 4, 13, 0, 31, DateTimeKind.Utc).AddTicks(71) },
                    { 22, "Generic Fish", null, new DateTime(2022, 7, 18, 22, 40, 34, 600, DateTimeKind.Utc).AddTicks(6192), false, "/root/buckinghamshire_exe.uvvd", new DateTime(2022, 7, 19, 2, 59, 31, 288, DateTimeKind.Utc).AddTicks(5534) },
                    { 23, "Handmade Mouse", null, new DateTime(2021, 4, 25, 10, 37, 44, 108, DateTimeKind.Utc).AddTicks(7055), false, "/usr/ports/personal_loan_account.cdx", new DateTime(2021, 5, 1, 9, 22, 17, 787, DateTimeKind.Utc).AddTicks(9718) },
                    { 24, "Gorgeous Pizza", null, new DateTime(2022, 9, 7, 20, 8, 50, 961, DateTimeKind.Utc).AddTicks(5205), false, "/System/fords_connecting_berkshire.flv", new DateTime(2022, 9, 8, 12, 48, 15, 890, DateTimeKind.Utc).AddTicks(5703) },
                    { 25, "Tasty Keyboard", null, new DateTime(2021, 4, 26, 10, 49, 10, 522, DateTimeKind.Utc).AddTicks(3232), false, "/boot/unbranded_clothing.xyz", new DateTime(2021, 4, 29, 19, 57, 56, 984, DateTimeKind.Utc).AddTicks(1782) },
                    { 26, "Awesome Chair", null, new DateTime(2021, 3, 6, 10, 54, 0, 890, DateTimeKind.Utc).AddTicks(5734), false, "/Library/assimilated.emz", new DateTime(2021, 3, 7, 4, 46, 29, 860, DateTimeKind.Utc).AddTicks(2194) },
                    { 27, "Unbranded Fish", null, new DateTime(2022, 3, 1, 5, 21, 10, 213, DateTimeKind.Utc).AddTicks(6114), false, "/opt/transmitter_inlet.midi", new DateTime(2022, 3, 3, 6, 6, 32, 577, DateTimeKind.Utc).AddTicks(4825) },
                    { 28, "Awesome Computer", null, new DateTime(2023, 4, 4, 18, 46, 33, 55, DateTimeKind.Utc).AddTicks(2097), false, "/sbin/handcrafted_checking_account.xwd", new DateTime(2023, 4, 7, 19, 59, 47, 593, DateTimeKind.Utc).AddTicks(7976) },
                    { 29, "Incredible Car", null, new DateTime(2023, 6, 4, 3, 41, 58, 193, DateTimeKind.Utc).AddTicks(1066), false, "/proc/olive_invoice.stl", new DateTime(2023, 6, 8, 0, 4, 15, 461, DateTimeKind.Utc).AddTicks(7004) },
                    { 30, "Generic Tuna", null, new DateTime(2022, 1, 10, 19, 31, 49, 794, DateTimeKind.Utc).AddTicks(9311), false, "/etc/periodic/venezuela_tasty_concrete_computer_facilitator.fm", new DateTime(2022, 1, 16, 15, 22, 4, 988, DateTimeKind.Utc).AddTicks(2122) },
                    { 31, "Licensed Bacon", null, new DateTime(2022, 7, 2, 14, 0, 5, 118, DateTimeKind.Utc).AddTicks(9791), false, "/opt/scsi_plastic.uvh", new DateTime(2022, 7, 4, 13, 57, 57, 265, DateTimeKind.Utc).AddTicks(8805) },
                    { 32, "Generic Gloves", null, new DateTime(2023, 5, 8, 5, 54, 11, 289, DateTimeKind.Utc).AddTicks(2479), false, "/private/tmp/navigating_florida.cii", new DateTime(2023, 5, 10, 22, 41, 33, 84, DateTimeKind.Utc).AddTicks(4702) },
                    { 33, "Sleek Shirt", null, new DateTime(2023, 3, 3, 7, 53, 37, 150, DateTimeKind.Utc).AddTicks(5643), false, "/opt/cotton.mime", new DateTime(2023, 3, 5, 13, 26, 51, 845, DateTimeKind.Utc).AddTicks(1388) },
                    { 34, "Incredible Soap", null, new DateTime(2022, 10, 18, 19, 1, 24, 775, DateTimeKind.Utc).AddTicks(7807), false, "/usr/local/bin/ivory_synergized_executive.webp", new DateTime(2022, 10, 25, 14, 23, 23, 912, DateTimeKind.Utc).AddTicks(4387) },
                    { 35, "Sleek Hat", null, new DateTime(2020, 2, 28, 12, 23, 17, 378, DateTimeKind.Utc).AddTicks(1182), false, "/etc/namedb/accounts_one_to_one_planner.so", new DateTime(2020, 3, 5, 8, 8, 1, 236, DateTimeKind.Utc).AddTicks(2017) },
                    { 36, "Gorgeous Computer", null, new DateTime(2020, 12, 30, 14, 55, 48, 685, DateTimeKind.Utc).AddTicks(2747), false, "/tmp/gorgeous_soft_gloves_input.dwf", new DateTime(2020, 12, 31, 20, 55, 27, 982, DateTimeKind.Utc).AddTicks(8825) },
                    { 37, "Rustic Hat", null, new DateTime(2023, 9, 2, 22, 5, 13, 545, DateTimeKind.Utc).AddTicks(7379), false, "/opt/lib/somalia_usb.tsv", new DateTime(2023, 9, 5, 14, 12, 29, 455, DateTimeKind.Utc).AddTicks(2761) },
                    { 38, "Unbranded Tuna", null, new DateTime(2020, 9, 1, 17, 8, 12, 990, DateTimeKind.Utc).AddTicks(5285), false, "/opt/sbin/north_carolina.html", new DateTime(2020, 9, 7, 0, 57, 52, 811, DateTimeKind.Utc).AddTicks(9837) },
                    { 39, "Rustic Pizza", null, new DateTime(2020, 6, 2, 15, 21, 43, 878, DateTimeKind.Utc).AddTicks(9321), false, "/var/tmp/soft.aab", new DateTime(2020, 6, 8, 16, 19, 36, 629, DateTimeKind.Utc).AddTicks(2786) },
                    { 40, "Ergonomic Hat", null, new DateTime(2020, 7, 23, 0, 37, 21, 924, DateTimeKind.Utc).AddTicks(3525), false, "/root/granite_borders.ccxml", new DateTime(2020, 7, 24, 9, 44, 59, 189, DateTimeKind.Utc).AddTicks(6003) },
                    { 41, "Gorgeous Soap", null, new DateTime(2020, 6, 1, 20, 0, 10, 118, DateTimeKind.Utc).AddTicks(9621), false, "/System/forest_wisconsin.ggb", new DateTime(2020, 6, 3, 16, 26, 0, 382, DateTimeKind.Utc).AddTicks(2164) },
                    { 42, "Awesome Pants", null, new DateTime(2021, 5, 26, 11, 7, 2, 477, DateTimeKind.Utc).AddTicks(8853), false, "/etc/defaults/rss_public_key_face_to_face.fg5", new DateTime(2021, 6, 1, 23, 3, 43, 235, DateTimeKind.Utc).AddTicks(9766) },
                    { 43, "Gorgeous Car", null, new DateTime(2020, 11, 8, 19, 59, 12, 764, DateTimeKind.Utc).AddTicks(8575), false, "/opt/bin/intelligent_soft_bacon_assurance.m1v", new DateTime(2020, 11, 9, 23, 21, 30, 270, DateTimeKind.Utc).AddTicks(9056) },
                    { 44, "Intelligent Towels", null, new DateTime(2020, 10, 29, 18, 11, 49, 968, DateTimeKind.Utc).AddTicks(967), false, "/usr/X11R6/plastic.sbml", new DateTime(2020, 11, 5, 8, 54, 55, 528, DateTimeKind.Utc).AddTicks(796) },
                    { 45, "Ergonomic Fish", null, new DateTime(2021, 1, 18, 3, 59, 50, 509, DateTimeKind.Utc).AddTicks(9221), false, "/root/intelligent.woff2", new DateTime(2021, 1, 19, 19, 7, 21, 59, DateTimeKind.Utc).AddTicks(7869) },
                    { 46, "Rustic Table", null, new DateTime(2021, 5, 29, 0, 39, 39, 178, DateTimeKind.Utc).AddTicks(2450), false, "/Library/system_worthy_interactions_practical_soft_chicken.mlp", new DateTime(2021, 6, 2, 23, 2, 50, 519, DateTimeKind.Utc).AddTicks(7065) },
                    { 47, "Ergonomic Cheese", null, new DateTime(2020, 11, 2, 6, 52, 14, 987, DateTimeKind.Utc).AddTicks(5133), false, "/lost+found/outdoors_dam_managed.srx", new DateTime(2020, 11, 7, 0, 38, 8, 159, DateTimeKind.Utc).AddTicks(645) },
                    { 48, "Incredible Tuna", null, new DateTime(2023, 7, 11, 7, 8, 45, 746, DateTimeKind.Utc).AddTicks(1712), false, "/usr/libexec/specialist_tennessee_handcrafted_fresh_ball.nml", new DateTime(2023, 7, 15, 10, 25, 31, 66, DateTimeKind.Utc).AddTicks(909) },
                    { 49, "Unbranded Chair", null, new DateTime(2022, 5, 31, 1, 17, 48, 651, DateTimeKind.Utc).AddTicks(6053), false, "/rescue/granite.odc", new DateTime(2022, 6, 6, 4, 10, 35, 338, DateTimeKind.Utc).AddTicks(5712) },
                    { 50, "Handmade Pizza", null, new DateTime(2023, 9, 18, 3, 7, 27, 556, DateTimeKind.Utc).AddTicks(6201), false, "/usr/libdata/sleek.gtw", new DateTime(2023, 9, 22, 5, 51, 6, 52, DateTimeKind.Utc).AddTicks(7148) },
                    { 51, "Refined Chips", null, new DateTime(2023, 5, 11, 5, 33, 39, 168, DateTimeKind.Utc).AddTicks(5919), false, "/usr/share/open_source.msh", new DateTime(2023, 5, 17, 18, 18, 12, 815, DateTimeKind.Utc).AddTicks(3062) },
                    { 52, "Tasty Bike", null, new DateTime(2021, 7, 23, 11, 19, 52, 209, DateTimeKind.Utc).AddTicks(8201), false, "/etc/periodic/customer_input_customized.metalink", new DateTime(2021, 7, 27, 16, 45, 50, 784, DateTimeKind.Utc).AddTicks(2897) },
                    { 53, "Fantastic Car", null, new DateTime(2021, 2, 23, 0, 24, 22, 353, DateTimeKind.Utc).AddTicks(22), false, "/usr/lib/mesh_object_oriented_tennessee.buffer", new DateTime(2021, 2, 27, 18, 23, 44, 257, DateTimeKind.Utc).AddTicks(7250) },
                    { 54, "Awesome Bacon", null, new DateTime(2022, 7, 7, 2, 37, 50, 640, DateTimeKind.Utc).AddTicks(2465), false, "/opt/bin/customer_loyalty.maker", new DateTime(2022, 7, 12, 14, 52, 58, 728, DateTimeKind.Utc).AddTicks(4415) },
                    { 55, "Unbranded Bike", null, new DateTime(2022, 10, 7, 0, 43, 26, 813, DateTimeKind.Utc).AddTicks(9044), false, "/net/sleek_plastic_keyboard_quality.h", new DateTime(2022, 10, 13, 3, 20, 51, 622, DateTimeKind.Utc).AddTicks(6274) },
                    { 56, "Refined Bike", null, new DateTime(2023, 3, 22, 5, 19, 47, 271, DateTimeKind.Utc).AddTicks(720), false, "/Applications/maximized_automated_bypass.daf", new DateTime(2023, 3, 24, 4, 26, 50, 631, DateTimeKind.Utc).AddTicks(3304) },
                    { 57, "Refined Shoes", null, new DateTime(2020, 1, 20, 3, 6, 44, 847, DateTimeKind.Utc).AddTicks(952), false, "/media/wireless_east_caribbean_dollar.thmx", new DateTime(2020, 1, 22, 20, 49, 27, 938, DateTimeKind.Utc).AddTicks(36) },
                    { 58, "Rustic Soap", null, new DateTime(2021, 2, 1, 11, 45, 0, 585, DateTimeKind.Utc).AddTicks(6264), false, "/usr/local/bin/functionalities_supply_chains.gram", new DateTime(2021, 2, 4, 4, 6, 42, 890, DateTimeKind.Utc).AddTicks(7875) },
                    { 59, "Tasty Hat", null, new DateTime(2023, 8, 20, 17, 56, 36, 427, DateTimeKind.Utc).AddTicks(4066), false, "/opt/share/withdrawal_generate_mobile.djv", new DateTime(2023, 8, 21, 3, 32, 49, 52, DateTimeKind.Utc).AddTicks(8944) },
                    { 60, "Unbranded Bacon", null, new DateTime(2020, 3, 21, 20, 26, 6, 410, DateTimeKind.Utc).AddTicks(8232), false, "/net/white_secured_line_relationships.gbr", new DateTime(2020, 3, 27, 21, 27, 0, 56, DateTimeKind.Utc).AddTicks(4670) },
                    { 105, "Small Gloves", null, new DateTime(2020, 2, 22, 7, 16, 48, 610, DateTimeKind.Utc).AddTicks(179), false, "/usr/src/gold.irm", new DateTime(2020, 2, 25, 20, 36, 37, 518, DateTimeKind.Utc).AddTicks(823) },
                    { 106, "Sleek Pizza", null, new DateTime(2020, 7, 6, 7, 10, 37, 144, DateTimeKind.Utc).AddTicks(5612), false, "/usr/share/tcp_senior_silver.prc", new DateTime(2020, 7, 13, 5, 4, 28, 691, DateTimeKind.Utc).AddTicks(5438) },
                    { 107, "Small Mouse", null, new DateTime(2020, 6, 3, 11, 45, 2, 757, DateTimeKind.Utc).AddTicks(1294), false, "/usr/local/src/implementation.irm", new DateTime(2020, 6, 5, 2, 45, 58, 455, DateTimeKind.Utc).AddTicks(621) },
                    { 108, "Generic Pants", null, new DateTime(2022, 12, 1, 11, 5, 13, 476, DateTimeKind.Utc).AddTicks(8270), false, "/dev/quality_program_refined_plastic_pants.xbap", new DateTime(2022, 12, 1, 14, 52, 5, 859, DateTimeKind.Utc).AddTicks(8488) },
                    { 109, "Handmade Car", null, new DateTime(2023, 2, 9, 20, 30, 50, 28, DateTimeKind.Utc).AddTicks(3958), false, "/usr/bin/seychelles_creative_associate.org", new DateTime(2023, 2, 12, 3, 32, 43, 809, DateTimeKind.Utc).AddTicks(5111) },
                    { 110, "Rustic Bike", null, new DateTime(2021, 1, 22, 17, 33, 23, 704, DateTimeKind.Utc).AddTicks(5237), false, "/rescue/scalable_approach_music__automotive_&_home.djv", new DateTime(2021, 1, 29, 12, 4, 33, 182, DateTimeKind.Utc).AddTicks(8877) },
                    { 111, "Gorgeous Bacon", null, new DateTime(2020, 6, 28, 20, 56, 22, 238, DateTimeKind.Utc).AddTicks(8747), false, "/net/rue_stable_hack.dcurl", new DateTime(2020, 7, 3, 1, 57, 57, 240, DateTimeKind.Utc).AddTicks(2722) },
                    { 112, "Sleek Shoes", null, new DateTime(2023, 12, 11, 13, 36, 29, 725, DateTimeKind.Utc).AddTicks(61), false, "/etc/namedb/mauritius_arkansas.plc", new DateTime(2023, 12, 14, 18, 24, 6, 631, DateTimeKind.Utc).AddTicks(1704) },
                    { 113, "Small Car", null, new DateTime(2020, 3, 23, 9, 32, 44, 275, DateTimeKind.Utc).AddTicks(7427), false, "/etc/ppp/awesome_soft_bike_intelligent_cotton_tuna.sdkm", new DateTime(2020, 3, 27, 0, 29, 43, 757, DateTimeKind.Utc).AddTicks(8976) },
                    { 114, "Incredible Pants", null, new DateTime(2020, 2, 11, 23, 12, 22, 625, DateTimeKind.Utc).AddTicks(7567), false, "/usr/include/money_market_account_games__shoes_&_sports.styl", new DateTime(2020, 2, 13, 16, 20, 6, 310, DateTimeKind.Utc).AddTicks(5097) },
                    { 115, "Refined Car", null, new DateTime(2022, 1, 31, 4, 22, 37, 954, DateTimeKind.Utc).AddTicks(6480), false, "/dev/assistant_aruba.jardiff", new DateTime(2022, 2, 2, 2, 30, 2, 888, DateTimeKind.Utc).AddTicks(4080) },
                    { 116, "Intelligent Fish", null, new DateTime(2022, 11, 7, 8, 35, 58, 883, DateTimeKind.Utc).AddTicks(2686), false, "/etc/namedb/web_enabled.wrl", new DateTime(2022, 11, 8, 8, 22, 59, 210, DateTimeKind.Utc).AddTicks(5308) },
                    { 117, "Incredible Shirt", null, new DateTime(2022, 9, 25, 2, 24, 51, 628, DateTimeKind.Utc).AddTicks(7001), false, "/selinux/baby_dynamic_robust.mmr", new DateTime(2022, 9, 27, 2, 13, 46, 523, DateTimeKind.Utc).AddTicks(7980) },
                    { 118, "Practical Car", null, new DateTime(2022, 9, 23, 19, 7, 4, 10, DateTimeKind.Utc).AddTicks(9153), false, "/usr/lib/branding_sensor_tools_&_toys.str", new DateTime(2022, 9, 28, 2, 32, 48, 949, DateTimeKind.Utc).AddTicks(4667) },
                    { 119, "Practical Hat", null, new DateTime(2022, 8, 16, 13, 39, 51, 406, DateTimeKind.Utc).AddTicks(6723), false, "/lib/borders.fgd", new DateTime(2022, 8, 17, 8, 47, 49, 716, DateTimeKind.Utc).AddTicks(1867) },
                    { 120, "Incredible Gloves", null, new DateTime(2020, 9, 28, 18, 51, 43, 743, DateTimeKind.Utc).AddTicks(6876), false, "/root/morph_fantastic_metal_soap.edm", new DateTime(2020, 10, 1, 0, 38, 49, 795, DateTimeKind.Utc).AddTicks(4913) },
                    { 121, "Generic Chair", null, new DateTime(2022, 8, 5, 4, 43, 26, 79, DateTimeKind.Utc).AddTicks(3211), false, "/usr/libexec/practical_steel_ball_target.ppam", new DateTime(2022, 8, 5, 17, 15, 33, 104, DateTimeKind.Utc).AddTicks(4963) },
                    { 122, "Small Tuna", null, new DateTime(2022, 9, 21, 14, 20, 24, 915, DateTimeKind.Utc).AddTicks(7431), false, "/usr/obj/clicks_and_mortar.seed", new DateTime(2022, 9, 25, 14, 55, 12, 121, DateTimeKind.Utc).AddTicks(7635) },
                    { 123, "Intelligent Chips", null, new DateTime(2020, 11, 16, 12, 39, 4, 718, DateTimeKind.Utc).AddTicks(1422), false, "/usr/ports/lavender_games_&_movies_european_unit_of_account_9(e.u.a._9).cdmia", new DateTime(2020, 11, 19, 2, 14, 24, 506, DateTimeKind.Utc).AddTicks(2916) },
                    { 124, "Small Cheese", null, new DateTime(2023, 9, 14, 21, 34, 8, 297, DateTimeKind.Utc).AddTicks(733), false, "/selinux/protocol_concrete.pqa", new DateTime(2023, 9, 15, 3, 12, 49, 292, DateTimeKind.Utc).AddTicks(4732) },
                    { 125, "Tasty Chips", null, new DateTime(2022, 8, 15, 3, 45, 42, 285, DateTimeKind.Utc).AddTicks(8763), false, "/opt/chile_collaborative.mpn", new DateTime(2022, 8, 16, 18, 25, 9, 924, DateTimeKind.Utc).AddTicks(477) },
                    { 126, "Intelligent Computer", null, new DateTime(2023, 12, 22, 3, 28, 39, 475, DateTimeKind.Utc).AddTicks(5314), false, "/root/borders.gdoc", new DateTime(2023, 12, 24, 3, 50, 51, 790, DateTimeKind.Utc).AddTicks(2930) },
                    { 127, "Fantastic Computer", null, new DateTime(2023, 2, 13, 0, 10, 28, 856, DateTimeKind.Utc).AddTicks(1347), false, "/usr/local/src/css.fe_launch", new DateTime(2023, 2, 16, 19, 41, 27, 471, DateTimeKind.Utc).AddTicks(175) },
                    { 128, "Licensed Cheese", null, new DateTime(2022, 11, 16, 5, 55, 52, 72, DateTimeKind.Utc).AddTicks(1252), false, "/opt/bin/electronics_directional.plb", new DateTime(2022, 11, 21, 16, 26, 24, 500, DateTimeKind.Utc).AddTicks(4521) },
                    { 129, "Licensed Bike", null, new DateTime(2020, 3, 19, 2, 26, 28, 937, DateTimeKind.Utc).AddTicks(4863), false, "/private/executive.dist", new DateTime(2020, 3, 19, 16, 15, 39, 872, DateTimeKind.Utc).AddTicks(8479) },
                    { 130, "Tasty Salad", null, new DateTime(2021, 2, 24, 17, 43, 10, 288, DateTimeKind.Utc).AddTicks(3067), false, "/selinux/calculate_generating_convergence.ma", new DateTime(2021, 3, 1, 22, 46, 39, 725, DateTimeKind.Utc).AddTicks(4545) },
                    { 131, "Practical Salad", null, new DateTime(2023, 10, 31, 1, 15, 40, 26, DateTimeKind.Utc).AddTicks(306), false, "/System/cambridgeshire_developer_matrix.ifb", new DateTime(2023, 11, 3, 23, 18, 48, 951, DateTimeKind.Utc).AddTicks(7645) },
                    { 132, "Generic Pants", null, new DateTime(2020, 11, 25, 5, 12, 21, 286, DateTimeKind.Utc).AddTicks(6874), false, "/lost+found/concrete_garden_&_games_invoice.cxx", new DateTime(2020, 12, 1, 1, 10, 9, 874, DateTimeKind.Utc).AddTicks(4517) },
                    { 133, "Gorgeous Hat", null, new DateTime(2023, 5, 7, 7, 21, 8, 94, DateTimeKind.Utc).AddTicks(7904), false, "/net/conglomeration.jnlp", new DateTime(2023, 5, 12, 15, 5, 43, 727, DateTimeKind.Utc).AddTicks(5514) },
                    { 134, "Refined Soap", null, new DateTime(2023, 5, 8, 10, 33, 47, 99, DateTimeKind.Utc).AddTicks(1681), false, "/boot/modular_bedfordshire_sas.mka", new DateTime(2023, 5, 13, 23, 45, 5, 206, DateTimeKind.Utc).AddTicks(2209) },
                    { 135, "Licensed Bacon", null, new DateTime(2020, 12, 31, 23, 55, 11, 88, DateTimeKind.Utc).AddTicks(2296), false, "/private/var/cotton.iso", new DateTime(2021, 1, 3, 16, 24, 44, 124, DateTimeKind.Utc).AddTicks(100) },
                    { 136, "Sleek Towels", null, new DateTime(2021, 1, 14, 17, 35, 9, 426, DateTimeKind.Utc).AddTicks(5413), false, "/var/spool/sql_generic_soft_gloves.gmx", new DateTime(2021, 1, 16, 13, 52, 51, 188, DateTimeKind.Utc).AddTicks(7637) },
                    { 137, "Incredible Pizza", null, new DateTime(2022, 11, 18, 2, 47, 51, 843, DateTimeKind.Utc).AddTicks(9060), false, "/opt/bin/input_malta_vortals.uri", new DateTime(2022, 11, 19, 6, 38, 27, 147, DateTimeKind.Utc).AddTicks(3040) },
                    { 138, "Ergonomic Table", null, new DateTime(2022, 4, 7, 2, 7, 34, 131, DateTimeKind.Utc).AddTicks(1285), false, "/etc/defaults/infomediaries.x3d", new DateTime(2022, 4, 9, 19, 6, 29, 876, DateTimeKind.Utc).AddTicks(4797) },
                    { 139, "Fantastic Soap", null, new DateTime(2020, 8, 10, 13, 7, 31, 644, DateTimeKind.Utc).AddTicks(5112), false, "/usr/include/assistant_enable.json5", new DateTime(2020, 8, 16, 8, 52, 57, 97, DateTimeKind.Utc).AddTicks(9434) },
                    { 140, "Fantastic Tuna", null, new DateTime(2022, 7, 14, 10, 21, 57, 182, DateTimeKind.Utc).AddTicks(2379), false, "/bin/handmade_fantastic_steel_chair_connecting.jam", new DateTime(2022, 7, 20, 8, 57, 4, 688, DateTimeKind.Utc).AddTicks(3528) },
                    { 141, "Small Hat", null, new DateTime(2020, 5, 29, 4, 6, 8, 816, DateTimeKind.Utc).AddTicks(5003), false, "/root/glens.dvi", new DateTime(2020, 6, 1, 22, 3, 36, 2, DateTimeKind.Utc).AddTicks(9960) },
                    { 142, "Practical Tuna", null, new DateTime(2022, 8, 24, 14, 52, 56, 817, DateTimeKind.Utc).AddTicks(2067), false, "/private/var/deposit_hard_drive.efif", new DateTime(2022, 8, 29, 16, 9, 9, 103, DateTimeKind.Utc).AddTicks(7744) },
                    { 143, "Handmade Chicken", null, new DateTime(2020, 2, 18, 9, 51, 0, 430, DateTimeKind.Utc).AddTicks(8517), false, "/opt/sbin/arizona.cww", new DateTime(2020, 2, 22, 0, 56, 42, 972, DateTimeKind.Utc).AddTicks(2498) },
                    { 144, "Practical Bacon", null, new DateTime(2022, 9, 22, 12, 29, 27, 338, DateTimeKind.Utc).AddTicks(6545), false, "/home/user/dir/ubiquitous_ecuador_frozen.gac", new DateTime(2022, 9, 25, 7, 46, 3, 528, DateTimeKind.Utc).AddTicks(4018) },
                    { 145, "Small Chips", null, new DateTime(2023, 5, 18, 12, 34, 26, 20, DateTimeKind.Utc).AddTicks(5188), false, "/lib/viaduct.shar", new DateTime(2023, 5, 24, 9, 52, 48, 431, DateTimeKind.Utc).AddTicks(4328) },
                    { 146, "Unbranded Tuna", null, new DateTime(2020, 11, 23, 3, 16, 33, 941, DateTimeKind.Utc).AddTicks(4660), false, "/usr/src/colorado_hack.fbs", new DateTime(2020, 11, 29, 23, 36, 32, 851, DateTimeKind.Utc).AddTicks(2045) },
                    { 147, "Incredible Gloves", null, new DateTime(2022, 11, 23, 18, 20, 47, 605, DateTimeKind.Utc).AddTicks(8970), false, "/usr/src/plastic.ppt", new DateTime(2022, 11, 24, 7, 13, 41, 56, DateTimeKind.Utc).AddTicks(3379) },
                    { 148, "Handmade Chicken", null, new DateTime(2020, 9, 28, 23, 45, 46, 743, DateTimeKind.Utc).AddTicks(9558), false, "/var/optical.sass", new DateTime(2020, 10, 5, 12, 38, 43, 65, DateTimeKind.Utc).AddTicks(3930) },
                    { 149, "Tasty Bacon", null, new DateTime(2021, 1, 28, 14, 11, 31, 390, DateTimeKind.Utc).AddTicks(1314), false, "/bin/mobile_outdoors_&_music.tar", new DateTime(2021, 1, 31, 5, 8, 51, 804, DateTimeKind.Utc).AddTicks(3393) },
                    { 150, "Handmade Keyboard", null, new DateTime(2022, 10, 31, 19, 40, 21, 844, DateTimeKind.Utc).AddTicks(1757), false, "/home/tasty_ameliorated_optional.org", new DateTime(2022, 11, 4, 10, 44, 16, 280, DateTimeKind.Utc).AddTicks(5878) },
                    { 151, "Generic Ball", null, new DateTime(2020, 8, 18, 10, 51, 20, 458, DateTimeKind.Utc).AddTicks(5728), false, "/System/deposit_sleek_steel_towels.com", new DateTime(2020, 8, 18, 21, 56, 10, 620, DateTimeKind.Utc).AddTicks(4990) },
                    { 152, "Fantastic Computer", null, new DateTime(2020, 4, 20, 15, 35, 46, 926, DateTimeKind.Utc).AddTicks(7838), false, "/usr/local/src/multi_state_clicks_and_mortar.m14", new DateTime(2020, 4, 27, 11, 11, 58, 231, DateTimeKind.Utc).AddTicks(8636) },
                    { 153, "Handcrafted Computer", null, new DateTime(2023, 11, 25, 17, 11, 46, 186, DateTimeKind.Utc).AddTicks(5558), false, "/var/tmp/payment_wireless.mkd", new DateTime(2023, 12, 1, 8, 39, 44, 120, DateTimeKind.Utc).AddTicks(6710) },
                    { 154, "Awesome Mouse", null, new DateTime(2020, 2, 20, 8, 22, 59, 410, DateTimeKind.Utc).AddTicks(5298), false, "/mnt/united_arab_emirates_one_to_one.uvvm", new DateTime(2020, 2, 25, 9, 2, 33, 303, DateTimeKind.Utc).AddTicks(1869) },
                    { 155, "Fantastic Keyboard", null, new DateTime(2020, 9, 19, 5, 44, 48, 572, DateTimeKind.Utc).AddTicks(9678), false, "/Library/port.tar", new DateTime(2020, 9, 19, 10, 25, 40, 532, DateTimeKind.Utc).AddTicks(7868) },
                    { 156, "Handmade Sausages", null, new DateTime(2023, 3, 14, 14, 6, 28, 819, DateTimeKind.Utc).AddTicks(8553), false, "/rescue/css_tennessee.chat", new DateTime(2023, 3, 19, 7, 0, 4, 670, DateTimeKind.Utc).AddTicks(3814) },
                    { 157, "Rustic Shirt", null, new DateTime(2021, 4, 2, 0, 22, 16, 148, DateTimeKind.Utc).AddTicks(8989), false, "/usr/local/src/intelligent.xwd", new DateTime(2021, 4, 6, 5, 0, 15, 217, DateTimeKind.Utc).AddTicks(5212) },
                    { 158, "Handmade Hat", null, new DateTime(2021, 3, 29, 14, 29, 49, 300, DateTimeKind.Utc).AddTicks(2902), false, "/opt/sbin/parsing_integration.efif", new DateTime(2021, 4, 1, 13, 20, 30, 680, DateTimeKind.Utc).AddTicks(5998) },
                    { 159, "Handcrafted Bike", null, new DateTime(2023, 12, 22, 8, 37, 53, 927, DateTimeKind.Utc).AddTicks(9474), false, "/proc/collaboration_quantify_functionalities.xsm", new DateTime(2023, 12, 26, 0, 21, 5, 776, DateTimeKind.Utc).AddTicks(6795) },
                    { 160, "Practical Hat", null, new DateTime(2021, 8, 5, 22, 48, 45, 922, DateTimeKind.Utc).AddTicks(3560), false, "/home/user/dir/customer_focused.torrent", new DateTime(2021, 8, 9, 9, 38, 10, 911, DateTimeKind.Utc).AddTicks(3881) },
                    { 161, "Gorgeous Gloves", null, new DateTime(2023, 12, 13, 14, 55, 28, 447, DateTimeKind.Utc).AddTicks(5651), false, "/usr/libexec/developer.text", new DateTime(2023, 12, 16, 19, 47, 55, 208, DateTimeKind.Utc).AddTicks(4840) },
                    { 162, "Intelligent Cheese", null, new DateTime(2022, 6, 22, 12, 57, 1, 321, DateTimeKind.Utc).AddTicks(9189), false, "/home/ergonomic_fresh_fish_district_stable.atomsvc", new DateTime(2022, 6, 28, 5, 28, 28, 143, DateTimeKind.Utc).AddTicks(810) },
                    { 163, "Small Keyboard", null, new DateTime(2023, 3, 27, 14, 35, 48, 74, DateTimeKind.Utc).AddTicks(8481), false, "/opt/matrix_complexity_sleek.tra", new DateTime(2023, 4, 3, 4, 2, 47, 681, DateTimeKind.Utc).AddTicks(9646) },
                    { 164, "Awesome Bike", null, new DateTime(2023, 10, 22, 21, 35, 43, 284, DateTimeKind.Utc).AddTicks(4077), false, "/boot/defaults/ergonomic_fresh_handcrafted_plastic_keyboard.dis", new DateTime(2023, 10, 24, 7, 32, 0, 502, DateTimeKind.Utc).AddTicks(3564) }
                });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "CreatedAt", "Deleted", "Name", "ProfilePhotoId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Adrienne Bauch", 1, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 2, new DateTime(2021, 7, 23, 13, 34, 29, 606, DateTimeKind.Utc).AddTicks(2047), false, "Harmon Parker", 2, new DateTime(2021, 7, 28, 20, 1, 42, 303, DateTimeKind.Utc).AddTicks(4148) },
                    { 3, new DateTime(2023, 5, 13, 8, 35, 9, 987, DateTimeKind.Utc).AddTicks(4164), false, "Kenny Gleason", 3, new DateTime(2023, 5, 14, 1, 24, 12, 842, DateTimeKind.Utc).AddTicks(1188) },
                    { 4, new DateTime(2022, 1, 31, 1, 15, 2, 290, DateTimeKind.Utc).AddTicks(6488), false, "Aryanna Halvorson", 4, new DateTime(2022, 1, 31, 22, 50, 9, 18, DateTimeKind.Utc).AddTicks(7470) },
                    { 5, new DateTime(2022, 8, 15, 8, 23, 16, 772, DateTimeKind.Utc).AddTicks(6163), false, "Erwin Rodriguez", 5, new DateTime(2022, 8, 20, 17, 51, 30, 321, DateTimeKind.Utc).AddTicks(1208) },
                    { 6, new DateTime(2020, 10, 31, 8, 13, 28, 834, DateTimeKind.Utc).AddTicks(5457), false, "Paris Muller", 6, new DateTime(2020, 11, 4, 12, 56, 24, 630, DateTimeKind.Utc).AddTicks(3054) },
                    { 7, new DateTime(2021, 3, 11, 17, 30, 56, 663, DateTimeKind.Utc).AddTicks(6796), false, "Lottie Rice", 7, new DateTime(2021, 3, 17, 19, 27, 16, 787, DateTimeKind.Utc).AddTicks(6006) },
                    { 8, new DateTime(2022, 2, 5, 18, 7, 42, 676, DateTimeKind.Utc).AddTicks(7805), false, "Wyman Collins", 8, new DateTime(2022, 2, 10, 4, 19, 15, 301, DateTimeKind.Utc).AddTicks(5126) },
                    { 9, new DateTime(2021, 3, 15, 14, 58, 5, 137, DateTimeKind.Utc).AddTicks(1599), false, "Annette Schaden", 9, new DateTime(2021, 3, 20, 13, 31, 43, 985, DateTimeKind.Utc).AddTicks(2965) },
                    { 10, new DateTime(2020, 10, 24, 0, 11, 46, 886, DateTimeKind.Utc).AddTicks(6912), false, "Phyllis Wolff", 10, new DateTime(2020, 10, 29, 5, 34, 9, 52, DateTimeKind.Utc).AddTicks(5980) },
                    { 11, new DateTime(2021, 9, 8, 6, 54, 30, 301, DateTimeKind.Utc).AddTicks(6457), false, "Hal Volkman", 11, new DateTime(2021, 9, 14, 9, 7, 5, 788, DateTimeKind.Utc).AddTicks(2510) },
                    { 12, new DateTime(2023, 2, 21, 10, 21, 36, 284, DateTimeKind.Utc).AddTicks(1014), false, "Eunice Nader", 12, new DateTime(2023, 2, 28, 6, 4, 22, 602, DateTimeKind.Utc).AddTicks(2068) },
                    { 13, new DateTime(2020, 2, 7, 13, 40, 51, 474, DateTimeKind.Utc).AddTicks(9041), false, "Anissa O'Conner", 13, new DateTime(2020, 2, 9, 17, 42, 14, 873, DateTimeKind.Utc).AddTicks(771) },
                    { 14, new DateTime(2022, 6, 5, 18, 11, 48, 803, DateTimeKind.Utc).AddTicks(256), false, "Laurianne Upton", 14, new DateTime(2022, 6, 7, 14, 0, 51, 448, DateTimeKind.Utc).AddTicks(781) },
                    { 15, new DateTime(2020, 7, 17, 21, 53, 36, 465, DateTimeKind.Utc).AddTicks(5918), false, "Eusebio Robel", 15, new DateTime(2020, 7, 20, 15, 37, 36, 624, DateTimeKind.Utc).AddTicks(8008) },
                    { 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Adrienne Bauch", 105, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 17, new DateTime(2021, 7, 23, 13, 34, 29, 606, DateTimeKind.Utc).AddTicks(2047), false, "Harmon Parker", 106, new DateTime(2021, 7, 28, 20, 1, 42, 303, DateTimeKind.Utc).AddTicks(4148) },
                    { 18, new DateTime(2023, 5, 13, 8, 35, 9, 987, DateTimeKind.Utc).AddTicks(4164), false, "Kenny Gleason", 107, new DateTime(2023, 5, 14, 1, 24, 12, 842, DateTimeKind.Utc).AddTicks(1188) },
                    { 19, new DateTime(2022, 1, 31, 1, 15, 2, 290, DateTimeKind.Utc).AddTicks(6488), false, "Aryanna Halvorson", 108, new DateTime(2022, 1, 31, 22, 50, 9, 18, DateTimeKind.Utc).AddTicks(7470) },
                    { 20, new DateTime(2022, 8, 15, 8, 23, 16, 772, DateTimeKind.Utc).AddTicks(6163), false, "Erwin Rodriguez", 109, new DateTime(2022, 8, 20, 17, 51, 30, 321, DateTimeKind.Utc).AddTicks(1208) },
                    { 21, new DateTime(2020, 10, 31, 8, 13, 28, 834, DateTimeKind.Utc).AddTicks(5457), false, "Paris Muller", 110, new DateTime(2020, 11, 4, 12, 56, 24, 630, DateTimeKind.Utc).AddTicks(3054) },
                    { 22, new DateTime(2021, 3, 11, 17, 30, 56, 663, DateTimeKind.Utc).AddTicks(6796), false, "Lottie Rice", 111, new DateTime(2021, 3, 17, 19, 27, 16, 787, DateTimeKind.Utc).AddTicks(6006) },
                    { 23, new DateTime(2022, 2, 5, 18, 7, 42, 676, DateTimeKind.Utc).AddTicks(7805), false, "Wyman Collins", 112, new DateTime(2022, 2, 10, 4, 19, 15, 301, DateTimeKind.Utc).AddTicks(5126) },
                    { 24, new DateTime(2021, 3, 15, 14, 58, 5, 137, DateTimeKind.Utc).AddTicks(1599), false, "Annette Schaden", 113, new DateTime(2021, 3, 20, 13, 31, 43, 985, DateTimeKind.Utc).AddTicks(2965) },
                    { 25, new DateTime(2020, 10, 24, 0, 11, 46, 886, DateTimeKind.Utc).AddTicks(6912), false, "Phyllis Wolff", 114, new DateTime(2020, 10, 29, 5, 34, 9, 52, DateTimeKind.Utc).AddTicks(5980) },
                    { 26, new DateTime(2021, 9, 8, 6, 54, 30, 301, DateTimeKind.Utc).AddTicks(6457), false, "Hal Volkman", 115, new DateTime(2021, 9, 14, 9, 7, 5, 788, DateTimeKind.Utc).AddTicks(2510) },
                    { 27, new DateTime(2023, 2, 21, 10, 21, 36, 284, DateTimeKind.Utc).AddTicks(1014), false, "Eunice Nader", 116, new DateTime(2023, 2, 28, 6, 4, 22, 602, DateTimeKind.Utc).AddTicks(2068) },
                    { 28, new DateTime(2020, 2, 7, 13, 40, 51, 474, DateTimeKind.Utc).AddTicks(9041), false, "Anissa O'Conner", 117, new DateTime(2020, 2, 9, 17, 42, 14, 873, DateTimeKind.Utc).AddTicks(771) },
                    { 29, new DateTime(2022, 6, 5, 18, 11, 48, 803, DateTimeKind.Utc).AddTicks(256), false, "Laurianne Upton", 118, new DateTime(2022, 6, 7, 14, 0, 51, 448, DateTimeKind.Utc).AddTicks(781) },
                    { 30, new DateTime(2020, 7, 17, 21, 53, 36, 465, DateTimeKind.Utc).AddTicks(5918), false, "Eusebio Robel", 119, new DateTime(2020, 7, 20, 15, 37, 36, 624, DateTimeKind.Utc).AddTicks(8008) }
                });

            migrationBuilder.InsertData(
                table: "Publishers",
                columns: new[] { "Id", "CreatedAt", "Deleted", "Name", "ProfilePhotoId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Bauch LLC", 16, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 2, new DateTime(2020, 12, 27, 7, 20, 32, 768, DateTimeKind.Utc).AddTicks(55), false, "Cronin, Bradtke and Mante", 17, new DateTime(2020, 12, 30, 4, 45, 7, 436, DateTimeKind.Utc).AddTicks(2045) },
                    { 3, new DateTime(2022, 12, 7, 23, 2, 50, 527, DateTimeKind.Utc).AddTicks(4313), false, "Bogan and Sons", 18, new DateTime(2022, 12, 11, 7, 32, 3, 83, DateTimeKind.Utc).AddTicks(1914) },
                    { 4, new DateTime(2022, 8, 15, 8, 23, 16, 772, DateTimeKind.Utc).AddTicks(6163), false, "Rodriguez Group", 19, new DateTime(2022, 8, 20, 17, 51, 30, 321, DateTimeKind.Utc).AddTicks(1208) },
                    { 5, new DateTime(2021, 8, 8, 3, 14, 11, 770, DateTimeKind.Utc).AddTicks(7223), false, "Prohaska - Stroman", 20, new DateTime(2021, 8, 13, 15, 35, 24, 910, DateTimeKind.Utc).AddTicks(2466) },
                    { 6, new DateTime(2021, 6, 15, 17, 29, 49, 592, DateTimeKind.Utc).AddTicks(7097), false, "Murray - Yost", 21, new DateTime(2021, 6, 20, 21, 3, 34, 797, DateTimeKind.Utc).AddTicks(3414) },
                    { 7, new DateTime(2023, 6, 17, 1, 51, 44, 91, DateTimeKind.Utc).AddTicks(3404), false, "Bernhard, Schaden and Schinner", 22, new DateTime(2023, 6, 21, 23, 18, 36, 140, DateTimeKind.Utc).AddTicks(6490) },
                    { 8, new DateTime(2021, 1, 5, 16, 54, 2, 230, DateTimeKind.Utc).AddTicks(250), false, "Mayert, Strosin and Jast", 23, new DateTime(2021, 1, 11, 6, 54, 48, 382, DateTimeKind.Utc).AddTicks(948) },
                    { 9, new DateTime(2020, 5, 6, 13, 30, 13, 711, DateTimeKind.Utc).AddTicks(1130), false, "Hayes, Nader and Wiza", 24, new DateTime(2020, 5, 8, 1, 33, 39, 409, DateTimeKind.Utc).AddTicks(9571) },
                    { 10, new DateTime(2022, 10, 5, 14, 1, 19, 324, DateTimeKind.Utc).AddTicks(1691), false, "Huel - Gibson", 25, new DateTime(2022, 10, 6, 0, 47, 14, 584, DateTimeKind.Utc).AddTicks(2643) },
                    { 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Bauch LLC", 120, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 12, new DateTime(2020, 12, 27, 7, 20, 32, 768, DateTimeKind.Utc).AddTicks(55), false, "Cronin, Bradtke and Mante", 121, new DateTime(2020, 12, 30, 4, 45, 7, 436, DateTimeKind.Utc).AddTicks(2045) },
                    { 13, new DateTime(2022, 12, 7, 23, 2, 50, 527, DateTimeKind.Utc).AddTicks(4313), false, "Bogan and Sons", 122, new DateTime(2022, 12, 11, 7, 32, 3, 83, DateTimeKind.Utc).AddTicks(1914) },
                    { 14, new DateTime(2022, 8, 15, 8, 23, 16, 772, DateTimeKind.Utc).AddTicks(6163), false, "Rodriguez Group", 123, new DateTime(2022, 8, 20, 17, 51, 30, 321, DateTimeKind.Utc).AddTicks(1208) },
                    { 15, new DateTime(2021, 8, 8, 3, 14, 11, 770, DateTimeKind.Utc).AddTicks(7223), false, "Prohaska - Stroman", 124, new DateTime(2021, 8, 13, 15, 35, 24, 910, DateTimeKind.Utc).AddTicks(2466) },
                    { 16, new DateTime(2021, 6, 15, 17, 29, 49, 592, DateTimeKind.Utc).AddTicks(7097), false, "Murray - Yost", 125, new DateTime(2021, 6, 20, 21, 3, 34, 797, DateTimeKind.Utc).AddTicks(3414) },
                    { 17, new DateTime(2023, 6, 17, 1, 51, 44, 91, DateTimeKind.Utc).AddTicks(3404), false, "Bernhard, Schaden and Schinner", 126, new DateTime(2023, 6, 21, 23, 18, 36, 140, DateTimeKind.Utc).AddTicks(6490) },
                    { 18, new DateTime(2021, 1, 5, 16, 54, 2, 230, DateTimeKind.Utc).AddTicks(250), false, "Mayert, Strosin and Jast", 127, new DateTime(2021, 1, 11, 6, 54, 48, 382, DateTimeKind.Utc).AddTicks(948) },
                    { 19, new DateTime(2020, 5, 6, 13, 30, 13, 711, DateTimeKind.Utc).AddTicks(1130), false, "Hayes, Nader and Wiza", 128, new DateTime(2020, 5, 8, 1, 33, 39, 409, DateTimeKind.Utc).AddTicks(9571) },
                    { 20, new DateTime(2022, 10, 5, 14, 1, 19, 324, DateTimeKind.Utc).AddTicks(1691), false, "Huel - Gibson", 129, new DateTime(2022, 10, 6, 0, 47, 14, 584, DateTimeKind.Utc).AddTicks(2643) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Deleted", "ProfilePhotoId", "Role", "UpdatedAt", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 26, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), "Adrienne_Bauch000" },
                    { 2, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 27, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), "Carmen.Bradtke-001" },
                    { 3, new DateTime(2022, 1, 31, 1, 15, 2, 290, DateTimeKind.Utc).AddTicks(6488), false, 28, 0, new DateTime(2022, 1, 31, 22, 50, 9, 18, DateTimeKind.Utc).AddTicks(7470), "Aryanna_Halvorson-002" },
                    { 4, new DateTime(2022, 9, 4, 20, 12, 31, 350, DateTimeKind.Utc).AddTicks(3071), false, 29, 0, new DateTime(2022, 9, 10, 1, 26, 19, 710, DateTimeKind.Utc).AddTicks(8332), "Pauline_Miller70-003" },
                    { 5, new DateTime(2020, 7, 10, 20, 27, 42, 707, DateTimeKind.Utc).AddTicks(3437), false, 30, 0, new DateTime(2020, 7, 15, 7, 19, 6, 535, DateTimeKind.Utc).AddTicks(4416), "Mustafa_Krajcik-004" },
                    { 6, new DateTime(2023, 6, 17, 1, 51, 44, 91, DateTimeKind.Utc).AddTicks(3404), false, 31, 0, new DateTime(2023, 6, 21, 23, 18, 36, 140, DateTimeKind.Utc).AddTicks(6490), "Megane_Bernhard74-005" },
                    { 7, new DateTime(2020, 10, 22, 13, 36, 35, 975, DateTimeKind.Utc).AddTicks(1432), false, 32, 0, new DateTime(2020, 10, 29, 9, 45, 52, 41, DateTimeKind.Utc).AddTicks(940), "Koby_Strosin-006" },
                    { 8, new DateTime(2023, 2, 21, 10, 21, 36, 284, DateTimeKind.Utc).AddTicks(1014), false, 33, 0, new DateTime(2023, 2, 28, 6, 4, 22, 602, DateTimeKind.Utc).AddTicks(2068), "Eunice.Nader6-007" },
                    { 9, new DateTime(2021, 5, 26, 1, 40, 21, 362, DateTimeKind.Utc).AddTicks(7158), false, 34, 0, new DateTime(2021, 5, 28, 19, 42, 16, 241, DateTimeKind.Utc).AddTicks(8252), "Devin_Mertz39-008" },
                    { 10, new DateTime(2022, 8, 21, 23, 44, 39, 719, DateTimeKind.Utc).AddTicks(9781), false, 35, 0, new DateTime(2022, 8, 27, 4, 18, 40, 480, DateTimeKind.Utc).AddTicks(9007), "Beulah52-009" },
                    { 11, new DateTime(2023, 7, 19, 11, 19, 22, 27, DateTimeKind.Utc).AddTicks(25), false, 36, 0, new DateTime(2023, 7, 22, 11, 48, 44, 157, DateTimeKind.Utc).AddTicks(9805), "Kenton30-010" },
                    { 12, new DateTime(2021, 12, 2, 14, 17, 2, 320, DateTimeKind.Utc).AddTicks(605), false, 37, 0, new DateTime(2021, 12, 6, 18, 49, 32, 845, DateTimeKind.Utc).AddTicks(8660), "Watson92-011" },
                    { 13, new DateTime(2023, 3, 29, 2, 56, 58, 166, DateTimeKind.Utc).AddTicks(7526), false, 38, 0, new DateTime(2023, 4, 4, 5, 51, 23, 569, DateTimeKind.Utc).AddTicks(954), "Haleigh.Rempel-012" },
                    { 14, new DateTime(2020, 12, 14, 21, 2, 53, 672, DateTimeKind.Utc).AddTicks(6801), false, 39, 0, new DateTime(2020, 12, 16, 0, 51, 21, 897, DateTimeKind.Utc).AddTicks(5478), "Kenyon.Hauck11-013" },
                    { 15, new DateTime(2023, 5, 12, 14, 1, 28, 541, DateTimeKind.Utc).AddTicks(9827), false, 40, 0, new DateTime(2023, 5, 19, 0, 52, 42, 616, DateTimeKind.Utc).AddTicks(5226), "Gus86-014" },
                    { 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 130, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), "Adrienne_Bauch-015" },
                    { 17, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 131, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), "Carmen.Bradtke-016" },
                    { 18, new DateTime(2022, 1, 31, 1, 15, 2, 290, DateTimeKind.Utc).AddTicks(6488), false, 132, 0, new DateTime(2022, 1, 31, 22, 50, 9, 18, DateTimeKind.Utc).AddTicks(7470), "Aryanna_Halvorson-017" },
                    { 19, new DateTime(2022, 9, 4, 20, 12, 31, 350, DateTimeKind.Utc).AddTicks(3071), false, 133, 0, new DateTime(2022, 9, 10, 1, 26, 19, 710, DateTimeKind.Utc).AddTicks(8332), "Pauline_Miller70-018" },
                    { 20, new DateTime(2020, 7, 10, 20, 27, 42, 707, DateTimeKind.Utc).AddTicks(3437), false, 134, 0, new DateTime(2020, 7, 15, 7, 19, 6, 535, DateTimeKind.Utc).AddTicks(4416), "Mustafa_Krajcik-019" },
                    { 21, new DateTime(2023, 6, 17, 1, 51, 44, 91, DateTimeKind.Utc).AddTicks(3404), false, 135, 0, new DateTime(2023, 6, 21, 23, 18, 36, 140, DateTimeKind.Utc).AddTicks(6490), "Megane_Bernhard74-020" },
                    { 22, new DateTime(2020, 10, 22, 13, 36, 35, 975, DateTimeKind.Utc).AddTicks(1432), false, 136, 0, new DateTime(2020, 10, 29, 9, 45, 52, 41, DateTimeKind.Utc).AddTicks(940), "Koby_Strosin-021" },
                    { 23, new DateTime(2023, 2, 21, 10, 21, 36, 284, DateTimeKind.Utc).AddTicks(1014), false, 137, 0, new DateTime(2023, 2, 28, 6, 4, 22, 602, DateTimeKind.Utc).AddTicks(2068), "Eunice.Nader6-022" },
                    { 24, new DateTime(2021, 5, 26, 1, 40, 21, 362, DateTimeKind.Utc).AddTicks(7158), false, 138, 0, new DateTime(2021, 5, 28, 19, 42, 16, 241, DateTimeKind.Utc).AddTicks(8252), "Devin_Mertz39-023" },
                    { 25, new DateTime(2022, 8, 21, 23, 44, 39, 719, DateTimeKind.Utc).AddTicks(9781), false, 139, 0, new DateTime(2022, 8, 27, 4, 18, 40, 480, DateTimeKind.Utc).AddTicks(9007), "Beulah52-024" },
                    { 26, new DateTime(2023, 7, 19, 11, 19, 22, 27, DateTimeKind.Utc).AddTicks(25), false, 140, 0, new DateTime(2023, 7, 22, 11, 48, 44, 157, DateTimeKind.Utc).AddTicks(9805), "Kenton30-025" },
                    { 27, new DateTime(2021, 12, 2, 14, 17, 2, 320, DateTimeKind.Utc).AddTicks(605), false, 141, 0, new DateTime(2021, 12, 6, 18, 49, 32, 845, DateTimeKind.Utc).AddTicks(8660), "Watson92-026" },
                    { 28, new DateTime(2023, 3, 29, 2, 56, 58, 166, DateTimeKind.Utc).AddTicks(7526), false, 142, 0, new DateTime(2023, 4, 4, 5, 51, 23, 569, DateTimeKind.Utc).AddTicks(954), "Haleigh.Rempel-027" },
                    { 29, new DateTime(2020, 12, 14, 21, 2, 53, 672, DateTimeKind.Utc).AddTicks(6801), false, 143, 0, new DateTime(2020, 12, 16, 0, 51, 21, 897, DateTimeKind.Utc).AddTicks(5478), "Kenyon.Hauck11-028" },
                    { 30, new DateTime(2023, 5, 12, 14, 1, 28, 541, DateTimeKind.Utc).AddTicks(9827), false, 144, 0, new DateTime(2023, 5, 19, 0, 52, 42, 616, DateTimeKind.Utc).AddTicks(5226), "Gus86-029" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "CreatedAt", "Deleted", "Description", "Isbn", "Name", "Price", "PublisherId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9999-611-5", "Gorgeous Granite Keyboard", 384m, 1, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 2, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9998-369-3", "Ergonomic Metal Shirt", 265m, 1, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 3, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9997-968-8", "Licensed Cotton Towels", 367m, 1, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 4, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9996-626-2", "Handmade Rubber Bacon", 171m, 1, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 5, new DateTime(2021, 12, 5, 9, 50, 38, 617, DateTimeKind.Utc).AddTicks(3711), false, "Pariatur maiores officiis est. Perspiciatis repellendus accusantium et dolorem magnam consectetur molestiae eaque. Accusantium eius eum ut quia molestiae molestiae fuga eveniet deleniti. Consequuntur tempore voluptatem ratione nihil unde eum perspiciatis. Porro tenetur non ex aut ut consequatur sequi et dolore.", "000-55-9995-019-0", "Unbranded Wooden Shoes", 253m, 1, new DateTime(2021, 12, 5, 13, 1, 2, 993, DateTimeKind.Utc).AddTicks(9133) },
                    { 6, new DateTime(2023, 6, 12, 13, 49, 31, 600, DateTimeKind.Utc).AddTicks(8701), false, "Impedit quisquam in. Aut vel explicabo dolore architecto consequatur rem nostrum. Nihil ad vel est architecto perspiciatis aut cum minima blanditiis. Voluptatem repudiandae possimus cupiditate.", "906-22-9994-474-3", "Tasty Concrete Computer", 236m, 1, new DateTime(2023, 6, 13, 9, 41, 54, 198, DateTimeKind.Utc).AddTicks(4491) },
                    { 7, new DateTime(2020, 1, 30, 2, 54, 12, 838, DateTimeKind.Utc).AddTicks(3393), false, "Recusandae dolores commodi qui maiores quia dolores in voluptate. Molestiae voluptatem aliquam eum saepe fuga. Eveniet sunt consequatur ut id at consequuntur. Provident odit voluptatum repellendus maiores non ipsam omnis laboriosam. Quam qui vel consequatur expedita accusamus.", "251-24-9993-855-7", "Small Soft Chips", 339m, 1, new DateTime(2020, 1, 30, 3, 20, 1, 504, DateTimeKind.Utc).AddTicks(2510) },
                    { 8, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9992-611-5", "Gorgeous Granite Keyboard", 384m, 2, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 9, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9991-369-3", "Ergonomic Metal Shirt", 265m, 2, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 10, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9990-968-8", "Licensed Cotton Towels", 367m, 2, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 11, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9989-626-2", "Handmade Rubber Bacon", 171m, 2, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 12, new DateTime(2021, 12, 5, 9, 50, 38, 617, DateTimeKind.Utc).AddTicks(3711), false, "Pariatur maiores officiis est. Perspiciatis repellendus accusantium et dolorem magnam consectetur molestiae eaque. Accusantium eius eum ut quia molestiae molestiae fuga eveniet deleniti. Consequuntur tempore voluptatem ratione nihil unde eum perspiciatis. Porro tenetur non ex aut ut consequatur sequi et dolore.", "000-55-9988-019-0", "Unbranded Wooden Shoes", 253m, 2, new DateTime(2021, 12, 5, 13, 1, 2, 993, DateTimeKind.Utc).AddTicks(9133) },
                    { 13, new DateTime(2023, 6, 12, 13, 49, 31, 600, DateTimeKind.Utc).AddTicks(8701), false, "Impedit quisquam in. Aut vel explicabo dolore architecto consequatur rem nostrum. Nihil ad vel est architecto perspiciatis aut cum minima blanditiis. Voluptatem repudiandae possimus cupiditate.", "906-22-9987-474-3", "Tasty Concrete Computer", 236m, 2, new DateTime(2023, 6, 13, 9, 41, 54, 198, DateTimeKind.Utc).AddTicks(4491) },
                    { 14, new DateTime(2020, 1, 30, 2, 54, 12, 838, DateTimeKind.Utc).AddTicks(3393), false, "Recusandae dolores commodi qui maiores quia dolores in voluptate. Molestiae voluptatem aliquam eum saepe fuga. Eveniet sunt consequatur ut id at consequuntur. Provident odit voluptatum repellendus maiores non ipsam omnis laboriosam. Quam qui vel consequatur expedita accusamus.", "251-24-9986-855-7", "Small Soft Chips", 339m, 2, new DateTime(2020, 1, 30, 3, 20, 1, 504, DateTimeKind.Utc).AddTicks(2510) },
                    { 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9985-611-5", "Gorgeous Granite Keyboard", 384m, 3, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 16, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9984-369-3", "Ergonomic Metal Shirt", 265m, 3, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 17, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9983-968-8", "Licensed Cotton Towels", 367m, 3, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 18, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9982-626-2", "Handmade Rubber Bacon", 171m, 3, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 19, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9981-611-5", "Gorgeous Granite Keyboard", 384m, 4, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 20, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9980-369-3", "Ergonomic Metal Shirt", 265m, 4, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 21, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9979-968-8", "Licensed Cotton Towels", 367m, 4, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 22, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9978-626-2", "Handmade Rubber Bacon", 171m, 4, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 23, new DateTime(2021, 12, 5, 9, 50, 38, 617, DateTimeKind.Utc).AddTicks(3711), false, "Pariatur maiores officiis est. Perspiciatis repellendus accusantium et dolorem magnam consectetur molestiae eaque. Accusantium eius eum ut quia molestiae molestiae fuga eveniet deleniti. Consequuntur tempore voluptatem ratione nihil unde eum perspiciatis. Porro tenetur non ex aut ut consequatur sequi et dolore.", "000-55-9977-019-0", "Unbranded Wooden Shoes", 253m, 4, new DateTime(2021, 12, 5, 13, 1, 2, 993, DateTimeKind.Utc).AddTicks(9133) },
                    { 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9976-611-5", "Gorgeous Granite Keyboard", 384m, 5, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 25, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9975-369-3", "Ergonomic Metal Shirt", 265m, 5, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 26, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9974-968-8", "Licensed Cotton Towels", 367m, 5, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 27, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9973-626-2", "Handmade Rubber Bacon", 171m, 5, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 28, new DateTime(2021, 12, 5, 9, 50, 38, 617, DateTimeKind.Utc).AddTicks(3711), false, "Pariatur maiores officiis est. Perspiciatis repellendus accusantium et dolorem magnam consectetur molestiae eaque. Accusantium eius eum ut quia molestiae molestiae fuga eveniet deleniti. Consequuntur tempore voluptatem ratione nihil unde eum perspiciatis. Porro tenetur non ex aut ut consequatur sequi et dolore.", "000-55-9972-019-0", "Unbranded Wooden Shoes", 253m, 5, new DateTime(2021, 12, 5, 13, 1, 2, 993, DateTimeKind.Utc).AddTicks(9133) },
                    { 29, new DateTime(2023, 6, 12, 13, 49, 31, 600, DateTimeKind.Utc).AddTicks(8701), false, "Impedit quisquam in. Aut vel explicabo dolore architecto consequatur rem nostrum. Nihil ad vel est architecto perspiciatis aut cum minima blanditiis. Voluptatem repudiandae possimus cupiditate.", "906-22-9971-474-3", "Tasty Concrete Computer", 236m, 5, new DateTime(2023, 6, 13, 9, 41, 54, 198, DateTimeKind.Utc).AddTicks(4491) },
                    { 30, new DateTime(2020, 1, 30, 2, 54, 12, 838, DateTimeKind.Utc).AddTicks(3393), false, "Recusandae dolores commodi qui maiores quia dolores in voluptate. Molestiae voluptatem aliquam eum saepe fuga. Eveniet sunt consequatur ut id at consequuntur. Provident odit voluptatum repellendus maiores non ipsam omnis laboriosam. Quam qui vel consequatur expedita accusamus.", "251-24-9970-855-7", "Small Soft Chips", 339m, 5, new DateTime(2020, 1, 30, 3, 20, 1, 504, DateTimeKind.Utc).AddTicks(2510) },
                    { 31, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9969-611-5", "Gorgeous Granite Keyboard", 384m, 6, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9968-611-5", "Gorgeous Granite Keyboard", 384m, 7, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 33, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9967-369-3", "Ergonomic Metal Shirt", 265m, 7, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 34, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9966-968-8", "Licensed Cotton Towels", 367m, 7, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 35, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9965-626-2", "Handmade Rubber Bacon", 171m, 7, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 36, new DateTime(2021, 12, 5, 9, 50, 38, 617, DateTimeKind.Utc).AddTicks(3711), false, "Pariatur maiores officiis est. Perspiciatis repellendus accusantium et dolorem magnam consectetur molestiae eaque. Accusantium eius eum ut quia molestiae molestiae fuga eveniet deleniti. Consequuntur tempore voluptatem ratione nihil unde eum perspiciatis. Porro tenetur non ex aut ut consequatur sequi et dolore.", "000-55-9964-019-0", "Unbranded Wooden Shoes", 253m, 7, new DateTime(2021, 12, 5, 13, 1, 2, 993, DateTimeKind.Utc).AddTicks(9133) },
                    { 37, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9963-611-5", "Gorgeous Granite Keyboard", 384m, 8, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 38, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9962-611-5", "Gorgeous Granite Keyboard", 384m, 9, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 39, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9961-611-5", "Gorgeous Granite Keyboard", 384m, 10, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 40, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9960-369-3", "Ergonomic Metal Shirt", 265m, 10, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 41, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9959-968-8", "Licensed Cotton Towels", 367m, 10, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 42, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9958-626-2", "Handmade Rubber Bacon", 171m, 10, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 43, new DateTime(2021, 12, 5, 9, 50, 38, 617, DateTimeKind.Utc).AddTicks(3711), false, "Pariatur maiores officiis est. Perspiciatis repellendus accusantium et dolorem magnam consectetur molestiae eaque. Accusantium eius eum ut quia molestiae molestiae fuga eveniet deleniti. Consequuntur tempore voluptatem ratione nihil unde eum perspiciatis. Porro tenetur non ex aut ut consequatur sequi et dolore.", "000-55-9957-019-0", "Unbranded Wooden Shoes", 253m, 10, new DateTime(2021, 12, 5, 13, 1, 2, 993, DateTimeKind.Utc).AddTicks(9133) },
                    { 44, new DateTime(2023, 6, 12, 13, 49, 31, 600, DateTimeKind.Utc).AddTicks(8701), false, "Impedit quisquam in. Aut vel explicabo dolore architecto consequatur rem nostrum. Nihil ad vel est architecto perspiciatis aut cum minima blanditiis. Voluptatem repudiandae possimus cupiditate.", "906-22-9956-474-3", "Tasty Concrete Computer", 236m, 10, new DateTime(2023, 6, 13, 9, 41, 54, 198, DateTimeKind.Utc).AddTicks(4491) },
                    { 45, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9955-611-5", "Gorgeous Granite Keyboard", 384m, 11, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 46, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9954-369-3", "Ergonomic Metal Shirt", 265m, 11, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 47, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9953-968-8", "Licensed Cotton Towels", 367m, 11, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 48, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9952-626-2", "Handmade Rubber Bacon", 171m, 11, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 49, new DateTime(2021, 12, 5, 9, 50, 38, 617, DateTimeKind.Utc).AddTicks(3711), false, "Pariatur maiores officiis est. Perspiciatis repellendus accusantium et dolorem magnam consectetur molestiae eaque. Accusantium eius eum ut quia molestiae molestiae fuga eveniet deleniti. Consequuntur tempore voluptatem ratione nihil unde eum perspiciatis. Porro tenetur non ex aut ut consequatur sequi et dolore.", "000-55-9951-019-0", "Unbranded Wooden Shoes", 253m, 11, new DateTime(2021, 12, 5, 13, 1, 2, 993, DateTimeKind.Utc).AddTicks(9133) },
                    { 50, new DateTime(2023, 6, 12, 13, 49, 31, 600, DateTimeKind.Utc).AddTicks(8701), false, "Impedit quisquam in. Aut vel explicabo dolore architecto consequatur rem nostrum. Nihil ad vel est architecto perspiciatis aut cum minima blanditiis. Voluptatem repudiandae possimus cupiditate.", "906-22-9950-474-3", "Tasty Concrete Computer", 236m, 11, new DateTime(2023, 6, 13, 9, 41, 54, 198, DateTimeKind.Utc).AddTicks(4491) },
                    { 51, new DateTime(2020, 1, 30, 2, 54, 12, 838, DateTimeKind.Utc).AddTicks(3393), false, "Recusandae dolores commodi qui maiores quia dolores in voluptate. Molestiae voluptatem aliquam eum saepe fuga. Eveniet sunt consequatur ut id at consequuntur. Provident odit voluptatum repellendus maiores non ipsam omnis laboriosam. Quam qui vel consequatur expedita accusamus.", "251-24-9949-855-7", "Small Soft Chips", 339m, 11, new DateTime(2020, 1, 30, 3, 20, 1, 504, DateTimeKind.Utc).AddTicks(2510) },
                    { 52, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9948-611-5", "Gorgeous Granite Keyboard", 384m, 12, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 53, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9947-611-5", "Gorgeous Granite Keyboard", 384m, 13, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 54, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9946-369-3", "Ergonomic Metal Shirt", 265m, 13, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 55, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9945-968-8", "Licensed Cotton Towels", 367m, 13, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 56, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9944-626-2", "Handmade Rubber Bacon", 171m, 13, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 57, new DateTime(2021, 12, 5, 9, 50, 38, 617, DateTimeKind.Utc).AddTicks(3711), false, "Pariatur maiores officiis est. Perspiciatis repellendus accusantium et dolorem magnam consectetur molestiae eaque. Accusantium eius eum ut quia molestiae molestiae fuga eveniet deleniti. Consequuntur tempore voluptatem ratione nihil unde eum perspiciatis. Porro tenetur non ex aut ut consequatur sequi et dolore.", "000-55-9943-019-0", "Unbranded Wooden Shoes", 253m, 13, new DateTime(2021, 12, 5, 13, 1, 2, 993, DateTimeKind.Utc).AddTicks(9133) },
                    { 58, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9942-611-5", "Gorgeous Granite Keyboard", 384m, 14, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 59, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9941-369-3", "Ergonomic Metal Shirt", 265m, 14, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 60, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9940-968-8", "Licensed Cotton Towels", 367m, 14, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 61, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9939-626-2", "Handmade Rubber Bacon", 171m, 14, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 62, new DateTime(2021, 12, 5, 9, 50, 38, 617, DateTimeKind.Utc).AddTicks(3711), false, "Pariatur maiores officiis est. Perspiciatis repellendus accusantium et dolorem magnam consectetur molestiae eaque. Accusantium eius eum ut quia molestiae molestiae fuga eveniet deleniti. Consequuntur tempore voluptatem ratione nihil unde eum perspiciatis. Porro tenetur non ex aut ut consequatur sequi et dolore.", "000-55-9938-019-0", "Unbranded Wooden Shoes", 253m, 14, new DateTime(2021, 12, 5, 13, 1, 2, 993, DateTimeKind.Utc).AddTicks(9133) },
                    { 63, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9937-611-5", "Gorgeous Granite Keyboard", 384m, 15, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 64, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9936-369-3", "Ergonomic Metal Shirt", 265m, 15, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 65, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9935-968-8", "Licensed Cotton Towels", 367m, 15, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 66, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9934-626-2", "Handmade Rubber Bacon", 171m, 15, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 67, new DateTime(2021, 12, 5, 9, 50, 38, 617, DateTimeKind.Utc).AddTicks(3711), false, "Pariatur maiores officiis est. Perspiciatis repellendus accusantium et dolorem magnam consectetur molestiae eaque. Accusantium eius eum ut quia molestiae molestiae fuga eveniet deleniti. Consequuntur tempore voluptatem ratione nihil unde eum perspiciatis. Porro tenetur non ex aut ut consequatur sequi et dolore.", "000-55-9933-019-0", "Unbranded Wooden Shoes", 253m, 15, new DateTime(2021, 12, 5, 13, 1, 2, 993, DateTimeKind.Utc).AddTicks(9133) },
                    { 68, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9932-611-5", "Gorgeous Granite Keyboard", 384m, 16, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 69, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9931-369-3", "Ergonomic Metal Shirt", 265m, 16, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 70, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9930-968-8", "Licensed Cotton Towels", 367m, 16, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 71, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9929-626-2", "Handmade Rubber Bacon", 171m, 16, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 72, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9928-611-5", "Gorgeous Granite Keyboard", 384m, 17, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 73, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9927-369-3", "Ergonomic Metal Shirt", 265m, 17, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 74, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9926-968-8", "Licensed Cotton Towels", 367m, 17, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 75, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9925-626-2", "Handmade Rubber Bacon", 171m, 17, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 76, new DateTime(2021, 12, 5, 9, 50, 38, 617, DateTimeKind.Utc).AddTicks(3711), false, "Pariatur maiores officiis est. Perspiciatis repellendus accusantium et dolorem magnam consectetur molestiae eaque. Accusantium eius eum ut quia molestiae molestiae fuga eveniet deleniti. Consequuntur tempore voluptatem ratione nihil unde eum perspiciatis. Porro tenetur non ex aut ut consequatur sequi et dolore.", "000-55-9924-019-0", "Unbranded Wooden Shoes", 253m, 17, new DateTime(2021, 12, 5, 13, 1, 2, 993, DateTimeKind.Utc).AddTicks(9133) },
                    { 77, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9923-611-5", "Gorgeous Granite Keyboard", 384m, 18, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 78, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9922-369-3", "Ergonomic Metal Shirt", 265m, 18, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 79, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9921-968-8", "Licensed Cotton Towels", 367m, 18, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 80, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9920-626-2", "Handmade Rubber Bacon", 171m, 18, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 81, new DateTime(2021, 12, 5, 9, 50, 38, 617, DateTimeKind.Utc).AddTicks(3711), false, "Pariatur maiores officiis est. Perspiciatis repellendus accusantium et dolorem magnam consectetur molestiae eaque. Accusantium eius eum ut quia molestiae molestiae fuga eveniet deleniti. Consequuntur tempore voluptatem ratione nihil unde eum perspiciatis. Porro tenetur non ex aut ut consequatur sequi et dolore.", "000-55-9919-019-0", "Unbranded Wooden Shoes", 253m, 18, new DateTime(2021, 12, 5, 13, 1, 2, 993, DateTimeKind.Utc).AddTicks(9133) },
                    { 82, new DateTime(2023, 6, 12, 13, 49, 31, 600, DateTimeKind.Utc).AddTicks(8701), false, "Impedit quisquam in. Aut vel explicabo dolore architecto consequatur rem nostrum. Nihil ad vel est architecto perspiciatis aut cum minima blanditiis. Voluptatem repudiandae possimus cupiditate.", "906-22-9918-474-3", "Tasty Concrete Computer", 236m, 18, new DateTime(2023, 6, 13, 9, 41, 54, 198, DateTimeKind.Utc).AddTicks(4491) },
                    { 83, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9917-611-5", "Gorgeous Granite Keyboard", 384m, 19, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 84, new DateTime(2020, 2, 3, 10, 37, 6, 806, DateTimeKind.Utc).AddTicks(5541), false, "Voluptates et reprehenderit laboriosam quod sed cum. Non fugit et similique. Inventore ullam occaecati animi aut ex dolorem et consectetur. Voluptate qui non alias omnis dolorem similique suscipit quod.", "849-29-9916-369-3", "Ergonomic Metal Shirt", 265m, 19, new DateTime(2020, 2, 7, 11, 45, 6, 414, DateTimeKind.Utc).AddTicks(9651) },
                    { 85, new DateTime(2023, 7, 23, 21, 0, 18, 412, DateTimeKind.Utc).AddTicks(2065), false, "Temporibus laudantium cum eaque explicabo tempore porro doloribus. Laborum non fugit sint eaque a omnis est magni nam. Vel fugit consectetur sint quos ut aliquam nemo architecto fuga. Sapiente et dicta autem aut. Nihil nisi iusto odio recusandae nihil autem nulla.", "944-08-9915-968-8", "Licensed Cotton Towels", 367m, 19, new DateTime(2023, 7, 24, 23, 50, 43, 860, DateTimeKind.Utc).AddTicks(6706) },
                    { 86, new DateTime(2020, 1, 24, 6, 58, 40, 51, DateTimeKind.Utc).AddTicks(9708), false, "Repudiandae ex nostrum magnam nobis eum. Vero sed maiores repellendus tempora praesentium ducimus est. Architecto maxime veniam harum eum ab. Ipsa inventore possimus autem cumque eum eveniet.", "900-29-9914-626-2", "Handmade Rubber Bacon", 171m, 19, new DateTime(2020, 1, 28, 15, 54, 54, 202, DateTimeKind.Utc).AddTicks(4765) },
                    { 87, new DateTime(2021, 12, 5, 9, 50, 38, 617, DateTimeKind.Utc).AddTicks(3711), false, "Pariatur maiores officiis est. Perspiciatis repellendus accusantium et dolorem magnam consectetur molestiae eaque. Accusantium eius eum ut quia molestiae molestiae fuga eveniet deleniti. Consequuntur tempore voluptatem ratione nihil unde eum perspiciatis. Porro tenetur non ex aut ut consequatur sequi et dolore.", "000-55-9913-019-0", "Unbranded Wooden Shoes", 253m, 19, new DateTime(2021, 12, 5, 13, 1, 2, 993, DateTimeKind.Utc).AddTicks(9133) },
                    { 88, new DateTime(2023, 6, 12, 13, 49, 31, 600, DateTimeKind.Utc).AddTicks(8701), false, "Impedit quisquam in. Aut vel explicabo dolore architecto consequatur rem nostrum. Nihil ad vel est architecto perspiciatis aut cum minima blanditiis. Voluptatem repudiandae possimus cupiditate.", "906-22-9912-474-3", "Tasty Concrete Computer", 236m, 19, new DateTime(2023, 6, 13, 9, 41, 54, 198, DateTimeKind.Utc).AddTicks(4491) },
                    { 89, new DateTime(2020, 1, 30, 2, 54, 12, 838, DateTimeKind.Utc).AddTicks(3393), false, "Recusandae dolores commodi qui maiores quia dolores in voluptate. Molestiae voluptatem aliquam eum saepe fuga. Eveniet sunt consequatur ut id at consequuntur. Provident odit voluptatum repellendus maiores non ipsam omnis laboriosam. Quam qui vel consequatur expedita accusamus.", "251-24-9911-855-7", "Small Soft Chips", 339m, 19, new DateTime(2020, 1, 30, 3, 20, 1, 504, DateTimeKind.Utc).AddTicks(2510) },
                    { 90, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, "Nisi assumenda sit maxime autem. Temporibus fuga cumque accusamus quidem id voluptatum. Maiores dolores cumque nihil quasi repellendus quibusdam maxime.", "006-74-9910-611-5", "Gorgeous Granite Keyboard", 384m, 20, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) }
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
                table: "Authorship",
                columns: new[] { "Id", "AuthorId", "BookId", "CreatedAt", "Deleted", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 9, 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 2, 10, 2, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 3, 11, 3, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 4, 13, 4, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 5, 14, 5, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 6, 1, 6, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 7, 2, 6, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 8, 9, 7, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 9, 11, 8, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 10, 8, 9, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 11, 11, 10, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 12, 9, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 13, 13, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 14, 11, 13, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 15, 3, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 16, 2, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 17, 6, 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 18, 11, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 19, 12, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 20, 13, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 21, 8, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 22, 10, 19, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 23, 11, 20, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 24, 3, 21, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 25, 14, 22, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 26, 10, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 27, 13, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 28, 5, 25, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 29, 14, 26, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 30, 2, 27, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 31, 7, 28, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 32, 12, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 33, 12, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 34, 13, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 35, 14, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 36, 4, 31, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 37, 5, 31, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 38, 6, 31, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 39, 12, 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 40, 4, 33, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 41, 5, 33, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 42, 11, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 43, 12, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 44, 13, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 45, 4, 35, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 46, 6, 36, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 47, 6, 37, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 48, 11, 38, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 49, 7, 39, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 50, 8, 39, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 51, 1, 40, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 52, 3, 41, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 53, 7, 42, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 54, 8, 42, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 55, 11, 43, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 56, 12, 43, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 57, 13, 43, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 58, 11, 44, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 59, 26, 45, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 60, 27, 45, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 61, 28, 45, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 62, 20, 46, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 63, 3, 47, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 64, 4, 47, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 65, 5, 47, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 66, 23, 48, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 67, 24, 48, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 68, 5, 49, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 69, 6, 50, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 70, 5, 51, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 71, 15, 52, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 72, 7, 53, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 73, 2, 54, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 74, 19, 55, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 75, 16, 56, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 76, 17, 56, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 77, 6, 57, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 78, 29, 58, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 79, 24, 59, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 80, 29, 60, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 81, 19, 61, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 82, 18, 62, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 83, 9, 63, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 84, 19, 64, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 85, 12, 65, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 86, 3, 66, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 87, 4, 66, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 88, 16, 67, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 89, 28, 68, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 90, 2, 69, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 91, 3, 69, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 92, 4, 69, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 93, 5, 70, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 94, 6, 70, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 95, 7, 70, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 96, 10, 71, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 97, 16, 72, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 98, 17, 72, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 99, 18, 73, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 100, 26, 74, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 101, 10, 75, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 102, 10, 76, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 103, 25, 77, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 104, 8, 78, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 105, 2, 79, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 106, 16, 80, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 107, 17, 80, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 108, 10, 81, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 109, 20, 82, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 110, 15, 83, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 111, 14, 84, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 112, 21, 85, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 113, 10, 86, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 114, 25, 87, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 115, 18, 88, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 116, 19, 88, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 117, 12, 89, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 118, 16, 90, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) }
                });

            migrationBuilder.InsertData(
                table: "GenreAssignment",
                columns: new[] { "Id", "BookId", "CreatedAt", "Deleted", "GenreId", "IsPrimary", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 2, 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 3, 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 4, 2, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 1, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 5, 2, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 2, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 6, 2, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 7, 2, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 8, 3, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 9, 4, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 10, 4, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 11, 4, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 12, 4, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 13, 5, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 14, 5, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 15, 6, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 16, 6, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 17, 7, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 18, 7, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 19, 7, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 20, 8, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 21, 8, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 22, 8, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 23, 8, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 24, 9, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 25, 10, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 26, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 27, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 28, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 29, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 30, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 31, 13, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 32, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 1, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 33, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 2, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 34, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 35, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 36, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 37, 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 38, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 39, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 40, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 41, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 42, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 43, 19, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 44, 19, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 45, 19, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 46, 20, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 1, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 47, 21, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 48, 21, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 49, 21, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 50, 21, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 51, 22, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 52, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 53, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 54, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 55, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 56, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 1, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 57, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 2, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 58, 25, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 59, 25, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 60, 26, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 61, 27, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 1, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 62, 27, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 2, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 63, 28, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 64, 28, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 65, 28, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 66, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 67, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 68, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 69, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 70, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 71, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 72, 31, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 73, 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 74, 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 75, 33, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 76, 33, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 77, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 78, 35, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 79, 36, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 80, 36, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 81, 37, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 2, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 82, 37, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 83, 37, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 84, 38, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 1, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 85, 38, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 2, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 86, 38, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 87, 39, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 88, 39, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 89, 39, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 90, 40, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 1, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 91, 41, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 92, 41, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 93, 41, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 94, 42, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 1, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 95, 42, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 2, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 96, 42, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 97, 42, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 98, 43, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 2, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 99, 43, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 100, 43, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 101, 44, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 102, 44, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 103, 44, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 104, 45, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 105, 45, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 106, 45, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 107, 46, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 108, 47, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 109, 47, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 110, 47, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 10, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 111, 48, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 11, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 112, 49, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 12, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 113, 49, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 13, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 114, 49, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 14, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 115, 49, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 15, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 116, 50, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 17, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 117, 50, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 18, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 118, 50, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 19, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 119, 51, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 120, 52, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 19, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 121, 53, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 122, 54, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 19, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 123, 55, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 124, 55, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 10, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 125, 56, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 17, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 126, 57, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 17, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 127, 58, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 15, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 128, 58, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 16, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 129, 58, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 17, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 130, 59, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 11, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 131, 60, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 10, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 132, 60, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 11, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 133, 60, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 12, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 134, 60, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 13, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 135, 61, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 2, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 136, 61, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 137, 61, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 138, 61, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 139, 62, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 15, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 140, 62, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 16, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 141, 62, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 17, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 142, 63, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 11, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 143, 63, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 12, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 144, 63, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 13, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 145, 63, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 14, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 146, 64, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 147, 64, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 148, 64, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 149, 65, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 11, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 150, 65, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 12, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 151, 65, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 13, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 152, 66, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 14, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 153, 66, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 15, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 154, 67, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 16, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 155, 67, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 17, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 156, 67, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 18, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 157, 67, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 19, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 158, 68, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 2, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 159, 68, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 160, 68, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 161, 68, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 5, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 162, 69, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 163, 69, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 164, 69, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 165, 69, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 166, 70, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 11, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 167, 70, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 12, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 168, 71, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 12, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 169, 71, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 13, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 170, 71, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 14, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 171, 71, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 15, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 172, 72, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 173, 73, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 174, 73, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 175, 73, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 176, 74, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 2, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 177, 74, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 178, 74, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 179, 75, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 180, 76, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 13, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 181, 77, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 12, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 182, 78, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 18, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 183, 78, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 19, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 184, 79, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 3, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 185, 79, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 4, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 186, 80, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 187, 80, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 188, 81, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 189, 81, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 190, 82, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 19, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 191, 83, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 192, 83, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 9, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 193, 84, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 14, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 194, 84, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 15, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 195, 84, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 16, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 196, 84, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 17, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 197, 85, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 198, 86, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 199, 87, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 18, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 200, 88, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 16, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 201, 88, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 17, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 202, 88, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 18, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 203, 88, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 19, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 204, 89, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 1, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 205, 90, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 6, true, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 206, 90, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 7, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) },
                    { 207, 90, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 8, false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748) }
                });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "Alt", "BookId", "CreatedAt", "Deleted", "FilePath", "UpdatedAt" },
                values: new object[,]
                {
                    { 61, "Ergonomic Salad", 1, new DateTime(2021, 1, 26, 13, 14, 21, 65, DateTimeKind.Utc).AddTicks(1834), false, "assets/img/example-cover-4.jpg", new DateTime(2021, 1, 30, 10, 21, 46, 134, DateTimeKind.Utc).AddTicks(5408) },
                    { 62, "Rustic Cheese", 2, new DateTime(2020, 8, 3, 4, 48, 26, 928, DateTimeKind.Utc).AddTicks(6248), false, "assets/img/example-cover-4.jpg", new DateTime(2020, 8, 8, 21, 13, 36, 422, DateTimeKind.Utc).AddTicks(1210) },
                    { 63, "Practical Shirt", 3, new DateTime(2020, 11, 28, 4, 5, 14, 324, DateTimeKind.Utc).AddTicks(3396), false, "assets/img/example-cover-2.jpg", new DateTime(2020, 12, 4, 6, 37, 0, 51, DateTimeKind.Utc).AddTicks(2967) },
                    { 64, "Ergonomic Salad", 4, new DateTime(2022, 1, 31, 12, 59, 30, 957, DateTimeKind.Utc).AddTicks(4783), false, "assets/img/example-cover-1.jpg", new DateTime(2022, 2, 4, 1, 50, 59, 987, DateTimeKind.Utc).AddTicks(4960) },
                    { 65, "Practical Bike", 5, new DateTime(2020, 9, 6, 15, 57, 9, 207, DateTimeKind.Utc).AddTicks(1759), false, "assets/img/example-cover-1.jpg", new DateTime(2020, 9, 9, 15, 55, 43, 647, DateTimeKind.Utc).AddTicks(5514) },
                    { 66, "Intelligent Gloves", 6, new DateTime(2023, 9, 28, 13, 16, 34, 784, DateTimeKind.Utc).AddTicks(3133), false, "assets/img/example-cover-4.jpg", new DateTime(2023, 9, 29, 0, 58, 5, 283, DateTimeKind.Utc).AddTicks(1290) },
                    { 67, "Small Salad", 7, new DateTime(2021, 8, 18, 12, 12, 23, 752, DateTimeKind.Utc).AddTicks(4538), false, "assets/img/example-cover-4.jpg", new DateTime(2021, 8, 24, 1, 24, 28, 935, DateTimeKind.Utc).AddTicks(1314) },
                    { 68, "Fantastic Sausages", 8, new DateTime(2022, 10, 5, 8, 12, 4, 330, DateTimeKind.Utc).AddTicks(3973), false, "assets/img/example-cover-3.jpg", new DateTime(2022, 10, 11, 4, 27, 23, 62, DateTimeKind.Utc).AddTicks(8583) },
                    { 69, "Tasty Bike", 9, new DateTime(2022, 8, 8, 18, 37, 0, 834, DateTimeKind.Utc).AddTicks(7364), false, "assets/img/example-cover-1.jpg", new DateTime(2022, 8, 9, 13, 59, 58, 788, DateTimeKind.Utc).AddTicks(2148) },
                    { 70, "Intelligent Hat", 10, new DateTime(2022, 7, 24, 10, 23, 42, 547, DateTimeKind.Utc).AddTicks(4681), false, "assets/img/example-cover-2.jpg", new DateTime(2022, 7, 28, 21, 22, 22, 144, DateTimeKind.Utc).AddTicks(3955) },
                    { 71, "Generic Chicken", 11, new DateTime(2022, 6, 12, 2, 28, 28, 298, DateTimeKind.Utc).AddTicks(3759), false, "assets/img/example-cover-4.jpg", new DateTime(2022, 6, 14, 14, 23, 2, 767, DateTimeKind.Utc).AddTicks(2306) },
                    { 72, "Generic Gloves", 12, new DateTime(2021, 9, 1, 22, 22, 1, 205, DateTimeKind.Utc).AddTicks(5313), false, "assets/img/example-cover-1.jpg", new DateTime(2021, 9, 5, 0, 15, 47, 522, DateTimeKind.Utc).AddTicks(4812) },
                    { 73, "Generic Fish", 13, new DateTime(2020, 10, 3, 13, 1, 39, 830, DateTimeKind.Utc).AddTicks(2454), false, "assets/img/example-cover-2.jpg", new DateTime(2020, 10, 10, 4, 39, 46, 667, DateTimeKind.Utc).AddTicks(5156) },
                    { 74, "Ergonomic Pizza", 14, new DateTime(2023, 7, 28, 7, 26, 56, 971, DateTimeKind.Utc).AddTicks(6751), false, "assets/img/example-cover-2.jpg", new DateTime(2023, 8, 2, 15, 55, 54, 347, DateTimeKind.Utc).AddTicks(1111) },
                    { 75, "Refined Ball", 15, new DateTime(2021, 11, 27, 11, 55, 4, 671, DateTimeKind.Utc).AddTicks(1048), false, "assets/img/example-cover-3.jpg", new DateTime(2021, 11, 30, 20, 15, 18, 243, DateTimeKind.Utc).AddTicks(5881) },
                    { 76, "Intelligent Pants", 16, new DateTime(2021, 12, 14, 11, 8, 24, 855, DateTimeKind.Utc).AddTicks(3102), false, "assets/img/example-cover-1.jpg", new DateTime(2021, 12, 18, 2, 23, 34, 656, DateTimeKind.Utc).AddTicks(9590) },
                    { 77, "Awesome Tuna", 17, new DateTime(2020, 2, 17, 5, 14, 6, 176, DateTimeKind.Utc).AddTicks(4021), false, "assets/img/example-cover-2.jpg", new DateTime(2020, 2, 17, 6, 31, 1, 259, DateTimeKind.Utc).AddTicks(3984) },
                    { 78, "Unbranded Fish", 18, new DateTime(2021, 9, 13, 15, 52, 9, 86, DateTimeKind.Utc).AddTicks(5345), false, "assets/img/example-cover-4.jpg", new DateTime(2021, 9, 17, 6, 32, 1, 80, DateTimeKind.Utc).AddTicks(7195) },
                    { 79, "Rustic Bike", 19, new DateTime(2020, 10, 30, 18, 47, 27, 263, DateTimeKind.Utc).AddTicks(5256), false, "assets/img/example-cover-2.jpg", new DateTime(2020, 11, 6, 13, 55, 35, 442, DateTimeKind.Utc).AddTicks(3086) },
                    { 80, "Fantastic Gloves", 20, new DateTime(2020, 4, 8, 9, 25, 23, 352, DateTimeKind.Utc).AddTicks(2037), false, "assets/img/example-cover-1.jpg", new DateTime(2020, 4, 10, 21, 35, 3, 710, DateTimeKind.Utc).AddTicks(4924) },
                    { 81, "Small Pants", 21, new DateTime(2022, 9, 17, 6, 4, 30, 276, DateTimeKind.Utc).AddTicks(739), false, "assets/img/example-cover-3.jpg", new DateTime(2022, 9, 23, 10, 55, 48, 222, DateTimeKind.Utc).AddTicks(6406) },
                    { 82, "Awesome Ball", 22, new DateTime(2020, 6, 20, 23, 48, 20, 621, DateTimeKind.Utc).AddTicks(7372), false, "assets/img/example-cover-3.jpg", new DateTime(2020, 6, 23, 0, 48, 42, 203, DateTimeKind.Utc).AddTicks(7448) },
                    { 83, "Refined Bacon", 23, new DateTime(2023, 4, 27, 1, 10, 17, 369, DateTimeKind.Utc).AddTicks(6433), false, "assets/img/example-cover-1.jpg", new DateTime(2023, 4, 30, 2, 0, 54, 423, DateTimeKind.Utc).AddTicks(971) },
                    { 84, "Small Car", 24, new DateTime(2020, 7, 18, 14, 40, 37, 995, DateTimeKind.Utc).AddTicks(7058), false, "assets/img/example-cover-2.jpg", new DateTime(2020, 7, 18, 17, 44, 47, 93, DateTimeKind.Utc).AddTicks(4546) },
                    { 85, "Gorgeous Hat", 25, new DateTime(2021, 12, 12, 10, 38, 6, 294, DateTimeKind.Utc).AddTicks(7046), false, "assets/img/example-cover-2.jpg", new DateTime(2021, 12, 13, 8, 52, 2, 370, DateTimeKind.Utc).AddTicks(4993) },
                    { 86, "Unbranded Salad", 26, new DateTime(2021, 8, 17, 11, 19, 35, 797, DateTimeKind.Utc).AddTicks(7988), false, "assets/img/example-cover-3.jpg", new DateTime(2021, 8, 19, 13, 49, 12, 399, DateTimeKind.Utc).AddTicks(4856) },
                    { 87, "Intelligent Bacon", 27, new DateTime(2021, 4, 12, 11, 32, 11, 418, DateTimeKind.Utc).AddTicks(8465), false, "assets/img/example-cover-3.jpg", new DateTime(2021, 4, 12, 15, 26, 53, 945, DateTimeKind.Utc).AddTicks(8483) },
                    { 88, "Unbranded Pants", 28, new DateTime(2020, 6, 17, 3, 15, 50, 342, DateTimeKind.Utc).AddTicks(9095), false, "assets/img/example-cover-3.jpg", new DateTime(2020, 6, 18, 16, 49, 31, 478, DateTimeKind.Utc).AddTicks(5262) },
                    { 89, "Unbranded Salad", 29, new DateTime(2021, 1, 21, 12, 51, 43, 893, DateTimeKind.Utc).AddTicks(8678), false, "assets/img/example-cover-4.jpg", new DateTime(2021, 1, 27, 8, 44, 33, 722, DateTimeKind.Utc).AddTicks(8018) },
                    { 90, "Gorgeous Pants", 30, new DateTime(2022, 12, 13, 13, 57, 24, 205, DateTimeKind.Utc).AddTicks(5891), false, "assets/img/example-cover-1.jpg", new DateTime(2022, 12, 14, 4, 34, 53, 76, DateTimeKind.Utc).AddTicks(5109) },
                    { 91, "Ergonomic Salad", 31, new DateTime(2022, 12, 17, 3, 5, 57, 404, DateTimeKind.Utc).AddTicks(1419), false, "assets/img/example-cover-1.jpg", new DateTime(2022, 12, 19, 18, 38, 52, 151, DateTimeKind.Utc).AddTicks(9762) },
                    { 92, "Unbranded Sausages", 32, new DateTime(2023, 4, 30, 11, 32, 38, 261, DateTimeKind.Utc).AddTicks(2678), false, "assets/img/example-cover-2.jpg", new DateTime(2023, 5, 4, 12, 12, 15, 122, DateTimeKind.Utc).AddTicks(3658) },
                    { 93, "Practical Sausages", 33, new DateTime(2022, 7, 31, 3, 3, 8, 722, DateTimeKind.Utc).AddTicks(4174), false, "assets/img/example-cover-3.jpg", new DateTime(2022, 8, 4, 9, 31, 34, 793, DateTimeKind.Utc).AddTicks(5204) },
                    { 94, "Licensed Car", 34, new DateTime(2023, 6, 16, 23, 27, 19, 476, DateTimeKind.Utc).AddTicks(6560), false, "assets/img/example-cover-2.jpg", new DateTime(2023, 6, 22, 16, 53, 47, 998, DateTimeKind.Utc).AddTicks(1166) },
                    { 95, "Practical Computer", 35, new DateTime(2021, 1, 23, 5, 19, 49, 638, DateTimeKind.Utc).AddTicks(6713), false, "assets/img/example-cover-1.jpg", new DateTime(2021, 1, 26, 7, 10, 34, 150, DateTimeKind.Utc).AddTicks(3711) },
                    { 96, "Small Hat", 36, new DateTime(2022, 1, 14, 12, 39, 42, 802, DateTimeKind.Utc).AddTicks(7476), false, "assets/img/example-cover-4.jpg", new DateTime(2022, 1, 17, 8, 43, 27, 324, DateTimeKind.Utc).AddTicks(4093) },
                    { 97, "Small Towels", 37, new DateTime(2021, 4, 24, 10, 32, 54, 111, DateTimeKind.Utc).AddTicks(5255), false, "assets/img/example-cover-2.jpg", new DateTime(2021, 4, 28, 18, 40, 6, 464, DateTimeKind.Utc).AddTicks(8300) },
                    { 98, "Ergonomic Cheese", 38, new DateTime(2023, 4, 24, 7, 14, 35, 195, DateTimeKind.Utc).AddTicks(907), false, "assets/img/example-cover-2.jpg", new DateTime(2023, 4, 30, 10, 19, 2, 268, DateTimeKind.Utc).AddTicks(6020) },
                    { 99, "Awesome Chips", 39, new DateTime(2023, 7, 18, 21, 53, 55, 77, DateTimeKind.Utc).AddTicks(7621), false, "assets/img/example-cover-2.jpg", new DateTime(2023, 7, 19, 2, 16, 50, 528, DateTimeKind.Utc).AddTicks(1913) },
                    { 100, "Licensed Chicken", 40, new DateTime(2023, 9, 13, 22, 34, 50, 781, DateTimeKind.Utc).AddTicks(5224), false, "assets/img/example-cover-4.jpg", new DateTime(2023, 9, 14, 21, 59, 42, 915, DateTimeKind.Utc).AddTicks(3445) },
                    { 101, "Rustic Ball", 41, new DateTime(2020, 5, 3, 20, 1, 12, 73, DateTimeKind.Utc).AddTicks(8061), false, "assets/img/example-cover-3.jpg", new DateTime(2020, 5, 7, 16, 57, 8, 37, DateTimeKind.Utc).AddTicks(3857) },
                    { 102, "Awesome Soap", 42, new DateTime(2020, 11, 14, 23, 13, 37, 560, DateTimeKind.Utc).AddTicks(1320), false, "assets/img/example-cover-2.jpg", new DateTime(2020, 11, 21, 8, 35, 46, 633, DateTimeKind.Utc).AddTicks(7675) },
                    { 103, "Tasty Salad", 43, new DateTime(2022, 9, 19, 18, 55, 34, 796, DateTimeKind.Utc).AddTicks(1058), false, "assets/img/example-cover-1.jpg", new DateTime(2022, 9, 25, 16, 21, 36, 126, DateTimeKind.Utc).AddTicks(5585) },
                    { 104, "Practical Fish", 44, new DateTime(2021, 12, 2, 11, 4, 11, 415, DateTimeKind.Utc).AddTicks(6468), false, "assets/img/example-cover-4.jpg", new DateTime(2021, 12, 2, 18, 32, 11, 863, DateTimeKind.Utc).AddTicks(5417) },
                    { 165, "Tasty Keyboard", 1, new DateTime(2022, 10, 1, 8, 10, 12, 223, DateTimeKind.Utc).AddTicks(6225), false, "assets/img/example-cover-3.jpg", new DateTime(2022, 10, 3, 13, 6, 22, 294, DateTimeKind.Utc).AddTicks(7767) },
                    { 166, "Gorgeous Ball", 2, new DateTime(2022, 3, 18, 12, 39, 57, 718, DateTimeKind.Utc).AddTicks(6594), false, "assets/img/example-cover-1.jpg", new DateTime(2022, 3, 20, 16, 39, 1, 616, DateTimeKind.Utc).AddTicks(6436) },
                    { 167, "Handmade Fish", 3, new DateTime(2022, 3, 1, 7, 14, 47, 118, DateTimeKind.Utc).AddTicks(5826), false, "assets/img/example-cover-2.jpg", new DateTime(2022, 3, 5, 5, 35, 9, 222, DateTimeKind.Utc).AddTicks(6598) },
                    { 168, "Practical Soap", 4, new DateTime(2022, 5, 18, 5, 57, 21, 100, DateTimeKind.Utc).AddTicks(9322), false, "assets/img/example-cover-4.jpg", new DateTime(2022, 5, 23, 10, 50, 9, 311, DateTimeKind.Utc).AddTicks(4230) },
                    { 169, "Licensed Gloves", 5, new DateTime(2022, 10, 8, 6, 53, 39, 862, DateTimeKind.Utc).AddTicks(7319), false, "assets/img/example-cover-3.jpg", new DateTime(2022, 10, 9, 13, 52, 21, 919, DateTimeKind.Utc).AddTicks(2785) },
                    { 170, "Sleek Chair", 6, new DateTime(2023, 8, 20, 5, 36, 28, 146, DateTimeKind.Utc).AddTicks(3517), false, "assets/img/example-cover-3.jpg", new DateTime(2023, 8, 26, 4, 31, 53, 979, DateTimeKind.Utc).AddTicks(5945) },
                    { 171, "Intelligent Tuna", 7, new DateTime(2021, 4, 1, 2, 33, 50, 763, DateTimeKind.Utc).AddTicks(9374), false, "assets/img/example-cover-1.jpg", new DateTime(2021, 4, 7, 4, 9, 32, 908, DateTimeKind.Utc).AddTicks(4532) },
                    { 172, "Practical Towels", 8, new DateTime(2023, 4, 30, 5, 16, 2, 54, DateTimeKind.Utc).AddTicks(677), false, "assets/img/example-cover-4.jpg", new DateTime(2023, 5, 6, 14, 19, 56, 431, DateTimeKind.Utc).AddTicks(3672) },
                    { 173, "Unbranded Gloves", 9, new DateTime(2023, 1, 13, 22, 18, 36, 489, DateTimeKind.Utc).AddTicks(5223), false, "assets/img/example-cover-3.jpg", new DateTime(2023, 1, 18, 14, 59, 17, 535, DateTimeKind.Utc).AddTicks(3591) },
                    { 174, "Ergonomic Pants", 10, new DateTime(2020, 1, 24, 15, 53, 5, 580, DateTimeKind.Utc).AddTicks(4144), false, "assets/img/example-cover-2.jpg", new DateTime(2020, 1, 26, 11, 41, 48, 879, DateTimeKind.Utc).AddTicks(420) },
                    { 175, "Practical Computer", 11, new DateTime(2023, 9, 13, 13, 21, 19, 207, DateTimeKind.Utc).AddTicks(5143), false, "assets/img/example-cover-1.jpg", new DateTime(2023, 9, 13, 14, 6, 51, 629, DateTimeKind.Utc).AddTicks(3876) },
                    { 176, "Handcrafted Table", 12, new DateTime(2021, 4, 20, 20, 54, 32, 689, DateTimeKind.Utc).AddTicks(2375), false, "assets/img/example-cover-2.jpg", new DateTime(2021, 4, 26, 18, 20, 50, 142, DateTimeKind.Utc).AddTicks(2743) },
                    { 177, "Small Towels", 13, new DateTime(2021, 6, 12, 13, 38, 19, 578, DateTimeKind.Utc).AddTicks(3632), false, "assets/img/example-cover-2.jpg", new DateTime(2021, 6, 17, 18, 52, 58, 439, DateTimeKind.Utc).AddTicks(4402) },
                    { 178, "Generic Bike", 14, new DateTime(2023, 4, 11, 2, 15, 53, 740, DateTimeKind.Utc).AddTicks(9716), false, "assets/img/example-cover-3.jpg", new DateTime(2023, 4, 12, 3, 33, 49, 159, DateTimeKind.Utc).AddTicks(661) },
                    { 179, "Fantastic Bike", 15, new DateTime(2022, 11, 1, 1, 45, 14, 329, DateTimeKind.Utc).AddTicks(9058), false, "assets/img/example-cover-2.jpg", new DateTime(2022, 11, 1, 21, 28, 53, 407, DateTimeKind.Utc).AddTicks(7734) },
                    { 180, "Small Pizza", 16, new DateTime(2021, 7, 19, 4, 16, 35, 94, DateTimeKind.Utc).AddTicks(3750), false, "assets/img/example-cover-4.jpg", new DateTime(2021, 7, 21, 16, 58, 41, 213, DateTimeKind.Utc).AddTicks(4243) },
                    { 181, "Sleek Sausages", 17, new DateTime(2020, 6, 11, 9, 11, 47, 612, DateTimeKind.Utc).AddTicks(9546), false, "assets/img/example-cover-1.jpg", new DateTime(2020, 6, 13, 20, 17, 18, 706, DateTimeKind.Utc).AddTicks(610) },
                    { 182, "Handmade Shoes", 18, new DateTime(2021, 6, 15, 9, 55, 17, 681, DateTimeKind.Utc).AddTicks(8403), false, "assets/img/example-cover-4.jpg", new DateTime(2021, 6, 17, 6, 11, 7, 234, DateTimeKind.Utc).AddTicks(5727) },
                    { 183, "Practical Shirt", 19, new DateTime(2020, 4, 26, 23, 9, 12, 551, DateTimeKind.Utc).AddTicks(3501), false, "assets/img/example-cover-3.jpg", new DateTime(2020, 4, 30, 9, 36, 21, 491, DateTimeKind.Utc).AddTicks(9454) },
                    { 184, "Sleek Chips", 20, new DateTime(2022, 2, 19, 10, 36, 8, 208, DateTimeKind.Utc).AddTicks(3203), false, "assets/img/example-cover-1.jpg", new DateTime(2022, 2, 20, 16, 14, 28, 138, DateTimeKind.Utc).AddTicks(4552) },
                    { 185, "Incredible Shirt", 21, new DateTime(2020, 8, 10, 1, 58, 53, 877, DateTimeKind.Utc).AddTicks(7844), false, "assets/img/example-cover-3.jpg", new DateTime(2020, 8, 10, 2, 13, 59, 410, DateTimeKind.Utc).AddTicks(1091) },
                    { 186, "Awesome Bacon", 22, new DateTime(2022, 2, 1, 4, 24, 56, 239, DateTimeKind.Utc).AddTicks(720), false, "assets/img/example-cover-3.jpg", new DateTime(2022, 2, 1, 7, 13, 16, 738, DateTimeKind.Utc).AddTicks(1836) },
                    { 187, "Small Gloves", 23, new DateTime(2022, 9, 6, 14, 51, 26, 246, DateTimeKind.Utc).AddTicks(3843), false, "assets/img/example-cover-4.jpg", new DateTime(2022, 9, 9, 18, 7, 50, 82, DateTimeKind.Utc).AddTicks(8961) },
                    { 188, "Small Sausages", 24, new DateTime(2020, 9, 28, 2, 10, 16, 616, DateTimeKind.Utc).AddTicks(4673), false, "assets/img/example-cover-4.jpg", new DateTime(2020, 10, 3, 22, 0, 17, 983, DateTimeKind.Utc).AddTicks(5912) },
                    { 189, "Handmade Salad", 25, new DateTime(2023, 5, 30, 7, 42, 41, 308, DateTimeKind.Utc).AddTicks(6979), false, "assets/img/example-cover-1.jpg", new DateTime(2023, 6, 1, 0, 26, 23, 57, DateTimeKind.Utc).AddTicks(348) },
                    { 190, "Small Tuna", 26, new DateTime(2021, 12, 11, 2, 26, 47, 433, DateTimeKind.Utc).AddTicks(3828), false, "assets/img/example-cover-2.jpg", new DateTime(2021, 12, 17, 3, 13, 14, 316, DateTimeKind.Utc).AddTicks(7189) },
                    { 191, "Fantastic Pizza", 27, new DateTime(2020, 8, 31, 21, 55, 49, 652, DateTimeKind.Utc).AddTicks(1960), false, "assets/img/example-cover-4.jpg", new DateTime(2020, 9, 1, 7, 20, 15, 302, DateTimeKind.Utc).AddTicks(773) },
                    { 192, "Handmade Table", 28, new DateTime(2023, 3, 8, 20, 32, 37, 825, DateTimeKind.Utc).AddTicks(8799), false, "assets/img/example-cover-2.jpg", new DateTime(2023, 3, 8, 22, 1, 24, 756, DateTimeKind.Utc).AddTicks(7152) },
                    { 193, "Intelligent Mouse", 29, new DateTime(2021, 3, 7, 1, 12, 12, 176, DateTimeKind.Utc).AddTicks(4236), false, "assets/img/example-cover-2.jpg", new DateTime(2021, 3, 10, 15, 16, 33, 824, DateTimeKind.Utc).AddTicks(3273) },
                    { 194, "Awesome Shoes", 30, new DateTime(2022, 6, 7, 18, 8, 57, 404, DateTimeKind.Utc).AddTicks(8403), false, "assets/img/example-cover-2.jpg", new DateTime(2022, 6, 8, 13, 21, 29, 9, DateTimeKind.Utc).AddTicks(7142) },
                    { 195, "Generic Towels", 31, new DateTime(2022, 6, 4, 14, 39, 45, 119, DateTimeKind.Utc).AddTicks(6296), false, "assets/img/example-cover-2.jpg", new DateTime(2022, 6, 8, 8, 30, 55, 905, DateTimeKind.Utc).AddTicks(5918) },
                    { 196, "Awesome Bike", 32, new DateTime(2021, 2, 18, 5, 56, 29, 640, DateTimeKind.Utc).AddTicks(7808), false, "assets/img/example-cover-3.jpg", new DateTime(2021, 2, 20, 10, 55, 54, 182, DateTimeKind.Utc).AddTicks(4554) },
                    { 197, "Sleek Computer", 33, new DateTime(2020, 5, 6, 1, 21, 46, 330, DateTimeKind.Utc).AddTicks(588), false, "assets/img/example-cover-4.jpg", new DateTime(2020, 5, 10, 17, 7, 29, 661, DateTimeKind.Utc).AddTicks(8156) },
                    { 198, "Fantastic Fish", 34, new DateTime(2023, 6, 7, 20, 2, 51, 495, DateTimeKind.Utc).AddTicks(331), false, "assets/img/example-cover-3.jpg", new DateTime(2023, 6, 9, 14, 31, 7, 206, DateTimeKind.Utc).AddTicks(1239) },
                    { 199, "Sleek Pants", 35, new DateTime(2022, 11, 7, 16, 7, 55, 84, DateTimeKind.Utc).AddTicks(3006), false, "assets/img/example-cover-1.jpg", new DateTime(2022, 11, 10, 12, 21, 29, 521, DateTimeKind.Utc).AddTicks(8133) },
                    { 200, "Fantastic Keyboard", 36, new DateTime(2020, 4, 25, 16, 40, 5, 154, DateTimeKind.Utc).AddTicks(2994), false, "assets/img/example-cover-2.jpg", new DateTime(2020, 5, 1, 6, 2, 46, 256, DateTimeKind.Utc).AddTicks(5616) },
                    { 201, "Handcrafted Ball", 37, new DateTime(2020, 7, 22, 23, 59, 6, 835, DateTimeKind.Utc).AddTicks(4121), false, "assets/img/example-cover-1.jpg", new DateTime(2020, 7, 29, 0, 41, 17, 629, DateTimeKind.Utc).AddTicks(1293) },
                    { 202, "Gorgeous Salad", 38, new DateTime(2022, 7, 31, 19, 57, 39, 453, DateTimeKind.Utc).AddTicks(9575), false, "assets/img/example-cover-3.jpg", new DateTime(2022, 8, 4, 18, 22, 12, 547, DateTimeKind.Utc).AddTicks(8624) },
                    { 203, "Intelligent Chicken", 39, new DateTime(2020, 2, 1, 20, 12, 3, 788, DateTimeKind.Utc).AddTicks(8794), false, "assets/img/example-cover-2.jpg", new DateTime(2020, 2, 5, 17, 6, 10, 384, DateTimeKind.Utc).AddTicks(6354) },
                    { 204, "Refined Cheese", 40, new DateTime(2022, 2, 26, 10, 26, 2, 466, DateTimeKind.Utc).AddTicks(11), false, "assets/img/example-cover-3.jpg", new DateTime(2022, 3, 1, 11, 45, 50, 474, DateTimeKind.Utc).AddTicks(5531) },
                    { 205, "Small Bacon", 41, new DateTime(2022, 9, 7, 2, 58, 42, 91, DateTimeKind.Utc).AddTicks(4354), false, "assets/img/example-cover-2.jpg", new DateTime(2022, 9, 8, 11, 17, 35, 162, DateTimeKind.Utc).AddTicks(6052) },
                    { 206, "Incredible Salad", 42, new DateTime(2022, 4, 3, 18, 10, 45, 393, DateTimeKind.Utc).AddTicks(1100), false, "assets/img/example-cover-2.jpg", new DateTime(2022, 4, 7, 0, 24, 19, 411, DateTimeKind.Utc).AddTicks(9600) },
                    { 207, "Rustic Pizza", 43, new DateTime(2020, 10, 10, 17, 53, 33, 916, DateTimeKind.Utc).AddTicks(5076), false, "assets/img/example-cover-1.jpg", new DateTime(2020, 10, 15, 7, 25, 26, 738, DateTimeKind.Utc).AddTicks(8916) },
                    { 208, "Intelligent Keyboard", 44, new DateTime(2022, 10, 27, 17, 29, 8, 345, DateTimeKind.Utc).AddTicks(5787), false, "assets/img/example-cover-1.jpg", new DateTime(2022, 10, 28, 7, 32, 55, 36, DateTimeKind.Utc).AddTicks(6009) },
                    { 209, "Ergonomic Shirt", 45, new DateTime(2023, 8, 6, 2, 12, 1, 295, DateTimeKind.Utc).AddTicks(7628), false, "assets/img/example-cover-4.jpg", new DateTime(2023, 8, 10, 9, 9, 32, 900, DateTimeKind.Utc).AddTicks(8307) },
                    { 210, "Awesome Bacon", 46, new DateTime(2021, 8, 18, 2, 45, 35, 172, DateTimeKind.Utc).AddTicks(1467), false, "assets/img/example-cover-4.jpg", new DateTime(2021, 8, 19, 9, 1, 48, 807, DateTimeKind.Utc).AddTicks(1095) },
                    { 211, "Gorgeous Computer", 47, new DateTime(2021, 4, 9, 1, 58, 33, 745, DateTimeKind.Utc).AddTicks(7672), false, "assets/img/example-cover-2.jpg", new DateTime(2021, 4, 15, 1, 53, 43, 865, DateTimeKind.Utc).AddTicks(7059) },
                    { 212, "Awesome Chicken", 48, new DateTime(2023, 12, 3, 10, 34, 15, 978, DateTimeKind.Utc).AddTicks(1103), false, "assets/img/example-cover-2.jpg", new DateTime(2023, 12, 9, 9, 33, 54, 757, DateTimeKind.Utc).AddTicks(9595) },
                    { 213, "Refined Tuna", 49, new DateTime(2023, 9, 11, 13, 11, 53, 967, DateTimeKind.Utc).AddTicks(876), false, "assets/img/example-cover-3.jpg", new DateTime(2023, 9, 13, 3, 14, 5, 420, DateTimeKind.Utc).AddTicks(8473) },
                    { 214, "Rustic Chips", 50, new DateTime(2021, 5, 7, 4, 3, 43, 994, DateTimeKind.Utc).AddTicks(3125), false, "assets/img/example-cover-4.jpg", new DateTime(2021, 5, 9, 13, 10, 11, 462, DateTimeKind.Utc).AddTicks(3931) },
                    { 215, "Gorgeous Shoes", 51, new DateTime(2021, 7, 7, 7, 5, 34, 125, DateTimeKind.Utc).AddTicks(4443), false, "assets/img/example-cover-1.jpg", new DateTime(2021, 7, 8, 4, 57, 25, 947, DateTimeKind.Utc).AddTicks(5482) },
                    { 216, "Awesome Computer", 52, new DateTime(2022, 12, 10, 7, 57, 39, 280, DateTimeKind.Utc).AddTicks(2911), false, "assets/img/example-cover-2.jpg", new DateTime(2022, 12, 17, 4, 47, 26, 830, DateTimeKind.Utc).AddTicks(2986) },
                    { 217, "Ergonomic Chicken", 53, new DateTime(2021, 10, 2, 5, 55, 44, 831, DateTimeKind.Utc).AddTicks(862), false, "assets/img/example-cover-4.jpg", new DateTime(2021, 10, 5, 21, 45, 55, 405, DateTimeKind.Utc).AddTicks(1272) },
                    { 218, "Handmade Soap", 54, new DateTime(2020, 6, 15, 19, 28, 0, 746, DateTimeKind.Utc).AddTicks(7266), false, "assets/img/example-cover-1.jpg", new DateTime(2020, 6, 16, 4, 31, 56, 312, DateTimeKind.Utc).AddTicks(7544) },
                    { 219, "Generic Keyboard", 55, new DateTime(2021, 12, 10, 8, 42, 2, 608, DateTimeKind.Utc).AddTicks(4736), false, "assets/img/example-cover-4.jpg", new DateTime(2021, 12, 13, 22, 10, 37, 685, DateTimeKind.Utc).AddTicks(2795) },
                    { 220, "Unbranded Shoes", 56, new DateTime(2020, 4, 11, 16, 13, 14, 346, DateTimeKind.Utc).AddTicks(7010), false, "assets/img/example-cover-1.jpg", new DateTime(2020, 4, 16, 19, 38, 56, 397, DateTimeKind.Utc).AddTicks(9282) },
                    { 221, "Small Chicken", 57, new DateTime(2020, 2, 27, 14, 42, 48, 821, DateTimeKind.Utc).AddTicks(4698), false, "assets/img/example-cover-4.jpg", new DateTime(2020, 3, 3, 20, 48, 22, 480, DateTimeKind.Utc).AddTicks(605) },
                    { 222, "Awesome Bacon", 58, new DateTime(2023, 8, 28, 8, 0, 58, 134, DateTimeKind.Utc).AddTicks(3726), false, "assets/img/example-cover-4.jpg", new DateTime(2023, 9, 3, 1, 40, 20, 632, DateTimeKind.Utc).AddTicks(2430) },
                    { 223, "Tasty Chips", 59, new DateTime(2021, 4, 29, 10, 56, 56, 749, DateTimeKind.Utc).AddTicks(8489), false, "assets/img/example-cover-1.jpg", new DateTime(2021, 4, 30, 2, 55, 32, 982, DateTimeKind.Utc).AddTicks(607) },
                    { 224, "Generic Bacon", 60, new DateTime(2022, 12, 21, 10, 11, 13, 550, DateTimeKind.Utc).AddTicks(3233), false, "assets/img/example-cover-4.jpg", new DateTime(2022, 12, 22, 0, 44, 41, 563, DateTimeKind.Utc).AddTicks(6900) },
                    { 225, "Rustic Soap", 61, new DateTime(2022, 2, 16, 21, 34, 25, 918, DateTimeKind.Utc).AddTicks(6636), false, "assets/img/example-cover-1.jpg", new DateTime(2022, 2, 23, 5, 35, 7, 686, DateTimeKind.Utc).AddTicks(6795) },
                    { 226, "Intelligent Sausages", 62, new DateTime(2023, 2, 28, 4, 10, 34, 883, DateTimeKind.Utc).AddTicks(1321), false, "assets/img/example-cover-3.jpg", new DateTime(2023, 3, 1, 18, 27, 38, 816, DateTimeKind.Utc).AddTicks(9839) },
                    { 227, "Intelligent Gloves", 63, new DateTime(2020, 12, 31, 11, 3, 17, 139, DateTimeKind.Utc).AddTicks(7794), false, "assets/img/example-cover-1.jpg", new DateTime(2021, 1, 6, 20, 35, 32, 510, DateTimeKind.Utc).AddTicks(3882) },
                    { 228, "Tasty Table", 64, new DateTime(2021, 2, 6, 10, 54, 34, 75, DateTimeKind.Utc).AddTicks(3461), false, "assets/img/example-cover-1.jpg", new DateTime(2021, 2, 10, 21, 24, 15, 46, DateTimeKind.Utc).AddTicks(1770) },
                    { 229, "Awesome Chips", 65, new DateTime(2023, 8, 18, 3, 9, 9, 5, DateTimeKind.Utc).AddTicks(9593), false, "assets/img/example-cover-4.jpg", new DateTime(2023, 8, 25, 0, 38, 50, 718, DateTimeKind.Utc).AddTicks(1578) },
                    { 230, "Awesome Pants", 66, new DateTime(2021, 7, 10, 23, 47, 21, 981, DateTimeKind.Utc).AddTicks(9426), false, "assets/img/example-cover-2.jpg", new DateTime(2021, 7, 14, 2, 15, 44, 826, DateTimeKind.Utc).AddTicks(4354) },
                    { 231, "Awesome Mouse", 67, new DateTime(2022, 12, 4, 4, 25, 52, 539, DateTimeKind.Utc).AddTicks(9133), false, "assets/img/example-cover-3.jpg", new DateTime(2022, 12, 4, 22, 22, 58, 866, DateTimeKind.Utc).AddTicks(8963) },
                    { 232, "Handmade Tuna", 68, new DateTime(2022, 9, 14, 2, 34, 53, 949, DateTimeKind.Utc).AddTicks(5935), false, "assets/img/example-cover-3.jpg", new DateTime(2022, 9, 20, 17, 58, 12, 636, DateTimeKind.Utc).AddTicks(2995) },
                    { 233, "Refined Mouse", 69, new DateTime(2021, 3, 30, 16, 49, 32, 35, DateTimeKind.Utc).AddTicks(5942), false, "assets/img/example-cover-3.jpg", new DateTime(2021, 4, 3, 18, 53, 35, 589, DateTimeKind.Utc).AddTicks(1884) },
                    { 234, "Awesome Shoes", 70, new DateTime(2020, 11, 21, 22, 27, 18, 522, DateTimeKind.Utc).AddTicks(2975), false, "assets/img/example-cover-1.jpg", new DateTime(2020, 11, 26, 7, 54, 58, 321, DateTimeKind.Utc).AddTicks(7595) },
                    { 235, "Sleek Ball", 71, new DateTime(2021, 5, 3, 13, 10, 23, 268, DateTimeKind.Utc).AddTicks(9676), false, "assets/img/example-cover-4.jpg", new DateTime(2021, 5, 5, 18, 17, 20, 276, DateTimeKind.Utc).AddTicks(8665) },
                    { 236, "Generic Computer", 72, new DateTime(2020, 1, 3, 1, 42, 55, 203, DateTimeKind.Utc).AddTicks(1206), false, "assets/img/example-cover-3.jpg", new DateTime(2020, 1, 8, 1, 45, 59, 836, DateTimeKind.Utc).AddTicks(3176) },
                    { 237, "Sleek Chips", 73, new DateTime(2023, 8, 21, 7, 25, 0, 423, DateTimeKind.Utc).AddTicks(8462), false, "assets/img/example-cover-3.jpg", new DateTime(2023, 8, 26, 12, 52, 30, 138, DateTimeKind.Utc).AddTicks(3163) },
                    { 238, "Sleek Gloves", 74, new DateTime(2022, 6, 18, 8, 28, 28, 310, DateTimeKind.Utc).AddTicks(133), false, "assets/img/example-cover-1.jpg", new DateTime(2022, 6, 20, 7, 52, 16, 964, DateTimeKind.Utc).AddTicks(7992) },
                    { 239, "Ergonomic Car", 75, new DateTime(2020, 11, 4, 0, 58, 53, 180, DateTimeKind.Utc).AddTicks(328), false, "assets/img/example-cover-3.jpg", new DateTime(2020, 11, 6, 18, 48, 28, 600, DateTimeKind.Utc).AddTicks(1070) },
                    { 240, "Refined Shirt", 76, new DateTime(2022, 6, 14, 17, 34, 21, 794, DateTimeKind.Utc).AddTicks(5727), false, "assets/img/example-cover-1.jpg", new DateTime(2022, 6, 18, 13, 8, 54, 205, DateTimeKind.Utc).AddTicks(5601) },
                    { 241, "Practical Chips", 77, new DateTime(2023, 10, 25, 7, 55, 22, 790, DateTimeKind.Utc).AddTicks(8282), false, "assets/img/example-cover-1.jpg", new DateTime(2023, 10, 25, 12, 25, 27, 208, DateTimeKind.Utc).AddTicks(1121) },
                    { 242, "Handcrafted Cheese", 78, new DateTime(2023, 5, 1, 13, 53, 7, 727, DateTimeKind.Utc).AddTicks(1572), false, "assets/img/example-cover-4.jpg", new DateTime(2023, 5, 4, 12, 53, 20, 816, DateTimeKind.Utc).AddTicks(6574) },
                    { 243, "Fantastic Fish", 79, new DateTime(2022, 9, 17, 14, 52, 19, 858, DateTimeKind.Utc).AddTicks(3244), false, "assets/img/example-cover-2.jpg", new DateTime(2022, 9, 18, 10, 43, 34, 921, DateTimeKind.Utc).AddTicks(6891) },
                    { 244, "Handcrafted Chicken", 80, new DateTime(2023, 9, 25, 22, 44, 10, 115, DateTimeKind.Utc).AddTicks(4834), false, "assets/img/example-cover-2.jpg", new DateTime(2023, 9, 30, 2, 14, 22, 768, DateTimeKind.Utc).AddTicks(5823) },
                    { 245, "Fantastic Chicken", 81, new DateTime(2023, 3, 15, 2, 41, 23, 630, DateTimeKind.Utc).AddTicks(791), false, "assets/img/example-cover-4.jpg", new DateTime(2023, 3, 16, 1, 33, 32, 801, DateTimeKind.Utc).AddTicks(3429) },
                    { 246, "Gorgeous Towels", 82, new DateTime(2023, 8, 5, 7, 9, 26, 997, DateTimeKind.Utc).AddTicks(9290), false, "assets/img/example-cover-2.jpg", new DateTime(2023, 8, 11, 4, 24, 44, 325, DateTimeKind.Utc).AddTicks(6786) },
                    { 247, "Small Fish", 83, new DateTime(2022, 10, 17, 12, 29, 36, 319, DateTimeKind.Utc).AddTicks(8570), false, "assets/img/example-cover-1.jpg", new DateTime(2022, 10, 22, 23, 14, 48, 918, DateTimeKind.Utc).AddTicks(4253) },
                    { 248, "Small Towels", 84, new DateTime(2022, 4, 22, 23, 49, 16, 3, DateTimeKind.Utc).AddTicks(3721), false, "assets/img/example-cover-3.jpg", new DateTime(2022, 4, 26, 22, 33, 23, 721, DateTimeKind.Utc).AddTicks(411) },
                    { 249, "Practical Bacon", 85, new DateTime(2020, 10, 20, 14, 33, 49, 344, DateTimeKind.Utc).AddTicks(5325), false, "assets/img/example-cover-1.jpg", new DateTime(2020, 10, 23, 21, 17, 55, 196, DateTimeKind.Utc).AddTicks(6983) },
                    { 250, "Small Ball", 86, new DateTime(2023, 8, 15, 0, 25, 32, 899, DateTimeKind.Utc).AddTicks(3909), false, "assets/img/example-cover-3.jpg", new DateTime(2023, 8, 18, 16, 24, 30, 46, DateTimeKind.Utc).AddTicks(3153) },
                    { 251, "Ergonomic Car", 87, new DateTime(2021, 2, 6, 18, 41, 40, 494, DateTimeKind.Utc).AddTicks(1330), false, "assets/img/example-cover-4.jpg", new DateTime(2021, 2, 10, 5, 15, 53, 956, DateTimeKind.Utc).AddTicks(8677) },
                    { 252, "Awesome Tuna", 88, new DateTime(2022, 4, 30, 3, 31, 40, 957, DateTimeKind.Utc).AddTicks(2669), false, "assets/img/example-cover-3.jpg", new DateTime(2022, 5, 4, 23, 18, 13, 434, DateTimeKind.Utc).AddTicks(6366) },
                    { 253, "Tasty Table", 89, new DateTime(2022, 4, 20, 9, 7, 52, 81, DateTimeKind.Utc).AddTicks(2206), false, "assets/img/example-cover-4.jpg", new DateTime(2022, 4, 24, 3, 28, 28, 219, DateTimeKind.Utc).AddTicks(244) },
                    { 254, "Generic Bike", 90, new DateTime(2023, 12, 27, 7, 58, 27, 994, DateTimeKind.Utc).AddTicks(1690), false, "assets/img/example-cover-3.jpg", new DateTime(2024, 1, 1, 17, 30, 51, 62, DateTimeKind.Utc).AddTicks(6640) }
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

            migrationBuilder.InsertData(
                table: "Ratings",
                columns: new[] { "Id", "BookId", "CreatedAt", "Deleted", "StarRating", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 13 },
                    { 2, 2, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 8 },
                    { 3, 3, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 14 },
                    { 4, 3, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 14 },
                    { 5, 3, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 14 },
                    { 6, 4, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 6 },
                    { 7, 4, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 6 },
                    { 8, 4, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 6 },
                    { 9, 5, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 6 },
                    { 10, 5, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 6 },
                    { 11, 6, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 10 },
                    { 12, 6, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 10 },
                    { 13, 7, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 3 },
                    { 14, 7, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 3 },
                    { 15, 8, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 3 },
                    { 16, 8, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 3 },
                    { 17, 8, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 3 },
                    { 18, 9, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 11 },
                    { 19, 10, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 13 },
                    { 20, 10, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 13 },
                    { 21, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 9 },
                    { 22, 11, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 9 },
                    { 23, 11, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 9 },
                    { 24, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 4 },
                    { 25, 12, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 4 },
                    { 26, 13, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 4 },
                    { 27, 13, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 4 },
                    { 28, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 7 },
                    { 29, 14, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 7 },
                    { 30, 14, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 7 },
                    { 31, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 8 },
                    { 32, 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 8 },
                    { 33, 16, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 8 },
                    { 34, 16, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 8 },
                    { 35, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 8 },
                    { 36, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 9 },
                    { 37, 19, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 4 },
                    { 38, 20, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 15 },
                    { 39, 20, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 15 },
                    { 40, 20, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 15 },
                    { 41, 21, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 8 },
                    { 42, 21, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 8 },
                    { 43, 22, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 2 },
                    { 44, 22, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 2 },
                    { 45, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 12 },
                    { 46, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 14 },
                    { 47, 25, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 14 },
                    { 48, 26, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 12 },
                    { 49, 27, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 3 },
                    { 50, 27, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 3 },
                    { 51, 27, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 3 },
                    { 52, 28, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 5 },
                    { 53, 28, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 5 },
                    { 54, 28, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 5 },
                    { 55, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 9 },
                    { 56, 29, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 9 },
                    { 57, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 8 },
                    { 58, 30, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 8 },
                    { 59, 31, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 8 },
                    { 60, 31, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 8 },
                    { 61, 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 3 },
                    { 62, 32, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 3 },
                    { 63, 32, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 3 },
                    { 64, 33, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 11 },
                    { 65, 33, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 11 },
                    { 66, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 13 },
                    { 67, 35, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 2 },
                    { 68, 36, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 14 },
                    { 69, 37, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 15 },
                    { 70, 37, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 15 },
                    { 71, 37, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 15 },
                    { 72, 38, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 4 },
                    { 73, 38, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 4 },
                    { 74, 38, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 4 },
                    { 75, 39, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 12 },
                    { 76, 39, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 12 },
                    { 77, 40, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 1 },
                    { 78, 40, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 1 },
                    { 79, 40, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 1 },
                    { 80, 41, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 9 },
                    { 81, 41, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 9 },
                    { 82, 41, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 9 },
                    { 83, 42, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 7 },
                    { 84, 43, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 5 },
                    { 85, 44, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 12 },
                    { 86, 44, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 12 },
                    { 87, 44, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 12 },
                    { 88, 1, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 18 },
                    { 89, 2, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 3 },
                    { 90, 3, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 6 },
                    { 91, 3, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 6 },
                    { 92, 4, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 4 },
                    { 93, 4, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 4 },
                    { 94, 5, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 1 },
                    { 95, 6, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 1 },
                    { 96, 6, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 1 },
                    { 97, 6, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 1 },
                    { 98, 7, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 4 },
                    { 99, 7, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 4 },
                    { 100, 7, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 4 },
                    { 101, 8, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 6 },
                    { 102, 8, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 6 },
                    { 103, 8, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 6 },
                    { 104, 9, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 20 },
                    { 105, 9, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 20 },
                    { 106, 9, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 20 },
                    { 107, 10, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 30 },
                    { 108, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 21 },
                    { 109, 11, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 21 },
                    { 110, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 4 },
                    { 111, 12, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 4 },
                    { 112, 12, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 4 },
                    { 113, 13, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 22 },
                    { 114, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 5 },
                    { 115, 14, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 5 },
                    { 116, 15, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 6 },
                    { 117, 16, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 13 },
                    { 118, 16, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 13 },
                    { 119, 16, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 13 },
                    { 120, 17, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 21 },
                    { 121, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 26 },
                    { 122, 19, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 6 },
                    { 123, 20, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 7 },
                    { 124, 21, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 11 },
                    { 125, 21, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 11 },
                    { 126, 21, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 11 },
                    { 127, 22, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 1 },
                    { 128, 22, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 1 },
                    { 129, 23, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 15 },
                    { 130, 23, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 15 },
                    { 131, 23, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 15 },
                    { 132, 24, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 19 },
                    { 133, 24, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 19 },
                    { 134, 25, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 5 },
                    { 135, 26, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 22 },
                    { 136, 27, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 1 },
                    { 137, 28, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 4 },
                    { 138, 28, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 4 },
                    { 139, 28, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 4 },
                    { 140, 29, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 3 },
                    { 141, 29, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 3 },
                    { 142, 30, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 22 },
                    { 143, 31, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 25 },
                    { 144, 31, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 25 },
                    { 145, 32, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 27 },
                    { 146, 32, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 27 },
                    { 147, 32, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 27 },
                    { 148, 33, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 16 },
                    { 149, 33, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 16 },
                    { 150, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 2 },
                    { 151, 34, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 2 },
                    { 152, 35, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 19 },
                    { 153, 35, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 19 },
                    { 154, 36, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 3 },
                    { 155, 36, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 3 },
                    { 156, 37, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 26 },
                    { 157, 38, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 7 },
                    { 158, 38, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 7 },
                    { 159, 39, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 30 },
                    { 160, 40, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 8 },
                    { 161, 40, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 8 },
                    { 162, 40, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 8 },
                    { 163, 41, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 22 },
                    { 164, 41, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 22 },
                    { 165, 42, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 3 },
                    { 166, 42, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 3 },
                    { 167, 42, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 3 },
                    { 168, 43, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 7 },
                    { 169, 43, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 7 },
                    { 170, 43, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 7 },
                    { 171, 44, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 21 },
                    { 172, 45, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 16 },
                    { 173, 45, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 16 },
                    { 174, 45, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 16 },
                    { 175, 46, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 11 },
                    { 176, 47, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 29 },
                    { 177, 48, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 6 },
                    { 178, 49, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 2 },
                    { 179, 49, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 2 },
                    { 180, 50, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 24 },
                    { 181, 51, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 18 },
                    { 182, 51, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 18 },
                    { 183, 52, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 29 },
                    { 184, 53, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 12 },
                    { 185, 54, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 21 },
                    { 186, 55, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 27 },
                    { 187, 55, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 27 },
                    { 188, 56, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 18 },
                    { 189, 57, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 28 },
                    { 190, 58, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 20 },
                    { 191, 58, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 20 },
                    { 192, 58, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 20 },
                    { 193, 59, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 16 },
                    { 194, 59, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 16 },
                    { 195, 59, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 16 },
                    { 196, 60, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 16 },
                    { 197, 60, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 16 },
                    { 198, 60, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 16 },
                    { 199, 61, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 13 },
                    { 200, 62, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 18 },
                    { 201, 62, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 18 },
                    { 202, 63, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 17 },
                    { 203, 63, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 17 },
                    { 204, 63, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 17 },
                    { 205, 64, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 5 },
                    { 206, 64, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 5 },
                    { 207, 65, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 28 },
                    { 208, 65, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 28 },
                    { 209, 65, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 28 },
                    { 210, 66, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 21 },
                    { 211, 67, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 5 },
                    { 212, 67, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 5 },
                    { 213, 67, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 5 },
                    { 214, 68, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 4 },
                    { 215, 68, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 4 },
                    { 216, 68, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 4 },
                    { 217, 69, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 25 },
                    { 218, 70, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 9 },
                    { 219, 70, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 9 },
                    { 220, 70, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 9 },
                    { 221, 71, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 7 },
                    { 222, 71, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 7 },
                    { 223, 71, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 7 },
                    { 224, 72, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 5 },
                    { 225, 72, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 5 },
                    { 226, 73, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 2 },
                    { 227, 73, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 2 },
                    { 228, 74, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 12 },
                    { 229, 75, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 17 },
                    { 230, 76, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 25 },
                    { 231, 76, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 25 },
                    { 232, 76, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 25 },
                    { 233, 77, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 26 },
                    { 234, 78, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 8 },
                    { 235, 79, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 7 },
                    { 236, 79, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 7 },
                    { 237, 80, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 4 },
                    { 238, 80, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 4 },
                    { 239, 81, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 30 },
                    { 240, 82, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 27 },
                    { 241, 83, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 13 },
                    { 242, 84, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 21 },
                    { 243, 85, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 18 },
                    { 244, 85, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 18 },
                    { 245, 85, new DateTime(2022, 5, 7, 9, 13, 7, 108, DateTimeKind.Utc).AddTicks(7616), false, 0, new DateTime(2022, 5, 12, 3, 35, 23, 512, DateTimeKind.Utc).AddTicks(2860), 18 },
                    { 246, 86, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 25 },
                    { 247, 86, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 25 },
                    { 248, 87, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 17 },
                    { 249, 88, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 27 },
                    { 250, 89, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 16 },
                    { 251, 89, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 16 },
                    { 252, 90, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, 0, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 30 },
                    { 253, 90, new DateTime(2023, 10, 31, 17, 15, 36, 383, DateTimeKind.Utc).AddTicks(6578), false, 4, new DateTime(2023, 11, 4, 23, 45, 57, 268, DateTimeKind.Utc).AddTicks(5014), 30 }
                });

            migrationBuilder.InsertData(
                table: "WishlistItem",
                columns: new[] { "Id", "BookId", "CreatedAt", "Deleted", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, 37, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 1 },
                    { 2, 38, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 1 },
                    { 3, 39, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 1 },
                    { 4, 9, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 3 },
                    { 5, 10, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 3 },
                    { 6, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 3 },
                    { 7, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 3 },
                    { 8, 9, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 6 },
                    { 9, 10, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 6 },
                    { 10, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 6 },
                    { 11, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 6 },
                    { 12, 5, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 7 },
                    { 13, 6, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 7 },
                    { 14, 4, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 8 },
                    { 15, 13, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 9 },
                    { 16, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 9 },
                    { 17, 20, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 10 },
                    { 18, 40, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 11 },
                    { 19, 39, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 15 },
                    { 20, 74, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 17 },
                    { 21, 75, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 17 },
                    { 22, 76, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 17 },
                    { 23, 53, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 18 },
                    { 24, 54, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 18 },
                    { 25, 65, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 19 },
                    { 26, 66, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 19 },
                    { 27, 67, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 19 },
                    { 28, 68, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 19 },
                    { 29, 18, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 22 },
                    { 30, 58, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 23 },
                    { 31, 59, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 23 },
                    { 32, 60, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 23 },
                    { 33, 84, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 24 },
                    { 34, 85, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 24 },
                    { 35, 67, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 25 },
                    { 36, 33, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 26 },
                    { 37, 34, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 26 },
                    { 38, 35, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 26 },
                    { 39, 9, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 27 },
                    { 40, 10, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 27 },
                    { 41, 11, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 27 },
                    { 42, 12, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 27 },
                    { 43, 35, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 28 },
                    { 44, 36, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 28 },
                    { 45, 37, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 28 },
                    { 46, 13, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 29 },
                    { 47, 14, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 29 },
                    { 48, 39, new DateTime(2021, 12, 19, 10, 26, 47, 781, DateTimeKind.Utc).AddTicks(9895), false, new DateTime(2021, 12, 23, 23, 55, 38, 611, DateTimeKind.Utc).AddTicks(2748), 30 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_UserId",
                table: "AspNetUsers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Authors_ProfilePhotoId",
                table: "Authors",
                column: "ProfilePhotoId");

            migrationBuilder.CreateIndex(
                name: "IX_Authorship_AuthorId",
                table: "Authorship",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Authorship_BookId",
                table: "Authorship",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_Isbn",
                table: "Books",
                column: "Isbn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Books_PublisherId",
                table: "Books",
                column: "PublisherId");

            migrationBuilder.CreateIndex(
                name: "IX_GenreAssignment_BookId_IsPrimary",
                table: "GenreAssignment",
                columns: new[] { "BookId", "IsPrimary" },
                unique: true,
                filter: "\"IsPrimary\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_GenreAssignment_GenreId",
                table: "GenreAssignment",
                column: "GenreId");

            migrationBuilder.CreateIndex(
                name: "IX_GiftCardCodes_Code",
                table: "GiftCardCodes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GiftCardCodes_GiftCardId",
                table: "GiftCardCodes",
                column: "GiftCardId");

            migrationBuilder.CreateIndex(
                name: "IX_Images_BookId",
                table: "Images",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Publishers_ProfilePhotoId",
                table: "Publishers",
                column: "ProfilePhotoId");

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

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_BookId",
                table: "Ratings",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_UserId",
                table: "Ratings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_ProfilePhotoId",
                table: "Users",
                column: "ProfilePhotoId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WishlistItem_BookId",
                table: "WishlistItem",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_WishlistItem_UserId",
                table: "WishlistItem",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Users_UserId",
                table: "AspNetUsers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Authors_Images_ProfilePhotoId",
                table: "Authors",
                column: "ProfilePhotoId",
                principalTable: "Images",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Authorship_Books_BookId",
                table: "Authorship",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Publishers_PublisherId",
                table: "Books",
                column: "PublisherId",
                principalTable: "Publishers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Publishers_Images_ProfilePhotoId",
                table: "Publishers");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "Authorship");

            migrationBuilder.DropTable(
                name: "GenreAssignment");

            migrationBuilder.DropTable(
                name: "GiftCardCodes");

            migrationBuilder.DropTable(
                name: "PurchaseItem");

            migrationBuilder.DropTable(
                name: "Ratings");

            migrationBuilder.DropTable(
                name: "WishlistItem");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropTable(
                name: "Genres");

            migrationBuilder.DropTable(
                name: "GiftCards");

            migrationBuilder.DropTable(
                name: "Purchases");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Images");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Publishers");
        }
    }
}
