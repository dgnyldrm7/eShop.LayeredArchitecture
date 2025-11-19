using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class subscriberaddedontherigthside : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Aboneler",
                table: "Aboneler");

            migrationBuilder.DropIndex(
                name: "IX_Aboneler_Email",
                table: "Aboneler");

            migrationBuilder.RenameTable(
                name: "Aboneler",
                newName: "Subscribers");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Subscribers",
                newName: "FullName");

            migrationBuilder.AddColumn<string>(
                name: "Number",
                table: "Subscribers",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Subscribers",
                table: "Subscribers",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 64, DateTimeKind.Utc).AddTicks(2203));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 47, DateTimeKind.Utc).AddTicks(5872));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "0d441608-751d-46f5-8fba-78eb6325a23f", new DateTime(2025, 11, 12, 15, 0, 14, 70, DateTimeKind.Utc).AddTicks(3212), "377844df-ed0d-4f60-82e7-d31b5de57247" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 71, DateTimeKind.Utc).AddTicks(7183));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 75, DateTimeKind.Utc).AddTicks(8555));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 48, DateTimeKind.Utc).AddTicks(9296));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 49, DateTimeKind.Utc).AddTicks(418));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 49, DateTimeKind.Utc).AddTicks(9694));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 57, DateTimeKind.Utc).AddTicks(318));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 57, DateTimeKind.Utc).AddTicks(5187));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 57, DateTimeKind.Utc).AddTicks(5199));

            migrationBuilder.UpdateData(
                table: "ExternalConstants",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 37, DateTimeKind.Utc).AddTicks(2692));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 80, DateTimeKind.Utc).AddTicks(4337));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 61, DateTimeKind.Utc).AddTicks(5728));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 38, DateTimeKind.Utc).AddTicks(5420));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 40, DateTimeKind.Utc).AddTicks(4842));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 41, DateTimeKind.Utc).AddTicks(9624));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 29, DateTimeKind.Utc).AddTicks(9585));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 30, DateTimeKind.Utc).AddTicks(2588));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 30, DateTimeKind.Utc).AddTicks(2590));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 30, DateTimeKind.Utc).AddTicks(2592));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 30, DateTimeKind.Utc).AddTicks(2593));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 30, DateTimeKind.Utc).AddTicks(2595));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 32, DateTimeKind.Utc).AddTicks(4546));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 32, DateTimeKind.Utc).AddTicks(7081));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 35, DateTimeKind.Utc).AddTicks(1358));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 35, DateTimeKind.Utc).AddTicks(3214));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 33, DateTimeKind.Utc).AddTicks(9731));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 34, DateTimeKind.Utc).AddTicks(821));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 34, DateTimeKind.Utc).AddTicks(825));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 34, DateTimeKind.Utc).AddTicks(826));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 34, DateTimeKind.Utc).AddTicks(828));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 34, DateTimeKind.Utc).AddTicks(829));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 51, DateTimeKind.Utc).AddTicks(1497));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 52, DateTimeKind.Utc).AddTicks(5158));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 54, DateTimeKind.Utc).AddTicks(1841));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 55, DateTimeKind.Utc).AddTicks(4991));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 62, DateTimeKind.Utc).AddTicks(8622));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 44, DateTimeKind.Utc).AddTicks(3880));

            migrationBuilder.UpdateData(
                table: "Subscribers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FullName", "Number" },
                values: new object[] { "Doğan Yıldırım", "539 359 75 36" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 15, 0, 14, 46, DateTimeKind.Utc).AddTicks(3125));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 12, 15, 0, 14, 59, DateTimeKind.Utc).AddTicks(1859), new DateTime(2025, 11, 12, 15, 0, 14, 58, DateTimeKind.Utc).AddTicks(8867) });

            migrationBuilder.CreateIndex(
                name: "IX_Subscribers_Number",
                table: "Subscribers",
                column: "Number",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Subscribers",
                table: "Subscribers");

            migrationBuilder.DropIndex(
                name: "IX_Subscribers_Number",
                table: "Subscribers");

            migrationBuilder.DropColumn(
                name: "Number",
                table: "Subscribers");

            migrationBuilder.RenameTable(
                name: "Subscribers",
                newName: "Aboneler");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Aboneler",
                newName: "Email");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Aboneler",
                table: "Aboneler",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "Aboneler",
                keyColumn: "Id",
                keyValue: 1,
                column: "Email",
                value: "dgnyldrmcoc@gmail.com");

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 545, DateTimeKind.Utc).AddTicks(4832));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 538, DateTimeKind.Utc).AddTicks(5191));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "089f43d6-169a-42ac-8779-f85ec38a9669", new DateTime(2025, 11, 7, 14, 40, 28, 548, DateTimeKind.Utc).AddTicks(6998), "6a7b692e-bc8a-40dc-ac52-95895fb07492" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 549, DateTimeKind.Utc).AddTicks(2569));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 549, DateTimeKind.Utc).AddTicks(8164));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 538, DateTimeKind.Utc).AddTicks(9173));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 538, DateTimeKind.Utc).AddTicks(9908));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 539, DateTimeKind.Utc).AddTicks(3087));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 542, DateTimeKind.Utc).AddTicks(747));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 542, DateTimeKind.Utc).AddTicks(2759));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 542, DateTimeKind.Utc).AddTicks(2763));

            migrationBuilder.UpdateData(
                table: "ExternalConstants",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 535, DateTimeKind.Utc).AddTicks(2627));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 550, DateTimeKind.Utc).AddTicks(2268));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 543, DateTimeKind.Utc).AddTicks(7942));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 535, DateTimeKind.Utc).AddTicks(7718));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 536, DateTimeKind.Utc).AddTicks(4049));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 536, DateTimeKind.Utc).AddTicks(9665));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 532, DateTimeKind.Utc).AddTicks(7049));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 532, DateTimeKind.Utc).AddTicks(8531));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 532, DateTimeKind.Utc).AddTicks(8533));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 532, DateTimeKind.Utc).AddTicks(8534));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 532, DateTimeKind.Utc).AddTicks(8535));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 532, DateTimeKind.Utc).AddTicks(8536));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 533, DateTimeKind.Utc).AddTicks(9179));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 534, DateTimeKind.Utc).AddTicks(278));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 534, DateTimeKind.Utc).AddTicks(8605));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 534, DateTimeKind.Utc).AddTicks(9318));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 534, DateTimeKind.Utc).AddTicks(4438));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 534, DateTimeKind.Utc).AddTicks(4963));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 534, DateTimeKind.Utc).AddTicks(4965));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 534, DateTimeKind.Utc).AddTicks(4967));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 534, DateTimeKind.Utc).AddTicks(4967));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 534, DateTimeKind.Utc).AddTicks(4982));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 539, DateTimeKind.Utc).AddTicks(7188));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 540, DateTimeKind.Utc).AddTicks(2347));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 540, DateTimeKind.Utc).AddTicks(8672));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 541, DateTimeKind.Utc).AddTicks(4534));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 544, DateTimeKind.Utc).AddTicks(6615));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 537, DateTimeKind.Utc).AddTicks(4931));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 7, 14, 40, 28, 538, DateTimeKind.Utc).AddTicks(785));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 7, 14, 40, 28, 542, DateTimeKind.Utc).AddTicks(7226), new DateTime(2025, 11, 7, 14, 40, 28, 542, DateTimeKind.Utc).AddTicks(6497) });

            migrationBuilder.CreateIndex(
                name: "IX_Aboneler_Email",
                table: "Aboneler",
                column: "Email",
                unique: true);
        }
    }
}
