using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phloem.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCourierVehicles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CourierVehicles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Country = table.Column<int>(type: "int", nullable: false),
                    Mobility = table.Column<int>(type: "int", nullable: false),
                    RegistrationNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Make = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Colour = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    FrontPhoto_Path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FrontPhoto_ThumbnailPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FrontPhoto_ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FrontPhoto_FileSizeBytes = table.Column<long>(type: "bigint", nullable: true),
                    FrontPhoto_Dimensions_Width = table.Column<int>(type: "int", nullable: true),
                    FrontPhoto_Dimensions_Height = table.Column<int>(type: "int", nullable: true),
                    FrontPhoto_Hash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    SidePhoto_Path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SidePhoto_ThumbnailPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SidePhoto_ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SidePhoto_FileSizeBytes = table.Column<long>(type: "bigint", nullable: true),
                    SidePhoto_Dimensions_Width = table.Column<int>(type: "int", nullable: true),
                    SidePhoto_Dimensions_Height = table.Column<int>(type: "int", nullable: true),
                    SidePhoto_Hash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    SubmittedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AiFinding = table.Column<int>(type: "int", nullable: false),
                    AiVehicleType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    AiPlateText = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    TypeMatches = table.Column<bool>(type: "bit", nullable: true),
                    PlateMatches = table.Column<bool>(type: "bit", nullable: true),
                    LooksLikeRealPhoto = table.Column<bool>(type: "bit", nullable: true),
                    AiReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AiCallId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PhotoAlsoUsedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RegistrationAlsoUsedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DecidedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DecidedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StaffNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourierVehicles", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourierVehicles_FrontPhoto_Hash",
                table: "CourierVehicles",
                column: "FrontPhoto_Hash");

            migrationBuilder.CreateIndex(
                name: "IX_CourierVehicles_RegistrationNumber_Status",
                table: "CourierVehicles",
                columns: new[] { "RegistrationNumber", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_CourierVehicles_SidePhoto_Hash",
                table: "CourierVehicles",
                column: "SidePhoto_Hash");

            migrationBuilder.CreateIndex(
                name: "IX_CourierVehicles_Status_Country_SubmittedAtUtc",
                table: "CourierVehicles",
                columns: new[] { "Status", "Country", "SubmittedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_CourierVehicles_UserId_Status",
                table: "CourierVehicles",
                columns: new[] { "UserId", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourierVehicles");
        }
    }
}
