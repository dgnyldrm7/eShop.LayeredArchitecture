using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class externalConst : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExternalConstants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContentText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Link = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalConstants", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 652, DateTimeKind.Utc).AddTicks(1619));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 642, DateTimeKind.Utc).AddTicks(2640));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "0f917c9c-467f-458c-8ad4-e82162552831", new DateTime(2025, 8, 27, 12, 2, 19, 653, DateTimeKind.Utc).AddTicks(8886), "b2b642c0-19f9-4212-895c-686eda3415e8" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 654, DateTimeKind.Utc).AddTicks(4393));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 655, DateTimeKind.Utc).AddTicks(59));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 643, DateTimeKind.Utc).AddTicks(2155));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 643, DateTimeKind.Utc).AddTicks(3176));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 644, DateTimeKind.Utc).AddTicks(1803));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 648, DateTimeKind.Utc).AddTicks(3746));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 648, DateTimeKind.Utc).AddTicks(7511));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 648, DateTimeKind.Utc).AddTicks(7515));

            migrationBuilder.InsertData(
                table: "ExternalConstants",
                columns: new[] { "Id", "ContentText", "CreatedAt", "ImageUrl", "IsActive", "Link", "Location" },
                values: new object[] { 1, "Yeni Sezon İlk Alışverişinde Sepette %10 İndirim", new DateTime(2025, 8, 27, 12, 2, 19, 638, DateTimeKind.Utc).AddTicks(618), null, true, null, "upSlider" });

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 655, DateTimeKind.Utc).AddTicks(4249));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 650, DateTimeKind.Utc).AddTicks(6809));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 638, DateTimeKind.Utc).AddTicks(6735));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 639, DateTimeKind.Utc).AddTicks(3426));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 640, DateTimeKind.Utc).AddTicks(297));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 634, DateTimeKind.Utc).AddTicks(6755));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 634, DateTimeKind.Utc).AddTicks(9253));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 634, DateTimeKind.Utc).AddTicks(9255));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 634, DateTimeKind.Utc).AddTicks(9256));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 634, DateTimeKind.Utc).AddTicks(9257));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 634, DateTimeKind.Utc).AddTicks(9258));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 636, DateTimeKind.Utc).AddTicks(2156));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 636, DateTimeKind.Utc).AddTicks(3697));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 637, DateTimeKind.Utc).AddTicks(4290));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 637, DateTimeKind.Utc).AddTicks(5654));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 636, DateTimeKind.Utc).AddTicks(8721));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 636, DateTimeKind.Utc).AddTicks(9657));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 636, DateTimeKind.Utc).AddTicks(9659));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 636, DateTimeKind.Utc).AddTicks(9660));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 636, DateTimeKind.Utc).AddTicks(9661));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 636, DateTimeKind.Utc).AddTicks(9662));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 644, DateTimeKind.Utc).AddTicks(9078));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 645, DateTimeKind.Utc).AddTicks(7309));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 646, DateTimeKind.Utc).AddTicks(7783));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 647, DateTimeKind.Utc).AddTicks(4635));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 651, DateTimeKind.Utc).AddTicks(3644));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 640, DateTimeKind.Utc).AddTicks(7034));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 12, 2, 19, 641, DateTimeKind.Utc).AddTicks(5409));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 8, 27, 12, 2, 19, 649, DateTimeKind.Utc).AddTicks(4938), new DateTime(2025, 8, 27, 12, 2, 19, 649, DateTimeKind.Utc).AddTicks(3558) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExternalConstants");

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 622, DateTimeKind.Utc).AddTicks(1513));

            migrationBuilder.UpdateData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 614, DateTimeKind.Utc).AddTicks(1180));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "SecurityStamp" },
                values: new object[] { "c5f3ae1b-0c61-4a3d-913f-7b05614ea778", new DateTime(2025, 8, 19, 17, 8, 24, 625, DateTimeKind.Utc).AddTicks(9883), "45f647b1-974c-406d-8ccb-453e191830ae" });

            migrationBuilder.UpdateData(
                table: "CartItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 626, DateTimeKind.Utc).AddTicks(7609));

            migrationBuilder.UpdateData(
                table: "Carts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 627, DateTimeKind.Utc).AddTicks(3392));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 614, DateTimeKind.Utc).AddTicks(6679));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 614, DateTimeKind.Utc).AddTicks(7349));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 615, DateTimeKind.Utc).AddTicks(1389));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 618, DateTimeKind.Utc).AddTicks(7337));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 618, DateTimeKind.Utc).AddTicks(9962));

            migrationBuilder.UpdateData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 618, DateTimeKind.Utc).AddTicks(9967));

            migrationBuilder.UpdateData(
                table: "Favorites",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 627, DateTimeKind.Utc).AddTicks(7593));

            migrationBuilder.UpdateData(
                table: "Moderators",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 620, DateTimeKind.Utc).AddTicks(7425));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 610, DateTimeKind.Utc).AddTicks(2219));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 611, DateTimeKind.Utc).AddTicks(5));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 611, DateTimeKind.Utc).AddTicks(9726));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 606, DateTimeKind.Utc).AddTicks(2117));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 606, DateTimeKind.Utc).AddTicks(3899));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 606, DateTimeKind.Utc).AddTicks(3901));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 606, DateTimeKind.Utc).AddTicks(3902));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 606, DateTimeKind.Utc).AddTicks(3904));

            migrationBuilder.UpdateData(
                table: "ProductAttributeOptions",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 606, DateTimeKind.Utc).AddTicks(3905));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 608, DateTimeKind.Utc).AddTicks(2688));

            migrationBuilder.UpdateData(
                table: "ProductAttributePrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 608, DateTimeKind.Utc).AddTicks(3970));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 609, DateTimeKind.Utc).AddTicks(4729));

            migrationBuilder.UpdateData(
                table: "ProductAttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 609, DateTimeKind.Utc).AddTicks(5659));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 608, DateTimeKind.Utc).AddTicks(9663));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 609, DateTimeKind.Utc).AddTicks(339));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 609, DateTimeKind.Utc).AddTicks(341));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 609, DateTimeKind.Utc).AddTicks(343));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 609, DateTimeKind.Utc).AddTicks(344));

            migrationBuilder.UpdateData(
                table: "ProductAttributes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 609, DateTimeKind.Utc).AddTicks(345));

            migrationBuilder.UpdateData(
                table: "ProductPhotos",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 615, DateTimeKind.Utc).AddTicks(6279));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 616, DateTimeKind.Utc).AddTicks(2579));

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 617, DateTimeKind.Utc).AddTicks(1966));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 617, DateTimeKind.Utc).AddTicks(9627));

            migrationBuilder.UpdateData(
                table: "Sellers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 621, DateTimeKind.Utc).AddTicks(3574));

            migrationBuilder.UpdateData(
                table: "Shippings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 612, DateTimeKind.Utc).AddTicks(7693));

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 17, 8, 24, 613, DateTimeKind.Utc).AddTicks(5247));

            migrationBuilder.UpdateData(
                table: "UserCoupons",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AssignedDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 8, 19, 17, 8, 24, 619, DateTimeKind.Utc).AddTicks(6262), new DateTime(2025, 8, 19, 17, 8, 24, 619, DateTimeKind.Utc).AddTicks(5304) });
        }
    }
}
