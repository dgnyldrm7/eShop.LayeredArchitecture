using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class AddPopularItemSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 690, DateTimeKind.Utc).AddTicks(527));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 684, DateTimeKind.Utc).AddTicks(9549));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "205d2722-b518-44d8-9746-790d95a389ed", new DateTime(2025, 6, 5, 9, 52, 23, 692, DateTimeKind.Utc).AddTicks(4553), "1593146f-004f-4a0a-98c6-3277e3af795f" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 692, DateTimeKind.Utc).AddTicks(8633));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 693, DateTimeKind.Utc).AddTicks(2811));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 685, DateTimeKind.Utc).AddTicks(2920));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 685, DateTimeKind.Utc).AddTicks(6259));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 687, DateTimeKind.Utc).AddTicks(8079));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 687, DateTimeKind.Utc).AddTicks(9621));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 687, DateTimeKind.Utc).AddTicks(9625));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 693, DateTimeKind.Utc).AddTicks(6084));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 689, DateTimeKind.Utc).AddTicks(1397));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 681, DateTimeKind.Utc).AddTicks(9349));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 683, DateTimeKind.Utc).AddTicks(1250));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 683, DateTimeKind.Utc).AddTicks(6133));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 685, DateTimeKind.Utc).AddTicks(9809));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 686, DateTimeKind.Utc).AddTicks(4092));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 686, DateTimeKind.Utc).AddTicks(8892));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 687, DateTimeKind.Utc).AddTicks(2604));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 689, DateTimeKind.Utc).AddTicks(5749));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 684, DateTimeKind.Utc).AddTicks(1031));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 52, 23, 684, DateTimeKind.Utc).AddTicks(5986));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 6, 5, 9, 52, 23, 688, DateTimeKind.Utc).AddTicks(3926), new DateTime(2025, 6, 5, 9, 52, 23, 688, DateTimeKind.Utc).AddTicks(3288) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 91, DateTimeKind.Utc).AddTicks(9530));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 83, DateTimeKind.Utc).AddTicks(7145));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "157d4ec2-7075-4a85-b6cb-d9af51933e5f", new DateTime(2025, 6, 5, 9, 47, 40, 95, DateTimeKind.Utc).AddTicks(4013), "70186244-3385-438b-9e4e-545fb4d74dc4" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 95, DateTimeKind.Utc).AddTicks(9404));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 96, DateTimeKind.Utc).AddTicks(4786));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 84, DateTimeKind.Utc).AddTicks(1528));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 84, DateTimeKind.Utc).AddTicks(5993));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 88, DateTimeKind.Utc).AddTicks(2458));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 88, DateTimeKind.Utc).AddTicks(4994));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 88, DateTimeKind.Utc).AddTicks(5001));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 96, DateTimeKind.Utc).AddTicks(9539));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 90, DateTimeKind.Utc).AddTicks(1489));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 78, DateTimeKind.Utc).AddTicks(9610));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 81, DateTimeKind.Utc).AddTicks(1456));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 81, DateTimeKind.Utc).AddTicks(7888));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 85, DateTimeKind.Utc).AddTicks(337));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 85, DateTimeKind.Utc).AddTicks(7143));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 86, DateTimeKind.Utc).AddTicks(6154));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 87, DateTimeKind.Utc).AddTicks(4059));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 91, DateTimeKind.Utc).AddTicks(726));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 82, DateTimeKind.Utc).AddTicks(5005));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 9, 47, 40, 83, DateTimeKind.Utc).AddTicks(1756));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 6, 5, 9, 47, 40, 89, DateTimeKind.Utc).AddTicks(547), new DateTime(2025, 6, 5, 9, 47, 40, 88, DateTimeKind.Utc).AddTicks(9739) });
        }
    }
}
