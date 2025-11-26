using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class RefactoringOrderShippingEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "21d27252-0cf6-4afb-ae71-45437d840274");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "43874023-1eb9-4e07-84d2-780d417dfe8f");

            migrationBuilder.RenameColumn(
                name: "Address2",
                table: "Shippings",
                newName: "Neighborhood");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Shippings",
                newName: "AddressHeaderName");

            migrationBuilder.AddColumn<string>(
                name: "AddressFullName",
                table: "Shippings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CargoNumber",
                table: "Shippings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdentityNumber",
                table: "Shippings",
                type: "varchar(11)",
                unicode: false,
                maxLength: 11,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InvoiceType",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 294, DateTimeKind.Utc).AddTicks(5988));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 287, DateTimeKind.Utc).AddTicks(2009));

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName", "_Name" },
                values: new object[,]
                {
                    { "102aeb81-1a6f-4952-baec-3eb18c9b580b", null, "Customer", "CUSTOMER", null },
                    { "13149fc6-5afe-4b38-97eb-aa0bf256ace4", null, "Admin", "ADMIN", null }
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "f32cd35f-21ca-419e-9312-c50095b9eb9c", new DateTime(2025, 11, 25, 16, 48, 17, 297, DateTimeKind.Utc).AddTicks(2629), "b48c91a4-b935-40f7-a5c1-a078d7df8064" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 297, DateTimeKind.Utc).AddTicks(7967));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 298, DateTimeKind.Utc).AddTicks(2399));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 287, DateTimeKind.Utc).AddTicks(6579));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 287, DateTimeKind.Utc).AddTicks(7089));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 288, DateTimeKind.Utc).AddTicks(1391));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 291, DateTimeKind.Utc).AddTicks(71));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 291, DateTimeKind.Utc).AddTicks(2013));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 291, DateTimeKind.Utc).AddTicks(2017));

            migrationBuilder.UpdateData(
                table: "ExternalConstants",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 284, DateTimeKind.Utc).AddTicks(309));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 298, DateTimeKind.Utc).AddTicks(5941));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 292, DateTimeKind.Utc).AddTicks(9038));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 284, DateTimeKind.Utc).AddTicks(5379));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "InvoiceType" },
                values: new object[] { new DateTime(2025, 11, 25, 16, 48, 17, 285, DateTimeKind.Utc).AddTicks(518), 0 });

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 285, DateTimeKind.Utc).AddTicks(6368));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 280, DateTimeKind.Utc).AddTicks(6849));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 280, DateTimeKind.Utc).AddTicks(8706));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 280, DateTimeKind.Utc).AddTicks(8708));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 280, DateTimeKind.Utc).AddTicks(8710));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 280, DateTimeKind.Utc).AddTicks(8711));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 280, DateTimeKind.Utc).AddTicks(8713));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 282, DateTimeKind.Utc).AddTicks(3130));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 282, DateTimeKind.Utc).AddTicks(4287));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 283, DateTimeKind.Utc).AddTicks(5345));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 283, DateTimeKind.Utc).AddTicks(6034));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 283, DateTimeKind.Utc).AddTicks(173));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 283, DateTimeKind.Utc).AddTicks(713));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 283, DateTimeKind.Utc).AddTicks(714));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 283, DateTimeKind.Utc).AddTicks(715));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 283, DateTimeKind.Utc).AddTicks(716));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 283, DateTimeKind.Utc).AddTicks(718));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 288, DateTimeKind.Utc).AddTicks(6722));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 289, DateTimeKind.Utc).AddTicks(2430));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 289, DateTimeKind.Utc).AddTicks(9447));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 290, DateTimeKind.Utc).AddTicks(4134));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 293, DateTimeKind.Utc).AddTicks(7572));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AddressFullName", "CargoNumber", "CreatedAt", "IdentityNumber" },
                values: new object[] { "test", null, new DateTime(2025, 11, 25, 16, 48, 17, 286, DateTimeKind.Utc).AddTicks(1521), null });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 16, 48, 17, 286, DateTimeKind.Utc).AddTicks(7713));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 16, 48, 17, 291, DateTimeKind.Utc).AddTicks(8077), new DateTime(2025, 11, 25, 16, 48, 17, 291, DateTimeKind.Utc).AddTicks(6258) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "102aeb81-1a6f-4952-baec-3eb18c9b580b");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "13149fc6-5afe-4b38-97eb-aa0bf256ace4");

            migrationBuilder.DropColumn(
                name: "AddressFullName",
                table: "Shippings");

            migrationBuilder.DropColumn(
                name: "CargoNumber",
                table: "Shippings");

            migrationBuilder.DropColumn(
                name: "IdentityNumber",
                table: "Shippings");

            migrationBuilder.DropColumn(
                name: "InvoiceType",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "Neighborhood",
                table: "Shippings",
                newName: "Address2");

            migrationBuilder.RenameColumn(
                name: "AddressHeaderName",
                table: "Shippings",
                newName: "Address");

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 533, DateTimeKind.Utc).AddTicks(8907));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 525, DateTimeKind.Utc).AddTicks(6396));

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName", "_Name" },
                values: new object[,]
                {
                    { "21d27252-0cf6-4afb-ae71-45437d840274", null, "Customer", "CUSTOMER", null },
                    { "43874023-1eb9-4e07-84d2-780d417dfe8f", null, "Admin", "ADMIN", null }
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "aa8c91bf-e065-4da8-807b-1772cb8b6101", new DateTime(2025, 11, 24, 13, 43, 25, 536, DateTimeKind.Utc).AddTicks(5368), "bd9ebe77-9fc6-47ac-b73c-0154b579ab02" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 537, DateTimeKind.Utc).AddTicks(590));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 537, DateTimeKind.Utc).AddTicks(6422));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 526, DateTimeKind.Utc).AddTicks(840));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 526, DateTimeKind.Utc).AddTicks(1399));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 526, DateTimeKind.Utc).AddTicks(4847));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 530, DateTimeKind.Utc).AddTicks(3140));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 530, DateTimeKind.Utc).AddTicks(6770));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 530, DateTimeKind.Utc).AddTicks(6783));

            migrationBuilder.UpdateData(
                table: "ExternalConstants",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 522, DateTimeKind.Utc).AddTicks(2870));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 538, DateTimeKind.Utc).AddTicks(507));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 532, DateTimeKind.Utc).AddTicks(6800));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 522, DateTimeKind.Utc).AddTicks(7902));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 523, DateTimeKind.Utc).AddTicks(3557));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 523, DateTimeKind.Utc).AddTicks(9251));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 519, DateTimeKind.Utc).AddTicks(4278));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 519, DateTimeKind.Utc).AddTicks(5667));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 519, DateTimeKind.Utc).AddTicks(5668));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 519, DateTimeKind.Utc).AddTicks(5670));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 519, DateTimeKind.Utc).AddTicks(5671));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 519, DateTimeKind.Utc).AddTicks(5672));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 520, DateTimeKind.Utc).AddTicks(7730));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 520, DateTimeKind.Utc).AddTicks(8785));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 521, DateTimeKind.Utc).AddTicks(8487));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 521, DateTimeKind.Utc).AddTicks(9247));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 521, DateTimeKind.Utc).AddTicks(3902));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 521, DateTimeKind.Utc).AddTicks(4460));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 521, DateTimeKind.Utc).AddTicks(4461));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 521, DateTimeKind.Utc).AddTicks(4463));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 521, DateTimeKind.Utc).AddTicks(4464));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 521, DateTimeKind.Utc).AddTicks(4465));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 527, DateTimeKind.Utc).AddTicks(729));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 527, DateTimeKind.Utc).AddTicks(7821));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 528, DateTimeKind.Utc).AddTicks(8949));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 529, DateTimeKind.Utc).AddTicks(6183));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 533, DateTimeKind.Utc).AddTicks(2438));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 524, DateTimeKind.Utc).AddTicks(4605));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 13, 43, 25, 525, DateTimeKind.Utc).AddTicks(1416));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 13, 43, 25, 531, DateTimeKind.Utc).AddTicks(4755), new DateTime(2025, 11, 24, 13, 43, 25, 531, DateTimeKind.Utc).AddTicks(3516) });
        }
    }
}
