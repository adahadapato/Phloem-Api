using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phloem.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDishPronunciation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Aliases",
                table: "DishCatalogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValueSql: "N'[]'");

            migrationBuilder.AddColumn<string>(
                name: "PronunciationAudio_ContentType",
                table: "DishCatalogs",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "PronunciationAudio_FileSizeBytes",
                table: "DishCatalogs",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PronunciationAudio_Hash",
                table: "DishCatalogs",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PronunciationAudio_Path",
                table: "DishCatalogs",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PronunciationGuide",
                table: "DishCatalogs",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Aliases",
                table: "DishCatalogs");

            migrationBuilder.DropColumn(
                name: "PronunciationAudio_ContentType",
                table: "DishCatalogs");

            migrationBuilder.DropColumn(
                name: "PronunciationAudio_FileSizeBytes",
                table: "DishCatalogs");

            migrationBuilder.DropColumn(
                name: "PronunciationAudio_Hash",
                table: "DishCatalogs");

            migrationBuilder.DropColumn(
                name: "PronunciationAudio_Path",
                table: "DishCatalogs");

            migrationBuilder.DropColumn(
                name: "PronunciationGuide",
                table: "DishCatalogs");
        }
    }
}
