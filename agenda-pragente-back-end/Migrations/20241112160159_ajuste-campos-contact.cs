using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace agendaPRAgente.Migrations
{
    /// <inheritdoc />
    public partial class ajustecamposcontact : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "numnber",
                table: "contact_phone",
                newName: "number");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "number",
                table: "contact_phone",
                newName: "numnber");
        }
    }
}
