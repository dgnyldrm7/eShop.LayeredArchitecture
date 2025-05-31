using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class AddTitleToAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Addresses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Title" },
                values: new object[] { new DateTime(2025, 5, 31, 17, 22, 25, 935, DateTimeKind.Utc).AddTicks(5839), "Ev Adresim" });

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 926, DateTimeKind.Utc).AddTicks(9502));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "9a0eb857-5668-42e9-b981-5203ad1e2c7f", new DateTime(2025, 5, 31, 17, 22, 25, 938, DateTimeKind.Utc).AddTicks(2334), "2a471615-5341-4156-9a92-816daf2872b5" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 938, DateTimeKind.Utc).AddTicks(6868));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 939, DateTimeKind.Utc).AddTicks(817));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 927, DateTimeKind.Utc).AddTicks(5595));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 928, DateTimeKind.Utc).AddTicks(1475));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 931, DateTimeKind.Utc).AddTicks(9242));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 939, DateTimeKind.Utc).AddTicks(4312));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 934, DateTimeKind.Utc).AddTicks(4898));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 921, DateTimeKind.Utc).AddTicks(8489));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 923, DateTimeKind.Utc).AddTicks(7110));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 924, DateTimeKind.Utc).AddTicks(5144));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 928, DateTimeKind.Utc).AddTicks(8006));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 929, DateTimeKind.Utc).AddTicks(5097));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 930, DateTimeKind.Utc).AddTicks(5473));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 931, DateTimeKind.Utc).AddTicks(2290));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 935, DateTimeKind.Utc).AddTicks(128));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 925, DateTimeKind.Utc).AddTicks(2900));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 17, 22, 25, 926, DateTimeKind.Utc).AddTicks(2250));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt", "ExpirationDate", "UsedDate" },
                values: new object[] { new DateTime(2025, 5, 31, 17, 22, 25, 933, DateTimeKind.Utc).AddTicks(865), new DateTime(2025, 5, 31, 17, 22, 25, 932, DateTimeKind.Utc).AddTicks(9659), new DateTime(2025, 6, 30, 17, 22, 25, 933, DateTimeKind.Utc).AddTicks(1318), new DateTime(2025, 6, 10, 17, 22, 25, 933, DateTimeKind.Utc).AddTicks(2067) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Title",
                table: "Addresses");

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 599, DateTimeKind.Utc).AddTicks(9683));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 595, DateTimeKind.Utc).AddTicks(3772));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "eff634a7-814f-45f7-aecf-b0994a2e3c8f", new DateTime(2025, 5, 31, 14, 56, 2, 601, DateTimeKind.Utc).AddTicks(9371), "4420b63a-f52e-4f04-b6c7-3e81b752fd49" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 602, DateTimeKind.Utc).AddTicks(2906));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 602, DateTimeKind.Utc).AddTicks(5940));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 595, DateTimeKind.Utc).AddTicks(6924));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 595, DateTimeKind.Utc).AddTicks(9953));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 597, DateTimeKind.Utc).AddTicks(9147));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 602, DateTimeKind.Utc).AddTicks(8817));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 599, DateTimeKind.Utc).AddTicks(1629));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 592, DateTimeKind.Utc).AddTicks(3141));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 593, DateTimeKind.Utc).AddTicks(5696));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 594, DateTimeKind.Utc).AddTicks(609));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 596, DateTimeKind.Utc).AddTicks(2920));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 596, DateTimeKind.Utc).AddTicks(7213));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 597, DateTimeKind.Utc).AddTicks(2448));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 597, DateTimeKind.Utc).AddTicks(5715));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 599, DateTimeKind.Utc).AddTicks(5265));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 594, DateTimeKind.Utc).AddTicks(4676));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 14, 56, 2, 594, DateTimeKind.Utc).AddTicks(9910));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt", "ExpirationDate", "UsedDate" },
                values: new object[] { new DateTime(2025, 5, 31, 14, 56, 2, 598, DateTimeKind.Utc).AddTicks(4414), new DateTime(2025, 5, 31, 14, 56, 2, 598, DateTimeKind.Utc).AddTicks(3905), new DateTime(2025, 6, 30, 14, 56, 2, 598, DateTimeKind.Utc).AddTicks(4602), new DateTime(2025, 6, 10, 14, 56, 2, 598, DateTimeKind.Utc).AddTicks(4886) });
        }
    }
}
