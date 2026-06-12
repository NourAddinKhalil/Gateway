using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EBS.Gateway.Migrations
{
    /// <inheritdoc />
    public partial class MultiFieldTranslation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GeoDirectoryTranslations_EntityType_EntityId_LanguageCode",
                table: "GeoDirectoryTranslations");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "GeoDirectoryTranslations",
                newName: "Value");

            migrationBuilder.AddColumn<string>(
                name: "FieldName",
                table: "GeoDirectoryTranslations",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_GeoDirectoryTranslations_EntityType_EntityId_LanguageCode_FieldName",
                table: "GeoDirectoryTranslations",
                columns: new[] { "EntityType", "EntityId", "LanguageCode", "FieldName" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GeoDirectoryTranslations_EntityType_EntityId_LanguageCode_FieldName",
                table: "GeoDirectoryTranslations");

            migrationBuilder.DropColumn(
                name: "FieldName",
                table: "GeoDirectoryTranslations");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "GeoDirectoryTranslations",
                newName: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_GeoDirectoryTranslations_EntityType_EntityId_LanguageCode",
                table: "GeoDirectoryTranslations",
                columns: new[] { "EntityType", "EntityId", "LanguageCode" },
                unique: true);
        }
    }
}
