using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phloem.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDoorSafety : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "DeliveryProof_AccuracyMeters",
                table: "Shipments",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "DeliveryProof_Latitude",
                table: "Shipments",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "DeliveryProof_Longitude",
                table: "Shipments",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DeliveryProof_PinConfirmed",
                table: "Shipments",
                type: "bit",
                nullable: true,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DoorCode_Pin",
                table: "Shipments",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DoorCode_Word",
                table: "Shipments",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DoorCode_WrongPins",
                table: "Shipments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "DeliveryProof_AccuracyMeters",
                table: "Orders",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "DeliveryProof_Latitude",
                table: "Orders",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "DeliveryProof_Longitude",
                table: "Orders",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DeliveryProof_PinConfirmed",
                table: "Orders",
                type: "bit",
                nullable: true,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DoorCode_Pin",
                table: "Orders",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DoorCode_Word",
                table: "Orders",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DoorCode_WrongPins",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CourierConcerns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RaisedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CourierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CourierName = table.Column<string>(type: "nvarchar(101)", maxLength: 101, nullable: true),
                    Country = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RaisedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    ClosedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ClosedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StaffNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourierConcerns", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourierConcerns_IsClosed_Country_RaisedAtUtc",
                table: "CourierConcerns",
                columns: new[] { "IsClosed", "Country", "RaisedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_CourierConcerns_Reference",
                table: "CourierConcerns",
                column: "Reference");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourierConcerns");

            migrationBuilder.DropColumn(
                name: "DeliveryProof_AccuracyMeters",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "DeliveryProof_Latitude",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "DeliveryProof_Longitude",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "DeliveryProof_PinConfirmed",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "DoorCode_Pin",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "DoorCode_Word",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "DoorCode_WrongPins",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "DeliveryProof_AccuracyMeters",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DeliveryProof_Latitude",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DeliveryProof_Longitude",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DeliveryProof_PinConfirmed",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DoorCode_Pin",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DoorCode_Word",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DoorCode_WrongPins",
                table: "Orders");
        }
    }
}
