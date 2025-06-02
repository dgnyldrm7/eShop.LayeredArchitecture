using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class couponx : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 826, DateTimeKind.Utc).AddTicks(6737));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 813, DateTimeKind.Utc).AddTicks(315));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "d458105c-3d2f-4972-b581-c511a8fe9c3d", new DateTime(2025, 6, 1, 11, 27, 36, 830, DateTimeKind.Utc).AddTicks(4042), "fff204cc-a4ea-4310-b065-641020c5a201" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 831, DateTimeKind.Utc).AddTicks(1622));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 831, DateTimeKind.Utc).AddTicks(9477));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 814, DateTimeKind.Utc).AddTicks(261));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 814, DateTimeKind.Utc).AddTicks(9228));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 821, DateTimeKind.Utc).AddTicks(4402));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 821, DateTimeKind.Utc).AddTicks(7964));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 821, DateTimeKind.Utc).AddTicks(7973));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 833, DateTimeKind.Utc).AddTicks(971));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 824, DateTimeKind.Utc).AddTicks(7409));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 806, DateTimeKind.Utc).AddTicks(4431));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 808, DateTimeKind.Utc).AddTicks(6009));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 809, DateTimeKind.Utc).AddTicks(7612));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 815, DateTimeKind.Utc).AddTicks(8029));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 817, DateTimeKind.Utc).AddTicks(6540));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 818, DateTimeKind.Utc).AddTicks(9937));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 820, DateTimeKind.Utc).AddTicks(770));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 825, DateTimeKind.Utc).AddTicks(6060));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 810, DateTimeKind.Utc).AddTicks(8706));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 27, 36, 812, DateTimeKind.Utc).AddTicks(922));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt", "UsedDate" },
                values: new object[] { new DateTime(2025, 6, 1, 11, 27, 36, 823, DateTimeKind.Utc).AddTicks(1017), new DateTime(2025, 6, 1, 11, 27, 36, 822, DateTimeKind.Utc).AddTicks(9860), null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 736, DateTimeKind.Utc).AddTicks(8614));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 729, DateTimeKind.Utc).AddTicks(5595));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "c4eb2e62-a752-4dae-b99d-b2dfd315e379", new DateTime(2025, 6, 1, 11, 7, 59, 741, DateTimeKind.Utc).AddTicks(6333), "c46cd1c9-bd5b-4e95-a185-8910f0f135c4" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 742, DateTimeKind.Utc).AddTicks(4652));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 743, DateTimeKind.Utc).AddTicks(2703));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 730, DateTimeKind.Utc).AddTicks(1113));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 730, DateTimeKind.Utc).AddTicks(5642));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 733, DateTimeKind.Utc).AddTicks(6043));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 733, DateTimeKind.Utc).AddTicks(8167));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 733, DateTimeKind.Utc).AddTicks(8172));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 743, DateTimeKind.Utc).AddTicks(9051));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 735, DateTimeKind.Utc).AddTicks(5868));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 725, DateTimeKind.Utc).AddTicks(1125));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 726, DateTimeKind.Utc).AddTicks(6805));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 727, DateTimeKind.Utc).AddTicks(4451));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 731, DateTimeKind.Utc).AddTicks(410));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 731, DateTimeKind.Utc).AddTicks(5609));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 732, DateTimeKind.Utc).AddTicks(2634));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 732, DateTimeKind.Utc).AddTicks(8297));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 736, DateTimeKind.Utc).AddTicks(1734));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 728, DateTimeKind.Utc).AddTicks(1465));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 1, 11, 7, 59, 728, DateTimeKind.Utc).AddTicks(9537));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt", "UsedDate" },
                values: new object[] { new DateTime(2025, 6, 1, 11, 7, 59, 734, DateTimeKind.Utc).AddTicks(5306), new DateTime(2025, 6, 1, 11, 7, 59, 734, DateTimeKind.Utc).AddTicks(4490), new DateTime(2025, 6, 11, 11, 7, 59, 734, DateTimeKind.Utc).AddTicks(5596) });
        }
    }
}
