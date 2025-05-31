using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class update2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_contacts",
                table: "contacts");

            migrationBuilder.RenameTable(
                name: "contacts",
                newName: "Contacts");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Contacts",
                table: "Contacts",
                column: "Id");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Contacts",
                table: "Contacts");

            migrationBuilder.RenameTable(
                name: "Contacts",
                newName: "contacts");

            migrationBuilder.AddPrimaryKey(
                name: "PK_contacts",
                table: "contacts",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 114, DateTimeKind.Utc).AddTicks(4316));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 108, DateTimeKind.Utc).AddTicks(2378));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "a1078f32-98f8-4722-8783-f3a87256d638", new DateTime(2025, 5, 31, 12, 58, 17, 116, DateTimeKind.Utc).AddTicks(9893), "da83c066-3376-46a6-923f-c40cdeb3397f" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 117, DateTimeKind.Utc).AddTicks(8001));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 118, DateTimeKind.Utc).AddTicks(3855));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 108, DateTimeKind.Utc).AddTicks(6630));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 109, DateTimeKind.Utc).AddTicks(717));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 111, DateTimeKind.Utc).AddTicks(6403));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 119, DateTimeKind.Utc).AddTicks(192));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 113, DateTimeKind.Utc).AddTicks(2737));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 104, DateTimeKind.Utc).AddTicks(3290));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 105, DateTimeKind.Utc).AddTicks(8418));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 106, DateTimeKind.Utc).AddTicks(5002));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 109, DateTimeKind.Utc).AddTicks(5228));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 109, DateTimeKind.Utc).AddTicks(9939));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 110, DateTimeKind.Utc).AddTicks(6507));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 111, DateTimeKind.Utc).AddTicks(1170));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 113, DateTimeKind.Utc).AddTicks(8421));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 107, DateTimeKind.Utc).AddTicks(859));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 31, 12, 58, 17, 107, DateTimeKind.Utc).AddTicks(7681));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt", "ExpirationDate", "UsedDate" },
                values: new object[] { new DateTime(2025, 5, 31, 12, 58, 17, 112, DateTimeKind.Utc).AddTicks(3594), new DateTime(2025, 5, 31, 12, 58, 17, 112, DateTimeKind.Utc).AddTicks(2793), new DateTime(2025, 6, 30, 12, 58, 17, 112, DateTimeKind.Utc).AddTicks(3958), new DateTime(2025, 6, 10, 12, 58, 17, 112, DateTimeKind.Utc).AddTicks(4419) });
        }
    }
}
