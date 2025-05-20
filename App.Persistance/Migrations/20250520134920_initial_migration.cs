using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class initial_migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(4797));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(3369));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "FirstName", "LastName", "SecurityStamp" },
                values: new object[] { "a3dc0e40-5215-455a-868a-c910268dce2a", new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(5248), "Test", "User", "6b02cc1a-5bda-4a08-b0f0-6a211544d242" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(5366));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(5661));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(3502));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(3622));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(4272), new DateTime(2025, 6, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(4276), new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(4275) });

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(5806));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(4566));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(2312));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "OrderDate" },
                values: new object[] { new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(2677), new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(2679) });

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PaymentDate" },
                values: new object[] { new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(2846), new DateTime(2025, 5, 20, 16, 49, 19, 306, DateTimeKind.Local).AddTicks(2856) });

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(3747));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(3862));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(3970));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(4140));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(4686));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "DeliveryDate", "ShippingDate" },
                values: new object[] { new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(3015), new DateTime(2025, 5, 25, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(3018), new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(3017) });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "TransactionDate" },
                values: new object[] { new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(3227), new DateTime(2025, 5, 20, 16, 49, 19, 306, DateTimeKind.Local).AddTicks(3229) });

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt", "ExpirationDate", "UsedDate" },
                values: new object[] { new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(4445), new DateTime(2025, 5, 20, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(4441), new DateTime(2025, 6, 19, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(4446), new DateTime(2025, 5, 30, 13, 49, 19, 306, DateTimeKind.Utc).AddTicks(4447) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(8439));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(3839));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "d9ddbcb8-b28f-48be-ae8b-e17c4ba2988a", new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(9412), "f7544f58-3219-4cc2-87b4-050f9c5c47c6" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(9756));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 4, 9, 21, 58, 35, 451, DateTimeKind.Utc).AddTicks(69));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(4676));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(5174));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(6942), new DateTime(2025, 5, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(6948), new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(6948) });

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 4, 9, 21, 58, 35, 451, DateTimeKind.Utc).AddTicks(435));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(7768));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(1465));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "OrderDate" },
                values: new object[] { new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(2129), new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(2131) });

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PaymentDate" },
                values: new object[] { new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(2484), new DateTime(2025, 4, 10, 0, 58, 35, 450, DateTimeKind.Local).AddTicks(2496) });

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(5549));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(5912));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(6246));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(6576));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(8099));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "DeliveryDate", "ShippingDate" },
                values: new object[] { new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(2866), new DateTime(2025, 4, 14, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(2869), new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(2869) });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "TransactionDate" },
                values: new object[] { new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(3326), new DateTime(2025, 4, 10, 0, 58, 35, 450, DateTimeKind.Local).AddTicks(3329) });

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt", "ExpirationDate", "UsedDate" },
                values: new object[] { new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(7384), new DateTime(2025, 4, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(7382), new DateTime(2025, 5, 9, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(7385), new DateTime(2025, 4, 19, 21, 58, 35, 450, DateTimeKind.Utc).AddTicks(7388) });
        }
    }
}
