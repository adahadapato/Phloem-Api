using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phloem.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewInvitedAtUtc",
                table: "Shipments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewInvitedAtUtc",
                table: "Orders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ShipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    VendorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AuthorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Country = table.Column<int>(type: "int", nullable: false),
                    Stars = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ShowPublicly = table.Column<bool>(type: "bit", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    PlaceText = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StaffNote = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PublishedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.CheckConstraint("CK_Reviews_Stars", "[Stars] BETWEEN 1 AND 5");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_Status_ReviewInvitedAtUtc_DeliveredAtUtc",
                table: "Shipments",
                columns: new[] { "Status", "ReviewInvitedAtUtc", "DeliveredAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Status_ReviewInvitedAtUtc_DeliveredAtUtc",
                table: "Orders",
                columns: new[] { "Status", "ReviewInvitedAtUtc", "DeliveredAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_OrderId",
                table: "Reviews",
                column: "OrderId",
                unique: true,
                filter: "[OrderId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ShipmentId",
                table: "Reviews",
                column: "ShipmentId",
                unique: true,
                filter: "[ShipmentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_Status_Kind_PublishedAtUtc",
                table: "Reviews",
                columns: new[] { "Status", "Kind", "PublishedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_VendorId_Status_PublishedAtUtc",
                table: "Reviews",
                columns: new[] { "VendorId", "Status", "PublishedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_Status_ReviewInvitedAtUtc_DeliveredAtUtc",
                table: "Shipments");

            migrationBuilder.DropIndex(
                name: "IX_Orders_Status_ReviewInvitedAtUtc_DeliveredAtUtc",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ReviewInvitedAtUtc",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "ReviewInvitedAtUtc",
                table: "Orders");
        }
    }
}
