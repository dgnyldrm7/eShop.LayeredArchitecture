using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class update3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TotalPrice",
                table: "CartItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalPrice",
                table: "CartItems");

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
