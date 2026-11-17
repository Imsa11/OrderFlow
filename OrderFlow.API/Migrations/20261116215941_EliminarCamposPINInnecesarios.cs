using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrderFlow.API.Migrations
{
    /// <inheritdoc />
    public partial class EliminarCamposPINInnecesarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PinFingerprint",
                table: "usuarios");

            migrationBuilder.DropColumn(
                name: "PinHash",
                table: "usuarios");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PinFingerprint",
                table: "usuarios",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PinHash",
                table: "usuarios",
                type: "text",
                nullable: true);
        }
    }
}
