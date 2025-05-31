using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class update5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 154, DateTimeKind.Utc).AddTicks(5509));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 145, DateTimeKind.Utc).AddTicks(1064));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "641bfc6a-61a6-4afc-91d9-9feda026d230", new DateTime(2025, 5, 31, 17, 55, 34, 157, DateTimeKind.Utc).AddTicks(9339), "dcab7ef9-6de9-414a-aa58-88a7a322827f" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 159, DateTimeKind.Utc).AddTicks(7120));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 160, DateTimeKind.Utc).AddTicks(4421));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 145, DateTimeKind.Utc).AddTicks(7953));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 146, DateTimeKind.Utc).AddTicks(2920));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 150, DateTimeKind.Utc).AddTicks(1153));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 160, DateTimeKind.Utc).AddTicks(8984));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 152, DateTimeKind.Utc).AddTicks(6686));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 138, DateTimeKind.Utc).AddTicks(7950));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 140, DateTimeKind.Utc).AddTicks(2607));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 140, DateTimeKind.Utc).AddTicks(8891));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 146, DateTimeKind.Utc).AddTicks(8615));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 147, DateTimeKind.Utc).AddTicks(6768));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 148, DateTimeKind.Utc).AddTicks(7144));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 149, DateTimeKind.Utc).AddTicks(5007));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 153, DateTimeKind.Utc).AddTicks(4464));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 141, DateTimeKind.Utc).AddTicks(5823));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 55, 34, 143, DateTimeKind.Utc).AddTicks(2527));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt", "ExpirationDate", "UsedDate" },
                values: new object[] { new DateTime(2025, 5, 31, 17, 55, 34, 151, DateTimeKind.Utc).AddTicks(3022), new DateTime(2025, 5, 31, 17, 55, 34, 151, DateTimeKind.Utc).AddTicks(1867), new DateTime(2025, 6, 30, 17, 55, 34, 151, DateTimeKind.Utc).AddTicks(3426), new DateTime(2025, 6, 10, 17, 55, 34, 151, DateTimeKind.Utc).AddTicks(4036) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 54, 11, 813, DateTimeKind.Utc).AddTicks(9372));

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
    }
}
