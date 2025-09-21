using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIM.Migrations
{
    /// <inheritdoc />
    public partial class NewSIM : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AddonService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AddonService", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "package",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_package", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PackageAddonService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    packageId = table.Column<int>(type: "int", nullable: false),
                    AddonServiceId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageAddonService", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackageAddonService_AddonService_AddonServiceId",
                        column: x => x.AddonServiceId,
                        principalTable: "AddonService",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PackageAddonService_package_packageId",
                        column: x => x.packageId,
                        principalTable: "package",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SIMpackage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    Startdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Enddate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SIMId = table.Column<int>(type: "int", nullable: false),
                    AutoRenew = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SIMpackage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SIMpackage_SIMCard_SIMId",
                        column: x => x.SIMId,
                        principalTable: "SIMCard",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SIMpackage_package_PackageId",
                        column: x => x.PackageId,
                        principalTable: "package",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PackageAddonService_AddonServiceId",
                table: "PackageAddonService",
                column: "AddonServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageAddonService_packageId",
                table: "PackageAddonService",
                column: "packageId");

            migrationBuilder.CreateIndex(
                name: "IX_SIMpackage_PackageId",
                table: "SIMpackage",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_SIMpackage_SIMId",
                table: "SIMpackage",
                column: "SIMId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PackageAddonService");

            migrationBuilder.DropTable(
                name: "SIMpackage");

            migrationBuilder.DropTable(
                name: "AddonService");

            migrationBuilder.DropTable(
                name: "package");
        }
    }
}
