using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class AddTempPaymentSession : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a7ec593c-e8bf-4fc4-92ab-c642ca7a29e2");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "dffa4957-5690-40c0-a887-f76614f07122");

            migrationBuilder.CreateTable(
                name: "TempPaymentSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MerchantOid = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentDataJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SessionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsProcessed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TempPaymentSessions", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 402, DateTimeKind.Utc).AddTicks(1689));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 396, DateTimeKind.Utc).AddTicks(3230));

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName", "_Name" },
                values: new object[,]
                {
                    { "05db5af0-b857-4809-aab1-8e3d1629dffc", null, "Admin", "ADMIN", null },
                    { "7b3b3091-1735-477f-8d38-a907c0ddb719", null, "Customer", "CUSTOMER", null }
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "1e79f9f7-fd55-472c-8ceb-e7fc267748b7", new DateTime(2026, 2, 23, 19, 4, 42, 404, DateTimeKind.Utc).AddTicks(8530), "4c2d9ee5-f358-4010-9842-76f07eb4f019" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 405, DateTimeKind.Utc).AddTicks(3551));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 405, DateTimeKind.Utc).AddTicks(8535));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 396, DateTimeKind.Utc).AddTicks(7199));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 396, DateTimeKind.Utc).AddTicks(7803));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 397, DateTimeKind.Utc).AddTicks(906));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 399, DateTimeKind.Utc).AddTicks(6290));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 399, DateTimeKind.Utc).AddTicks(8445));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 399, DateTimeKind.Utc).AddTicks(8449));

            migrationBuilder.UpdateData(
                table: "ExternalConstants",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 393, DateTimeKind.Utc).AddTicks(389));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 406, DateTimeKind.Utc).AddTicks(2335));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 401, DateTimeKind.Utc).AddTicks(1104));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 393, DateTimeKind.Utc).AddTicks(4513));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 393, DateTimeKind.Utc).AddTicks(9479));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 394, DateTimeKind.Utc).AddTicks(7903));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 390, DateTimeKind.Utc).AddTicks(1402));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 390, DateTimeKind.Utc).AddTicks(5623));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 390, DateTimeKind.Utc).AddTicks(5625));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 390, DateTimeKind.Utc).AddTicks(5626));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 390, DateTimeKind.Utc).AddTicks(5627));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 390, DateTimeKind.Utc).AddTicks(5628));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 391, DateTimeKind.Utc).AddTicks(7080));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 391, DateTimeKind.Utc).AddTicks(8053));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 392, DateTimeKind.Utc).AddTicks(6558));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 392, DateTimeKind.Utc).AddTicks(7257));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 392, DateTimeKind.Utc).AddTicks(2453));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 392, DateTimeKind.Utc).AddTicks(2976));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 392, DateTimeKind.Utc).AddTicks(2978));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 392, DateTimeKind.Utc).AddTicks(2978));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 392, DateTimeKind.Utc).AddTicks(2979));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 392, DateTimeKind.Utc).AddTicks(2980));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 397, DateTimeKind.Utc).AddTicks(4859));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 397, DateTimeKind.Utc).AddTicks(9590));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 398, DateTimeKind.Utc).AddTicks(5745));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 399, DateTimeKind.Utc).AddTicks(799));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 401, DateTimeKind.Utc).AddTicks(5851));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 395, DateTimeKind.Utc).AddTicks(3076));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 19, 4, 42, 395, DateTimeKind.Utc).AddTicks(8908));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2026, 2, 23, 19, 4, 42, 400, DateTimeKind.Utc).AddTicks(2774), new DateTime(2026, 2, 23, 19, 4, 42, 400, DateTimeKind.Utc).AddTicks(2062) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TempPaymentSessions");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "05db5af0-b857-4809-aab1-8e3d1629dffc");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7b3b3091-1735-477f-8d38-a907c0ddb719");

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 45, DateTimeKind.Utc).AddTicks(5558));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 39, DateTimeKind.Utc).AddTicks(7970));

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName", "_Name" },
                values: new object[,]
                {
                    { "a7ec593c-e8bf-4fc4-92ab-c642ca7a29e2", null, "Customer", "CUSTOMER", null },
                    { "dffa4957-5690-40c0-a887-f76614f07122", null, "Admin", "ADMIN", null }
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "d1dc8308-8d08-495f-be18-fc9887aa4619", new DateTime(2025, 11, 25, 21, 0, 6, 47, DateTimeKind.Utc).AddTicks(8695), "294dc131-7156-4f34-938b-7ee45c9d147c" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 48, DateTimeKind.Utc).AddTicks(3240));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 48, DateTimeKind.Utc).AddTicks(7180));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 40, DateTimeKind.Utc).AddTicks(2094));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 40, DateTimeKind.Utc).AddTicks(2596));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 40, DateTimeKind.Utc).AddTicks(5811));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 43, DateTimeKind.Utc).AddTicks(600));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 43, DateTimeKind.Utc).AddTicks(2548));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 43, DateTimeKind.Utc).AddTicks(2552));

            migrationBuilder.UpdateData(
                table: "ExternalConstants",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 36, DateTimeKind.Utc).AddTicks(2607));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 49, DateTimeKind.Utc).AddTicks(424));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 44, DateTimeKind.Utc).AddTicks(5353));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 36, DateTimeKind.Utc).AddTicks(6763));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 37, DateTimeKind.Utc).AddTicks(1819));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 37, DateTimeKind.Utc).AddTicks(9437));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 33, DateTimeKind.Utc).AddTicks(7915));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 33, DateTimeKind.Utc).AddTicks(9232));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 33, DateTimeKind.Utc).AddTicks(9234));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 33, DateTimeKind.Utc).AddTicks(9235));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 33, DateTimeKind.Utc).AddTicks(9236));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 33, DateTimeKind.Utc).AddTicks(9237));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 34, DateTimeKind.Utc).AddTicks(9444));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 35, DateTimeKind.Utc).AddTicks(366));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 35, DateTimeKind.Utc).AddTicks(8732));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 35, DateTimeKind.Utc).AddTicks(9430));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 35, DateTimeKind.Utc).AddTicks(4526));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 35, DateTimeKind.Utc).AddTicks(5071));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 35, DateTimeKind.Utc).AddTicks(5073));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 35, DateTimeKind.Utc).AddTicks(5074));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 35, DateTimeKind.Utc).AddTicks(5075));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 35, DateTimeKind.Utc).AddTicks(5076));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 40, DateTimeKind.Utc).AddTicks(9683));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 41, DateTimeKind.Utc).AddTicks(4219));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 42, DateTimeKind.Utc).AddTicks(512));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 42, DateTimeKind.Utc).AddTicks(5203));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 44, DateTimeKind.Utc).AddTicks(9963));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 38, DateTimeKind.Utc).AddTicks(6509));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 0, 6, 39, DateTimeKind.Utc).AddTicks(3490));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 21, 0, 6, 43, DateTimeKind.Utc).AddTicks(6931), new DateTime(2025, 11, 25, 21, 0, 6, 43, DateTimeKind.Utc).AddTicks(6030) });
        }
    }
}
