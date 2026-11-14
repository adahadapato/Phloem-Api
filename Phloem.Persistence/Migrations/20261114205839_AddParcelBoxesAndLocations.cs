using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phloem.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddParcelBoxesAndLocations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ChargeableWeightKg",
                table: "Shipments",
                type: "decimal(9,2)",
                precision: 9,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Delivery",
                table: "Shipments",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<Guid>(
                name: "DeliveryZoneId",
                table: "Shipments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DoorDeliveryCharge",
                table: "Shipments",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EstimatedChargeableWeightKg",
                table: "Shipments",
                type: "decimal(9,2)",
                precision: 9,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FragileCharge",
                table: "Shipments",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FreightCharge",
                table: "Shipments",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "HandOver",
                table: "Shipments",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<decimal>(
                name: "HomePickupCharge",
                table: "Shipments",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsFragile",
                table: "Shipments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PickupAddressLine",
                table: "Shipments",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PickupCity",
                table: "Shipments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PickupNotes",
                table: "Shipments",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PickupRegionOrPostcode",
                table: "Shipments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RecipientDistrictId",
                table: "Shipments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecipientDistrictName",
                table: "Shipments",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RecipientRegionId",
                table: "Shipments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RecipientTownId",
                table: "Shipments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CollectionHubAddress",
                table: "ShipmentRoutes",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CollectionHubHours",
                table: "ShipmentRoutes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FragileCharge",
                table: "ShipmentRoutes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "HomePickupCharge",
                table: "ShipmentRoutes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VolumeDivisor",
                table: "ShipmentRoutes",
                type: "int",
                nullable: false,
                defaultValue: 5000);

            migrationBuilder.CreateTable(
                name: "DeliveryZones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Country = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryZones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ShipmentBoxes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    WeightKg = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: false),
                    LengthCm = table.Column<decimal>(type: "decimal(6,1)", precision: 6, scale: 1, nullable: true),
                    WidthCm = table.Column<decimal>(type: "decimal(6,1)", precision: 6, scale: 1, nullable: true),
                    HeightCm = table.Column<decimal>(type: "decimal(6,1)", precision: 6, scale: 1, nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentBoxes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShipmentBoxes_Shipments_ShipmentId",
                        column: x => x.ShipmentId,
                        principalTable: "Shipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Regions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Country = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    DeliveryZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Regions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Regions_DeliveryZones_DeliveryZoneId",
                        column: x => x.DeliveryZoneId,
                        principalTable: "DeliveryZones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ShipmentZoneCharges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShipmentRouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeliveryZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoorDeliveryCharge = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentZoneCharges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShipmentZoneCharges_DeliveryZones_DeliveryZoneId",
                        column: x => x.DeliveryZoneId,
                        principalTable: "DeliveryZones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ShipmentZoneCharges_ShipmentRoutes_ShipmentRouteId",
                        column: x => x.ShipmentRouteId,
                        principalTable: "ShipmentRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Districts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Districts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Districts_Regions_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Regions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Towns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Country = table.Column<int>(type: "int", nullable: false),
                    RegionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DistrictId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    SearchName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Source = table.Column<int>(type: "int", nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Towns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Towns_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_HandOver_Status",
                table: "Shipments",
                columns: new[] { "HandOver", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryZones_Country_Name",
                table: "DeliveryZones",
                columns: new[] { "Country", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Districts_RegionId_Name",
                table: "Districts",
                columns: new[] { "RegionId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Regions_Country_Code",
                table: "Regions",
                columns: new[] { "Country", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Regions_Country_Name",
                table: "Regions",
                columns: new[] { "Country", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Regions_DeliveryZoneId",
                table: "Regions",
                column: "DeliveryZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentBoxes_ShipmentId_Kind_Position",
                table: "ShipmentBoxes",
                columns: new[] { "ShipmentId", "Kind", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentZoneCharges_DeliveryZoneId",
                table: "ShipmentZoneCharges",
                column: "DeliveryZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentZoneCharges_ShipmentRouteId_DeliveryZoneId",
                table: "ShipmentZoneCharges",
                columns: new[] { "ShipmentRouteId", "DeliveryZoneId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Towns_Country_SearchName",
                table: "Towns",
                columns: new[] { "Country", "SearchName" });

            migrationBuilder.CreateIndex(
                name: "IX_Towns_DistrictId_SearchName",
                table: "Towns",
                columns: new[] { "DistrictId", "SearchName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Towns_IsVerified_CreatedAt",
                table: "Towns",
                columns: new[] { "IsVerified", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Towns_RegionId_SearchName",
                table: "Towns",
                columns: new[] { "RegionId", "SearchName" });

            migrationBuilder.Sql(@"
            UPDATE Shipments SET
                FreightCharge = COALESCE(FinalPrice, EstimatedPrice),
                EstimatedChargeableWeightKg = CEILING(EstimatedWeightKg * 2) / 2.0,
                ChargeableWeightKg = CASE WHEN WeighedWeightKg IS NULL THEN NULL ELSE CEILING(WeighedWeightKg * 2) / 2.0 END;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShipmentBoxes");

            migrationBuilder.DropTable(
                name: "ShipmentZoneCharges");

            migrationBuilder.DropTable(
                name: "Towns");

            migrationBuilder.DropTable(
                name: "Districts");

            migrationBuilder.DropTable(
                name: "Regions");

            migrationBuilder.DropTable(
                name: "DeliveryZones");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_HandOver_Status",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "ChargeableWeightKg",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "Delivery",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "DeliveryZoneId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "DoorDeliveryCharge",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "EstimatedChargeableWeightKg",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "FragileCharge",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "FreightCharge",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "HandOver",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "HomePickupCharge",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "IsFragile",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "PickupAddressLine",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "PickupCity",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "PickupNotes",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "PickupRegionOrPostcode",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "RecipientDistrictId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "RecipientDistrictName",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "RecipientRegionId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "RecipientTownId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "CollectionHubAddress",
                table: "ShipmentRoutes");

            migrationBuilder.DropColumn(
                name: "CollectionHubHours",
                table: "ShipmentRoutes");

            migrationBuilder.DropColumn(
                name: "FragileCharge",
                table: "ShipmentRoutes");

            migrationBuilder.DropColumn(
                name: "HomePickupCharge",
                table: "ShipmentRoutes");

            migrationBuilder.DropColumn(
                name: "VolumeDivisor",
                table: "ShipmentRoutes");
        }
    }
}
