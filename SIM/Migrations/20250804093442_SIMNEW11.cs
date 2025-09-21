using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIM.Migrations
{
    /// <inheritdoc />
    public partial class SIMNEW11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RechargeId",
                table: "Payment",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payment_RechargeId",
                table: "Payment",
                column: "RechargeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payment_RechargeCard_RechargeId",
                table: "Payment",
                column: "RechargeId",
                principalTable: "RechargeCard",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payment_RechargeCard_RechargeId",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_RechargeId",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "RechargeId",
                table: "Payment");
        }
    }
}
