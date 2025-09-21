using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIM.Migrations
{
    /// <inheritdoc />
    public partial class SIMNEW0 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "RechargeCardId",
                table: "Payment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RechargeCardId1",
                table: "Payment",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payment_RechargeCardId1",
                table: "Payment",
                column: "RechargeCardId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Payment_RechargeCard_RechargeCardId1",
                table: "Payment",
                column: "RechargeCardId1",
                principalTable: "RechargeCard",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payment_RechargeCard_RechargeCardId1",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_RechargeCardId1",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "RechargeCardId1",
                table: "Payment");

            migrationBuilder.AlterColumn<int>(
                name: "RechargeCardId",
                table: "Payment",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
