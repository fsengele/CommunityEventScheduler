using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommunityEventScheduler.Data.Migrations;

/// <inheritdoc />
public partial class _20261125055222_AddPaymentPlanToEvent : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "BookingAmount",
            table: "Events",
            type: "decimal(18,2)",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "PaymentPlanId",
            table: "Events",
            type: "int",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Events_PaymentPlanId",
            table: "Events",
            column: "PaymentPlanId");

        migrationBuilder.AddForeignKey(
            name: "FK_Events_PaymentPlans_PaymentPlanId",
            table: "Events",
            column: "PaymentPlanId",
            principalTable: "PaymentPlans",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Events_PaymentPlans_PaymentPlanId",
            table: "Events");

        migrationBuilder.DropIndex(
            name: "IX_Events_PaymentPlanId",
            table: "Events");

        migrationBuilder.DropColumn(
            name: "BookingAmount",
            table: "Events");

        migrationBuilder.DropColumn(
            name: "PaymentPlanId",
            table: "Events");
    }
}
