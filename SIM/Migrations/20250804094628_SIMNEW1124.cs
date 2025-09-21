using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIM.Migrations
{
    /// <inheritdoc />
    public partial class SIMNEW1124 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Balance_SIMCard_SIMId",
                table: "Balance");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerSIM_SIMCard_SIMId",
                table: "CustomerSIM");

            migrationBuilder.DropForeignKey(
                name: "FK_SIMpackage_SIMCard_SIMId",
                table: "SIMpackage");

            migrationBuilder.DropColumn(
                name: "SIMId",
                table: "UsageRecord");

            migrationBuilder.DropColumn(
                name: "SIMId",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "SIMId",
                table: "Bill");

            migrationBuilder.RenameColumn(
                name: "SIMId",
                table: "SIMpackage",
                newName: "SIMCardId");

            migrationBuilder.RenameIndex(
                name: "IX_SIMpackage_SIMId",
                table: "SIMpackage",
                newName: "IX_SIMpackage_SIMCardId");

            migrationBuilder.RenameColumn(
                name: "SIMId",
                table: "CustomerSIM",
                newName: "SIMCardId");

            migrationBuilder.RenameIndex(
                name: "IX_CustomerSIM_SIMId",
                table: "CustomerSIM",
                newName: "IX_CustomerSIM_SIMCardId");

            migrationBuilder.RenameColumn(
                name: "SIMId",
                table: "Balance",
                newName: "SIMCardId");

            migrationBuilder.AddForeignKey(
                name: "FK_Balance_SIMCard_SIMCardId",
                table: "Balance",
                column: "SIMCardId",
                principalTable: "SIMCard",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerSIM_SIMCard_SIMCardId",
                table: "CustomerSIM",
                column: "SIMCardId",
                principalTable: "SIMCard",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SIMpackage_SIMCard_SIMCardId",
                table: "SIMpackage",
                column: "SIMCardId",
                principalTable: "SIMCard",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Balance_SIMCard_SIMCardId",
                table: "Balance");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerSIM_SIMCard_SIMCardId",
                table: "CustomerSIM");

            migrationBuilder.DropForeignKey(
                name: "FK_SIMpackage_SIMCard_SIMCardId",
                table: "SIMpackage");

            migrationBuilder.RenameColumn(
                name: "SIMCardId",
                table: "SIMpackage",
                newName: "SIMId");

            migrationBuilder.RenameIndex(
                name: "IX_SIMpackage_SIMCardId",
                table: "SIMpackage",
                newName: "IX_SIMpackage_SIMId");

            migrationBuilder.RenameColumn(
                name: "SIMCardId",
                table: "CustomerSIM",
                newName: "SIMId");

            migrationBuilder.RenameIndex(
                name: "IX_CustomerSIM_SIMCardId",
                table: "CustomerSIM",
                newName: "IX_CustomerSIM_SIMId");

            migrationBuilder.RenameColumn(
                name: "SIMCardId",
                table: "Balance",
                newName: "SIMId");

            migrationBuilder.AddColumn<int>(
                name: "SIMId",
                table: "UsageRecord",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SIMId",
                table: "Payment",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SIMId",
                table: "Bill",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Balance_SIMCard_SIMId",
                table: "Balance",
                column: "SIMId",
                principalTable: "SIMCard",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerSIM_SIMCard_SIMId",
                table: "CustomerSIM",
                column: "SIMId",
                principalTable: "SIMCard",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SIMpackage_SIMCard_SIMId",
                table: "SIMpackage",
                column: "SIMId",
                principalTable: "SIMCard",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
