using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravailPr2.Migrations
{
    /// <inheritdoc />
    public partial class AjoutAuteur : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Auteur",
                table: "Experiences",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Auteur",
                table: "Experiences");
        }
    }
}
