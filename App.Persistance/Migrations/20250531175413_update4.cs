using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class update4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 808, DateTimeKind.Utc).AddTicks(4868));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 794, DateTimeKind.Utc).AddTicks(5292));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "d7ddf6eb-0a9b-4e14-a391-06f0f424f343", new DateTime(2025, 5, 31, 17, 54, 11, 813, DateTimeKind.Utc).AddTicks(2748), "c7e71350-9772-4f9c-bb68-1fbd6ee96016" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2025, 5, 31, 17, 54, 11, 813, DateTimeKind.Utc).AddTicks(9372), 300m });

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 814, DateTimeKind.Utc).AddTicks(5080));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 795, DateTimeKind.Utc).AddTicks(4973));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 797, DateTimeKind.Utc).AddTicks(2463));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 802, DateTimeKind.Utc).AddTicks(7962));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 814, DateTimeKind.Utc).AddTicks(9491));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 806, DateTimeKind.Utc).AddTicks(1015));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 789, DateTimeKind.Utc).AddTicks(2833));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 790, DateTimeKind.Utc).AddTicks(7006));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 791, DateTimeKind.Utc).AddTicks(3535));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 798, DateTimeKind.Utc).AddTicks(4042));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 799, DateTimeKind.Utc).AddTicks(2159));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 800, DateTimeKind.Utc).AddTicks(1067));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 801, DateTimeKind.Utc).AddTicks(4931));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 807, DateTimeKind.Utc).AddTicks(2282));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 792, DateTimeKind.Utc).AddTicks(815));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 793, DateTimeKind.Utc).AddTicks(3461));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt", "ExpirationDate", "UsedDate" },
                values: new object[] { new DateTime(2025, 5, 31, 17, 54, 11, 804, DateTimeKind.Utc).AddTicks(1959), new DateTime(2025, 5, 31, 17, 54, 11, 804, DateTimeKind.Utc).AddTicks(752), new DateTime(2025, 6, 30, 17, 54, 11, 804, DateTimeKind.Utc).AddTicks(2383), new DateTime(2025, 6, 10, 17, 54, 11, 804, DateTimeKind.Utc).AddTicks(2977) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 576, DateTimeKind.Utc).AddTicks(7999));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 569, DateTimeKind.Utc).AddTicks(4569));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "b81bc307-20bb-4844-b56d-0bcd2971b811", new DateTime(2025, 5, 31, 17, 52, 59, 581, DateTimeKind.Utc).AddTicks(1284), "25ce8e68-6fc7-4fe1-b06a-f1f32eef5482" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2025, 5, 31, 17, 52, 59, 581, DateTimeKind.Utc).AddTicks(6403), 0m });

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 582, DateTimeKind.Utc).AddTicks(764));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 569, DateTimeKind.Utc).AddTicks(9797));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 570, DateTimeKind.Utc).AddTicks(4277));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 573, DateTimeKind.Utc).AddTicks(2849));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 582, DateTimeKind.Utc).AddTicks(4275));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 575, DateTimeKind.Utc).AddTicks(3662));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 565, DateTimeKind.Utc).AddTicks(3242));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 566, DateTimeKind.Utc).AddTicks(8219));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 567, DateTimeKind.Utc).AddTicks(4898));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 570, DateTimeKind.Utc).AddTicks(8757));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 571, DateTimeKind.Utc).AddTicks(4500));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 572, DateTimeKind.Utc).AddTicks(2076));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 572, DateTimeKind.Utc).AddTicks(6969));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 575, DateTimeKind.Utc).AddTicks(9829));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 568, DateTimeKind.Utc).AddTicks(1361));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 52, 59, 568, DateTimeKind.Utc).AddTicks(8624));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt", "ExpirationDate", "UsedDate" },
                values: new object[] { new DateTime(2025, 5, 31, 17, 52, 59, 574, DateTimeKind.Utc).AddTicks(1809), new DateTime(2025, 5, 31, 17, 52, 59, 574, DateTimeKind.Utc).AddTicks(1041), new DateTime(2025, 6, 30, 17, 52, 59, 574, DateTimeKind.Utc).AddTicks(2087), new DateTime(2025, 6, 10, 17, 52, 59, 574, DateTimeKind.Utc).AddTicks(2493) });
        }
    }
}
