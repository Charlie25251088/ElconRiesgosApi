using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElconRiesgosApi.Migrations
{
    /// <inheritdoc />
    public partial class EvaluacionesIA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Evaluaciones_Empleados_EmpleadoId",
                table: "Evaluaciones");

            migrationBuilder.DropIndex(
                name: "IX_Evaluaciones_EmpleadoId",
                table: "Evaluaciones");

            migrationBuilder.RenameColumn(
                name: "PuntajeTotal",
                table: "Evaluaciones",
                newName: "Puntaje");

            migrationBuilder.RenameColumn(
                name: "EmpleadoId",
                table: "Evaluaciones",
                newName: "Pregunta5");

            migrationBuilder.AddColumn<int>(
                name: "IdEmpleado",
                table: "Evaluaciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Pregunta1",
                table: "Evaluaciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Pregunta2",
                table: "Evaluaciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Pregunta3",
                table: "Evaluaciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Pregunta4",
                table: "Evaluaciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_IdEmpleado",
                table: "Evaluaciones",
                column: "IdEmpleado");

            migrationBuilder.AddForeignKey(
                name: "FK_Evaluaciones_Empleados_IdEmpleado",
                table: "Evaluaciones",
                column: "IdEmpleado",
                principalTable: "Empleados",
                principalColumn: "IdEmpleado",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Evaluaciones_Empleados_IdEmpleado",
                table: "Evaluaciones");

            migrationBuilder.DropIndex(
                name: "IX_Evaluaciones_IdEmpleado",
                table: "Evaluaciones");

            migrationBuilder.DropColumn(
                name: "IdEmpleado",
                table: "Evaluaciones");

            migrationBuilder.DropColumn(
                name: "Pregunta1",
                table: "Evaluaciones");

            migrationBuilder.DropColumn(
                name: "Pregunta2",
                table: "Evaluaciones");

            migrationBuilder.DropColumn(
                name: "Pregunta3",
                table: "Evaluaciones");

            migrationBuilder.DropColumn(
                name: "Pregunta4",
                table: "Evaluaciones");

            migrationBuilder.RenameColumn(
                name: "Puntaje",
                table: "Evaluaciones",
                newName: "PuntajeTotal");

            migrationBuilder.RenameColumn(
                name: "Pregunta5",
                table: "Evaluaciones",
                newName: "EmpleadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluaciones_EmpleadoId",
                table: "Evaluaciones",
                column: "EmpleadoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Evaluaciones_Empleados_EmpleadoId",
                table: "Evaluaciones",
                column: "EmpleadoId",
                principalTable: "Empleados",
                principalColumn: "IdEmpleado",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
