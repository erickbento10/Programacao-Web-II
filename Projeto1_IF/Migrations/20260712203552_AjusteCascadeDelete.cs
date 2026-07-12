using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projeto1_IF.Migrations
{
    public partial class AjusteCascadeDelete : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
     name: "FK_tbMedico_Paciente_tbPaciente_IdPaciente",
     table: "tbMedico_Paciente");

            migrationBuilder.DropForeignKey(
                name: "FK_tbMedico_Paciente_tbProfissional_IdProfissional",
                table: "tbMedico_Paciente");

            migrationBuilder.AddForeignKey(
                name: "FK_tbMedico_Paciente_tbPaciente_IdPaciente",
                table: "tbMedico_Paciente",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbMedico_Paciente_tbProfissional_IdProfissional",
                table: "tbMedico_Paciente",
                column: "IdProfissional",
                principalTable: "tbProfissional",
                principalColumn: "IdProfissional",
                onDelete: ReferentialAction.Cascade);

        }
    }
}
