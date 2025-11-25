using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class Add_SessionId_To_Order : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "20586421-dc00-4012-85f1-5bba8173700b");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5a26afbf-4cc2-46e6-82b0-92d73617c063");

            migrationBuilder.AddColumn<string>(
                name: "SessionId",
                table: "Orders",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 429, DateTimeKind.Utc).AddTicks(515));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 423, DateTimeKind.Utc).AddTicks(1662));

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName", "_Name" },
                values: new object[,]
                {
                    { "21648945-a00b-40e5-aa5b-6ef226f6dc84", null, "Customer", "CUSTOMER", null },
                    { "bfaadd75-b6db-412c-9cb4-cecceb889aac", null, "Admin", "ADMIN", null }
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "bd401bbc-806e-4ff6-9fcb-109aa512908b", new DateTime(2025, 11, 24, 13, 34, 53, 431, DateTimeKind.Utc).AddTicks(4044), "fd4e515b-c2b2-472c-83d7-0662458ef18b" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 431, DateTimeKind.Utc).AddTicks(9133));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 432, DateTimeKind.Utc).AddTicks(3852));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 423, DateTimeKind.Utc).AddTicks(5731));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 423, DateTimeKind.Utc).AddTicks(6243));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 423, DateTimeKind.Utc).AddTicks(9446));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 426, DateTimeKind.Utc).AddTicks(4936));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 426, DateTimeKind.Utc).AddTicks(7112));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 426, DateTimeKind.Utc).AddTicks(7117));

            migrationBuilder.UpdateData(
                table: "ExternalConstants",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 419, DateTimeKind.Utc).AddTicks(7295));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 432, DateTimeKind.Utc).AddTicks(7425));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 427, DateTimeKind.Utc).AddTicks(9749));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 420, DateTimeKind.Utc).AddTicks(3991));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "SessionId" },
                values: new object[] { new DateTime(2025, 11, 24, 13, 34, 53, 421, DateTimeKind.Utc).AddTicks(730), null });

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 421, DateTimeKind.Utc).AddTicks(6220));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 416, DateTimeKind.Utc).AddTicks(3205));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 416, DateTimeKind.Utc).AddTicks(4580));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 416, DateTimeKind.Utc).AddTicks(4582));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 416, DateTimeKind.Utc).AddTicks(4583));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 416, DateTimeKind.Utc).AddTicks(4584));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 416, DateTimeKind.Utc).AddTicks(4585));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 417, DateTimeKind.Utc).AddTicks(8114));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 417, DateTimeKind.Utc).AddTicks(9272));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 419, DateTimeKind.Utc).AddTicks(2563));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 419, DateTimeKind.Utc).AddTicks(3308));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 418, DateTimeKind.Utc).AddTicks(6264));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 418, DateTimeKind.Utc).AddTicks(7048));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 418, DateTimeKind.Utc).AddTicks(7050));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 418, DateTimeKind.Utc).AddTicks(7051));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 418, DateTimeKind.Utc).AddTicks(7053));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 418, DateTimeKind.Utc).AddTicks(7054));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 424, DateTimeKind.Utc).AddTicks(3653));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 424, DateTimeKind.Utc).AddTicks(8296));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 425, DateTimeKind.Utc).AddTicks(5009));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 425, DateTimeKind.Utc).AddTicks(9271));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 428, DateTimeKind.Utc).AddTicks(4689));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 422, DateTimeKind.Utc).AddTicks(1292));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 34, 53, 422, DateTimeKind.Utc).AddTicks(6984));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 13, 34, 53, 427, DateTimeKind.Utc).AddTicks(1570), new DateTime(2025, 11, 24, 13, 34, 53, 427, DateTimeKind.Utc).AddTicks(840) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "21648945-a00b-40e5-aa5b-6ef226f6dc84");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "bfaadd75-b6db-412c-9cb4-cecceb889aac");

            migrationBuilder.DropColumn(
                name: "SessionId",
                table: "Orders");

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 42, 1, DateTimeKind.Utc).AddTicks(6995));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 995, DateTimeKind.Utc).AddTicks(8088));

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName", "_Name" },
                values: new object[,]
                {
                    { "20586421-dc00-4012-85f1-5bba8173700b", null, "Customer", "CUSTOMER", null },
                    { "5a26afbf-4cc2-46e6-82b0-92d73617c063", null, "Admin", "ADMIN", null }
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "ed2eb5c7-9853-4676-9b78-7f83a0cf8148", new DateTime(2025, 11, 20, 15, 42, 42, 3, DateTimeKind.Utc).AddTicks(9241), "60e0b6de-7c79-4140-b4c8-18086c326146" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 42, 4, DateTimeKind.Utc).AddTicks(3547));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 42, 4, DateTimeKind.Utc).AddTicks(7687));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 996, DateTimeKind.Utc).AddTicks(2962));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 996, DateTimeKind.Utc).AddTicks(3474));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 996, DateTimeKind.Utc).AddTicks(6655));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 999, DateTimeKind.Utc).AddTicks(1481));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 999, DateTimeKind.Utc).AddTicks(3587));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 999, DateTimeKind.Utc).AddTicks(3591));

            migrationBuilder.UpdateData(
                table: "ExternalConstants",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 992, DateTimeKind.Utc).AddTicks(3968));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 42, 5, DateTimeKind.Utc).AddTicks(952));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 42, 0, DateTimeKind.Utc).AddTicks(6624));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 992, DateTimeKind.Utc).AddTicks(8573));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 993, DateTimeKind.Utc).AddTicks(3489));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 993, DateTimeKind.Utc).AddTicks(8827));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 989, DateTimeKind.Utc).AddTicks(3695));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 989, DateTimeKind.Utc).AddTicks(5026));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 989, DateTimeKind.Utc).AddTicks(5028));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 989, DateTimeKind.Utc).AddTicks(5029));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 989, DateTimeKind.Utc).AddTicks(5030));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 989, DateTimeKind.Utc).AddTicks(5031));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 990, DateTimeKind.Utc).AddTicks(7098));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 990, DateTimeKind.Utc).AddTicks(8113));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 991, DateTimeKind.Utc).AddTicks(8786));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 991, DateTimeKind.Utc).AddTicks(9495));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 991, DateTimeKind.Utc).AddTicks(3927));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 991, DateTimeKind.Utc).AddTicks(4461));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 991, DateTimeKind.Utc).AddTicks(4463));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 991, DateTimeKind.Utc).AddTicks(4464));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 991, DateTimeKind.Utc).AddTicks(4465));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 991, DateTimeKind.Utc).AddTicks(4466));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 997, DateTimeKind.Utc).AddTicks(640));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 997, DateTimeKind.Utc).AddTicks(5523));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 998, DateTimeKind.Utc).AddTicks(1597));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 998, DateTimeKind.Utc).AddTicks(5906));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 42, 1, DateTimeKind.Utc).AddTicks(1422));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 994, DateTimeKind.Utc).AddTicks(4652));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 15, 42, 41, 995, DateTimeKind.Utc).AddTicks(1945));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 15, 42, 41, 999, DateTimeKind.Utc).AddTicks(8178), new DateTime(2025, 11, 20, 15, 42, 41, 999, DateTimeKind.Utc).AddTicks(7156) });
        }
    }
}
