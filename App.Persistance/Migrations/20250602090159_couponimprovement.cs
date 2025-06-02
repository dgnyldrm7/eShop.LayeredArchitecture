using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class couponimprovement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Coupons",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiscountType",
                table: "Coupons",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "MinimumOrderAmount",
                table: "Coupons",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Coupons",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 290, DateTimeKind.Utc).AddTicks(3877));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 285, DateTimeKind.Utc).AddTicks(5952));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "30a1abe3-35a1-40d7-9be6-bbeb59a5f034", new DateTime(2025, 6, 2, 9, 1, 58, 292, DateTimeKind.Utc).AddTicks(1840), "6f1e1fb2-9f9e-43f8-97db-50a74f20cd0b" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 292, DateTimeKind.Utc).AddTicks(5219));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 292, DateTimeKind.Utc).AddTicks(8396));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 285, DateTimeKind.Utc).AddTicks(9168));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 286, DateTimeKind.Utc).AddTicks(1970));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "DiscountType", "MinimumOrderAmount", "Title" },
                values: new object[] { new DateTime(2025, 6, 2, 9, 1, 58, 288, DateTimeKind.Utc).AddTicks(1818), null, "Amount", null, null });

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description", "DiscountType", "MinimumOrderAmount", "Title" },
                values: new object[] { new DateTime(2025, 6, 2, 9, 1, 58, 288, DateTimeKind.Utc).AddTicks(3343), null, "Amount", null, null });

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description", "DiscountType", "MinimumOrderAmount", "Title" },
                values: new object[] { new DateTime(2025, 6, 2, 9, 1, 58, 288, DateTimeKind.Utc).AddTicks(3347), null, "Amount", null, null });

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 293, DateTimeKind.Utc).AddTicks(917));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 289, DateTimeKind.Utc).AddTicks(5778));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 282, DateTimeKind.Utc).AddTicks(9027));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 283, DateTimeKind.Utc).AddTicks(9435));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 284, DateTimeKind.Utc).AddTicks(3607));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 286, DateTimeKind.Utc).AddTicks(4725));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 286, DateTimeKind.Utc).AddTicks(8129));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 287, DateTimeKind.Utc).AddTicks(3689));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 287, DateTimeKind.Utc).AddTicks(7289));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 289, DateTimeKind.Utc).AddTicks(9761));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 284, DateTimeKind.Utc).AddTicks(7990));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 9, 1, 58, 285, DateTimeKind.Utc).AddTicks(2558));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 6, 2, 9, 1, 58, 288, DateTimeKind.Utc).AddTicks(7234), new DateTime(2025, 6, 2, 9, 1, 58, 288, DateTimeKind.Utc).AddTicks(6581) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Coupons");

            migrationBuilder.DropColumn(
                name: "DiscountType",
                table: "Coupons");

            migrationBuilder.DropColumn(
                name: "MinimumOrderAmount",
                table: "Coupons");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Coupons");

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 60, DateTimeKind.Utc).AddTicks(8672));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 56, DateTimeKind.Utc).AddTicks(6029));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "c599a6e3-45d4-46f9-9bfe-c560c4148fd3", new DateTime(2025, 6, 2, 8, 2, 9, 62, DateTimeKind.Utc).AddTicks(5791), "c7da3685-91e8-4ebf-b61e-eeaad6767b55" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 62, DateTimeKind.Utc).AddTicks(9657));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 63, DateTimeKind.Utc).AddTicks(2636));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 56, DateTimeKind.Utc).AddTicks(8776));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 57, DateTimeKind.Utc).AddTicks(1284));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 58, DateTimeKind.Utc).AddTicks(8668));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 58, DateTimeKind.Utc).AddTicks(9961));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 58, DateTimeKind.Utc).AddTicks(9965));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 63, DateTimeKind.Utc).AddTicks(5210));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 60, DateTimeKind.Utc).AddTicks(1689));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 54, DateTimeKind.Utc).AddTicks(2268));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 55, DateTimeKind.Utc).AddTicks(1390));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 55, DateTimeKind.Utc).AddTicks(5441));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 57, DateTimeKind.Utc).AddTicks(3961));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 57, DateTimeKind.Utc).AddTicks(7081));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 58, DateTimeKind.Utc).AddTicks(1617));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 58, DateTimeKind.Utc).AddTicks(4894));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 60, DateTimeKind.Utc).AddTicks(5097));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 55, DateTimeKind.Utc).AddTicks(9059));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 2, 8, 2, 9, 56, DateTimeKind.Utc).AddTicks(2990));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 6, 2, 8, 2, 9, 59, DateTimeKind.Utc).AddTicks(5086), new DateTime(2025, 6, 2, 8, 2, 9, 59, DateTimeKind.Utc).AddTicks(4519) });
        }
    }
}
