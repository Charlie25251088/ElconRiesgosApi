using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElconRiesgosApi.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarEvaluacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Evaluaciones_Empleados_IdEmpleado",
                table: "Evaluaciones");

            migrationBuilder.RenameColumn(
                name: "IdEmpleado",
                table: "Evaluaciones",
                newName: "EmpleadoId");

            migrationBuilder.RenameIndex(
                name: "IX_Evaluaciones_IdEmpleado",
                table: "Evaluaciones",
                newName: "IX_Evaluaciones_EmpleadoId");

            migrationBuilder.AddColumn<DateTime>(
                name: "Fecha",
                table: "Evaluaciones",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddForeignKey(
                name: "FK_Evaluaciones_Empleados_EmpleadoId",
                table: "Evaluaciones",
                column: "EmpleadoId",
                principalTable: "Empleados",
                principalColumn: "IdEmpleado",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Evaluaciones_Empleados_EmpleadoId",
                table: "Evaluaciones");

            migrationBuilder.DropColumn(
                name: "Fecha",
                table: "Evaluaciones");

            migrationBuilder.RenameColumn(
                name: "EmpleadoId",
                table: "Evaluaciones",
                newName: "IdEmpleado");

            migrationBuilder.RenameIndex(
                name: "IX_Evaluaciones_EmpleadoId",
                table: "Evaluaciones",
                newName: "IX_Evaluaciones_IdEmpleado");

            migrationBuilder.AddForeignKey(
                name: "FK_Evaluaciones_Empleados_IdEmpleado",
                table: "Evaluaciones",
                column: "IdEmpleado",
                principalTable: "Empleados",
                principalColumn: "IdEmpleado",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
