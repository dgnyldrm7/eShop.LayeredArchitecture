using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class subscriberaddedontherigthsidee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 43, DateTimeKind.Utc).AddTicks(5427));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 26, DateTimeKind.Utc).AddTicks(8029));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "a276a2c4-3354-45e7-bc24-4fe75154a62e", new DateTime(2025, 11, 12, 15, 4, 52, 47, DateTimeKind.Utc).AddTicks(6634), "e1684d99-b67d-48c3-aacf-07a6e75a355b" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 48, DateTimeKind.Utc).AddTicks(5765));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 49, DateTimeKind.Utc).AddTicks(5524));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 27, DateTimeKind.Utc).AddTicks(7067));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 27, DateTimeKind.Utc).AddTicks(8002));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 28, DateTimeKind.Utc).AddTicks(6058));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 35, DateTimeKind.Utc).AddTicks(8006));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 36, DateTimeKind.Utc).AddTicks(5283));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 36, DateTimeKind.Utc).AddTicks(5297));

            migrationBuilder.UpdateData(
                table: "ExternalConstants",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 19, DateTimeKind.Utc).AddTicks(3884));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 50, DateTimeKind.Utc).AddTicks(2274));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 40, DateTimeKind.Utc).AddTicks(8386));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 20, DateTimeKind.Utc).AddTicks(6003));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 21, DateTimeKind.Utc).AddTicks(8576));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 23, DateTimeKind.Utc).AddTicks(1023));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 12, DateTimeKind.Utc).AddTicks(4719));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 12, DateTimeKind.Utc).AddTicks(8124));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 12, DateTimeKind.Utc).AddTicks(8129));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 12, DateTimeKind.Utc).AddTicks(8131));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 12, DateTimeKind.Utc).AddTicks(8133));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 12, DateTimeKind.Utc).AddTicks(8134));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 16, DateTimeKind.Utc).AddTicks(1297));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 16, DateTimeKind.Utc).AddTicks(3537));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 18, DateTimeKind.Utc).AddTicks(5033));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 18, DateTimeKind.Utc).AddTicks(6356));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 17, DateTimeKind.Utc).AddTicks(5026));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 17, DateTimeKind.Utc).AddTicks(6006));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 17, DateTimeKind.Utc).AddTicks(6010));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 17, DateTimeKind.Utc).AddTicks(6018));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 17, DateTimeKind.Utc).AddTicks(6020));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 17, DateTimeKind.Utc).AddTicks(6022));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 29, DateTimeKind.Utc).AddTicks(5530));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 30, DateTimeKind.Utc).AddTicks(8793));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 32, DateTimeKind.Utc).AddTicks(3344));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 33, DateTimeKind.Utc).AddTicks(1811));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 42, DateTimeKind.Utc).AddTicks(2405));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 24, DateTimeKind.Utc).AddTicks(4778));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 4, 52, 25, DateTimeKind.Utc).AddTicks(7253));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 12, 15, 4, 52, 37, DateTimeKind.Utc).AddTicks(4640), new DateTime(2025, 11, 12, 15, 4, 52, 37, DateTimeKind.Utc).AddTicks(3430) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 64, DateTimeKind.Utc).AddTicks(2203));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 47, DateTimeKind.Utc).AddTicks(5872));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "0d441608-751d-46f5-8fba-78eb6325a23f", new DateTime(2025, 11, 12, 15, 0, 14, 70, DateTimeKind.Utc).AddTicks(3212), "377844df-ed0d-4f60-82e7-d31b5de57247" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 71, DateTimeKind.Utc).AddTicks(7183));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 75, DateTimeKind.Utc).AddTicks(8555));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 48, DateTimeKind.Utc).AddTicks(9296));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 49, DateTimeKind.Utc).AddTicks(418));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 49, DateTimeKind.Utc).AddTicks(9694));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 57, DateTimeKind.Utc).AddTicks(318));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 57, DateTimeKind.Utc).AddTicks(5187));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 57, DateTimeKind.Utc).AddTicks(5199));

            migrationBuilder.UpdateData(
                table: "ExternalConstants",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 37, DateTimeKind.Utc).AddTicks(2692));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 80, DateTimeKind.Utc).AddTicks(4337));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 61, DateTimeKind.Utc).AddTicks(5728));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 38, DateTimeKind.Utc).AddTicks(5420));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 40, DateTimeKind.Utc).AddTicks(4842));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 41, DateTimeKind.Utc).AddTicks(9624));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 29, DateTimeKind.Utc).AddTicks(9585));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 30, DateTimeKind.Utc).AddTicks(2588));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 30, DateTimeKind.Utc).AddTicks(2590));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 30, DateTimeKind.Utc).AddTicks(2592));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 30, DateTimeKind.Utc).AddTicks(2593));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 30, DateTimeKind.Utc).AddTicks(2595));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 32, DateTimeKind.Utc).AddTicks(4546));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 32, DateTimeKind.Utc).AddTicks(7081));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 35, DateTimeKind.Utc).AddTicks(1358));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 35, DateTimeKind.Utc).AddTicks(3214));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 33, DateTimeKind.Utc).AddTicks(9731));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 34, DateTimeKind.Utc).AddTicks(821));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 34, DateTimeKind.Utc).AddTicks(825));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 34, DateTimeKind.Utc).AddTicks(826));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 34, DateTimeKind.Utc).AddTicks(828));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 34, DateTimeKind.Utc).AddTicks(829));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 51, DateTimeKind.Utc).AddTicks(1497));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 52, DateTimeKind.Utc).AddTicks(5158));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 54, DateTimeKind.Utc).AddTicks(1841));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 55, DateTimeKind.Utc).AddTicks(4991));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 62, DateTimeKind.Utc).AddTicks(8622));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 44, DateTimeKind.Utc).AddTicks(3880));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 46, DateTimeKind.Utc).AddTicks(3125));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 12, 15, 0, 14, 59, DateTimeKind.Utc).AddTicks(1859), new DateTime(2025, 11, 12, 15, 0, 14, 58, DateTimeKind.Utc).AddTicks(8867) });
        }
    }
}
