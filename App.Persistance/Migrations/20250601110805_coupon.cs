using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class coupon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpirationDate",
                table: "UserCoupons");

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

            migrationBuilder.InsertData(
                table: "Coupons",
                columns: new[] { "Id", "Code", "CreatedAt", "DiscountAmount", "EndDate", "IsActive", "SellerId", "StartDate", "UsageLimit", "UsedCount" },
                values: new object[,]
                {
                    { 2, "dogan50", new DateTime(2025, 6, 1, 11, 7, 59, 733, DateTimeKind.Utc).AddTicks(8167), 50m, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0 },
                    { 3, "test20", new DateTime(2025, 6, 1, 11, 7, 59, 733, DateTimeKind.Utc).AddTicks(8172), 20m, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0 }
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationDate",
                table: "UserCoupons",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 528, DateTimeKind.Utc).AddTicks(9605));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 513, DateTimeKind.Utc).AddTicks(1886));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "eb6e499b-80a6-4381-aed1-caca08fdd310", new DateTime(2025, 5, 31, 13, 3, 18, 534, DateTimeKind.Utc).AddTicks(4297), "2393bc4d-22c6-4a82-86fa-e76c2800ab12" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 535, DateTimeKind.Utc).AddTicks(3239));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 536, DateTimeKind.Utc).AddTicks(2017));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 513, DateTimeKind.Utc).AddTicks(7415));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 514, DateTimeKind.Utc).AddTicks(8990));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 522, DateTimeKind.Utc).AddTicks(1086));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 536, DateTimeKind.Utc).AddTicks(9609));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 526, DateTimeKind.Utc).AddTicks(7370));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 508, DateTimeKind.Utc).AddTicks(6970));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 510, DateTimeKind.Utc).AddTicks(5399));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 511, DateTimeKind.Utc).AddTicks(1595));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 516, DateTimeKind.Utc).AddTicks(5065));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 518, DateTimeKind.Utc).AddTicks(509));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 519, DateTimeKind.Utc).AddTicks(7359));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 520, DateTimeKind.Utc).AddTicks(9176));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 527, DateTimeKind.Utc).AddTicks(8191));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 511, DateTimeKind.Utc).AddTicks(7551));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 13, 3, 18, 512, DateTimeKind.Utc).AddTicks(5822));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt", "ExpirationDate", "UsedDate" },
                values: new object[] { new DateTime(2025, 5, 31, 13, 3, 18, 523, DateTimeKind.Utc).AddTicks(9460), new DateTime(2025, 5, 31, 13, 3, 18, 523, DateTimeKind.Utc).AddTicks(8235), new DateTime(2025, 6, 30, 13, 3, 18, 523, DateTimeKind.Utc).AddTicks(9891), new DateTime(2025, 6, 10, 13, 3, 18, 524, DateTimeKind.Utc).AddTicks(624) });
        }
    }
}
