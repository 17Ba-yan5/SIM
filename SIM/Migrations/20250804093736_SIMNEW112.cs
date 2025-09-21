using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIM.Migrations
{
    /// <inheritdoc />
    public partial class SIMNEW112 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payment_RechargeCard_RechargeId",
                table: "Payment");

            migrationBuilder.RenameColumn(
                name: "RechargeId",
                table: "Payment",
                newName: "RechargeCardId");

            migrationBuilder.RenameIndex(
                name: "IX_Payment_RechargeId",
                table: "Payment",
                newName: "IX_Payment_RechargeCardId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payment_RechargeCard_RechargeCardId",
                table: "Payment",
                column: "RechargeCardId",
                principalTable: "RechargeCard",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payment_RechargeCard_RechargeCardId",
                table: "Payment");

            migrationBuilder.RenameColumn(
                name: "RechargeCardId",
                table: "Payment",
                newName: "RechargeId");

            migrationBuilder.RenameIndex(
                name: "IX_Payment_RechargeCardId",
                table: "Payment",
                newName: "IX_Payment_RechargeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payment_RechargeCard_RechargeId",
                table: "Payment",
                column: "RechargeId",
                principalTable: "RechargeCard",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
