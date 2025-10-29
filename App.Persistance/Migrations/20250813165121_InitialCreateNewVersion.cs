using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateNewVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SelectedVariant",
                table: "CartItems");

            migrationBuilder.AddColumn<decimal>(
                name: "UnitPrice",
                table: "CartItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 54, DateTimeKind.Utc).AddTicks(5038));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 44, DateTimeKind.Utc).AddTicks(5232));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "086f3ac8-e44c-481c-b15c-6cea601bb83a", new DateTime(2025, 8, 13, 16, 51, 20, 56, DateTimeKind.Utc).AddTicks(8220), "fe2c71de-93e7-435d-ba3d-bd23b9b921ad" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UnitPrice" },
                values: new object[] { new DateTime(2025, 8, 13, 16, 51, 20, 57, DateTimeKind.Utc).AddTicks(2218), 0m });

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 57, DateTimeKind.Utc).AddTicks(6253));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 44, DateTimeKind.Utc).AddTicks(9358));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 44, DateTimeKind.Utc).AddTicks(9953));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 45, DateTimeKind.Utc).AddTicks(6722));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 51, DateTimeKind.Utc).AddTicks(9991));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 52, DateTimeKind.Utc).AddTicks(2009));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 52, DateTimeKind.Utc).AddTicks(2013));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 57, DateTimeKind.Utc).AddTicks(9351));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 53, DateTimeKind.Utc).AddTicks(4688));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 41, DateTimeKind.Utc).AddTicks(8477));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 42, DateTimeKind.Utc).AddTicks(3896));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 42, DateTimeKind.Utc).AddTicks(9499));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 39, DateTimeKind.Utc).AddTicks(2344));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 39, DateTimeKind.Utc).AddTicks(3722));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 39, DateTimeKind.Utc).AddTicks(3724));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 39, DateTimeKind.Utc).AddTicks(3725));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 39, DateTimeKind.Utc).AddTicks(3726));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 39, DateTimeKind.Utc).AddTicks(3727));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 40, DateTimeKind.Utc).AddTicks(4898));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 40, DateTimeKind.Utc).AddTicks(5841));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 41, DateTimeKind.Utc).AddTicks(4285));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 41, DateTimeKind.Utc).AddTicks(5023));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 41, DateTimeKind.Utc).AddTicks(217));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 41, DateTimeKind.Utc).AddTicks(784));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 41, DateTimeKind.Utc).AddTicks(786));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 41, DateTimeKind.Utc).AddTicks(787));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 41, DateTimeKind.Utc).AddTicks(788));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 41, DateTimeKind.Utc).AddTicks(789));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 46, DateTimeKind.Utc).AddTicks(9778));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 48, DateTimeKind.Utc).AddTicks(8756));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 50, DateTimeKind.Utc).AddTicks(2198));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 51, DateTimeKind.Utc).AddTicks(3216));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 53, DateTimeKind.Utc).AddTicks(9244));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 43, DateTimeKind.Utc).AddTicks(5202));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 16, 51, 20, 44, DateTimeKind.Utc).AddTicks(893));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 8, 13, 16, 51, 20, 52, DateTimeKind.Utc).AddTicks(6238), new DateTime(2025, 8, 13, 16, 51, 20, 52, DateTimeKind.Utc).AddTicks(5519) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UnitPrice",
                table: "CartItems");

            migrationBuilder.AddColumn<string>(
                name: "SelectedVariant",
                table: "CartItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 556, DateTimeKind.Utc).AddTicks(902));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 549, DateTimeKind.Utc).AddTicks(6749));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "ba8e7042-6504-4e5e-87be-092057471c06", new DateTime(2025, 8, 13, 15, 56, 18, 558, DateTimeKind.Utc).AddTicks(5387), "2857a04f-064e-4581-950a-5b3e91a80aff" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "SelectedVariant" },
                values: new object[] { new DateTime(2025, 8, 13, 15, 56, 18, 559, DateTimeKind.Utc).AddTicks(151), null });

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 559, DateTimeKind.Utc).AddTicks(4472));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 550, DateTimeKind.Utc).AddTicks(971));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 550, DateTimeKind.Utc).AddTicks(1485));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 550, DateTimeKind.Utc).AddTicks(4846));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 553, DateTimeKind.Utc).AddTicks(2630));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 553, DateTimeKind.Utc).AddTicks(4668));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 553, DateTimeKind.Utc).AddTicks(4671));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 559, DateTimeKind.Utc).AddTicks(8461));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 554, DateTimeKind.Utc).AddTicks(9067));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 546, DateTimeKind.Utc).AddTicks(8064));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 547, DateTimeKind.Utc).AddTicks(4156));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 547, DateTimeKind.Utc).AddTicks(9914));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 544, DateTimeKind.Utc).AddTicks(2418));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 544, DateTimeKind.Utc).AddTicks(3906));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 544, DateTimeKind.Utc).AddTicks(3908));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 544, DateTimeKind.Utc).AddTicks(3909));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 544, DateTimeKind.Utc).AddTicks(3910));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 544, DateTimeKind.Utc).AddTicks(3911));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 545, DateTimeKind.Utc).AddTicks(4228));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 545, DateTimeKind.Utc).AddTicks(5132));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 546, DateTimeKind.Utc).AddTicks(3036));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 546, DateTimeKind.Utc).AddTicks(3755));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 545, DateTimeKind.Utc).AddTicks(9073));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 545, DateTimeKind.Utc).AddTicks(9759));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 545, DateTimeKind.Utc).AddTicks(9761));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 545, DateTimeKind.Utc).AddTicks(9762));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 545, DateTimeKind.Utc).AddTicks(9763));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 545, DateTimeKind.Utc).AddTicks(9764));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 550, DateTimeKind.Utc).AddTicks(9334));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 551, DateTimeKind.Utc).AddTicks(4524));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 552, DateTimeKind.Utc).AddTicks(1437));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 552, DateTimeKind.Utc).AddTicks(6311));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 555, DateTimeKind.Utc).AddTicks(4380));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 548, DateTimeKind.Utc).AddTicks(5871));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 13, 15, 56, 18, 549, DateTimeKind.Utc).AddTicks(1909));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 8, 13, 15, 56, 18, 553, DateTimeKind.Utc).AddTicks(9665), new DateTime(2025, 8, 13, 15, 56, 18, 553, DateTimeKind.Utc).AddTicks(8918) });
        }
    }
}
