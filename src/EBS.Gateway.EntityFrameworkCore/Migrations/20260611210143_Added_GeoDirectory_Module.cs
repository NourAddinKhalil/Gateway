using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EBS.Gateway.Migrations
{
    /// <inheritdoc />
    public partial class Added_GeoDirectory_Module : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GeoDirectoryCountries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    DefaultName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Nationality = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeoDirectoryCountries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GeoDirectoryTranslations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntityType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LanguageCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeoDirectoryTranslations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GeoDirectoryGovernorates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DefaultName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeoDirectoryGovernorates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GeoDirectoryGovernorates_GeoDirectoryCountries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "GeoDirectoryCountries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GeoDirectoryDistricts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GovernorateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DefaultName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeoDirectoryDistricts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GeoDirectoryDistricts_GeoDirectoryGovernorates_GovernorateId",
                        column: x => x.GovernorateId,
                        principalTable: "GeoDirectoryGovernorates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GeoDirectorySubDistricts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DistrictId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DefaultName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeoDirectorySubDistricts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GeoDirectorySubDistricts_GeoDirectoryDistricts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "GeoDirectoryDistricts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GeoDirectoryVillages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubDistrictId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DefaultName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeoDirectoryVillages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GeoDirectoryVillages_GeoDirectorySubDistricts_SubDistrictId",
                        column: x => x.SubDistrictId,
                        principalTable: "GeoDirectorySubDistricts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GeoDirectoryCountries_Code",
                table: "GeoDirectoryCountries",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GeoDirectoryDistricts_Code",
                table: "GeoDirectoryDistricts",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_GeoDirectoryDistricts_GovernorateId",
                table: "GeoDirectoryDistricts",
                column: "GovernorateId");

            migrationBuilder.CreateIndex(
                name: "IX_GeoDirectoryGovernorates_Code",
                table: "GeoDirectoryGovernorates",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_GeoDirectoryGovernorates_CountryId",
                table: "GeoDirectoryGovernorates",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_GeoDirectorySubDistricts_Code",
                table: "GeoDirectorySubDistricts",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_GeoDirectorySubDistricts_DistrictId",
                table: "GeoDirectorySubDistricts",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_GeoDirectoryTranslations_EntityId_LanguageCode",
                table: "GeoDirectoryTranslations",
                columns: new[] { "EntityId", "LanguageCode" });

            migrationBuilder.CreateIndex(
                name: "IX_GeoDirectoryTranslations_EntityType_EntityId_LanguageCode",
                table: "GeoDirectoryTranslations",
                columns: new[] { "EntityType", "EntityId", "LanguageCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GeoDirectoryVillages_Code",
                table: "GeoDirectoryVillages",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_GeoDirectoryVillages_SubDistrictId",
                table: "GeoDirectoryVillages",
                column: "SubDistrictId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GeoDirectoryTranslations");

            migrationBuilder.DropTable(
                name: "GeoDirectoryVillages");

            migrationBuilder.DropTable(
                name: "GeoDirectorySubDistricts");

            migrationBuilder.DropTable(
                name: "GeoDirectoryDistricts");

            migrationBuilder.DropTable(
                name: "GeoDirectoryGovernorates");

            migrationBuilder.DropTable(
                name: "GeoDirectoryCountries");
        }
    }
}
