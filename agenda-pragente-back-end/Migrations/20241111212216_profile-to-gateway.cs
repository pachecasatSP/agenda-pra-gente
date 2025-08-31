using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace agendaPRAgente.Migrations
{
    /// <inheritdoc />
    public partial class profiletogateway : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "telephone",
                table: "profile",
                newName: "waba_telephone");

            migrationBuilder.AddColumn<string>(
                name: "document_number",
                table: "profile",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "contact_phone",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    numnber = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "text", nullable: true),
                    profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contact_phone", x => x.id);
                    table.ForeignKey(
                        name: "fk_contact_phone_profiles_profile_id",
                        column: x => x.profile_id,
                        principalTable: "profile",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_contact_phone_profile_id",
                table: "contact_phone",
                column: "profile_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "contact_phone");

            migrationBuilder.DropColumn(
                name: "document_number",
                table: "profile");

            migrationBuilder.RenameColumn(
                name: "waba_telephone",
                table: "profile",
                newName: "telephone");
        }
    }
}
