using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElconRiesgosApi.Migrations
{
    /// <inheritdoc />
    public partial class RecomendacionIA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Recomendacion",
                table: "Evaluaciones",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Recomendacion",
                table: "Evaluaciones");
        }
    }
}
