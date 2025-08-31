using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace agendaPRAgente.Migrations
{
    /// <inheritdoc />
    public partial class gatewaycustomerid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "gateway_customer_id",
                table: "profile",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "gateway_customer_id",
                table: "profile");
        }
    }
}
