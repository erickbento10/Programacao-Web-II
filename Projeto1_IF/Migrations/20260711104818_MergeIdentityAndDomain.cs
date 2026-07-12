using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projeto1_IF.Migrations
{
    /// <inheritdoc />
    public partial class MergeIdentityAndDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__tbAntropo__IdHor__02FC7413",
                table: "tbAntropometria");

            migrationBuilder.DropForeignKey(
                name: "FK__tbAntropo__IdPac__03F0984C",
                table: "tbAntropometria");

            migrationBuilder.DropForeignKey(
                name: "FK__tbCidade__IdEsta__3C69FB99",
                table: "tbCidade");

            migrationBuilder.DropForeignKey(
                name: "FK__tbContrat__IdPla__412EB0B6",
                table: "tbContrato");

            migrationBuilder.DropForeignKey(
                name: "FK__tbEscalaB__IdEsc__17F790F9",
                table: "tbEscalaBristol_Paciente_Consulta");

            migrationBuilder.DropForeignKey(
                name: "FK__tbEscalaB__IdHor__19DFD96B",
                table: "tbEscalaBristol_Paciente_Consulta");

            migrationBuilder.DropForeignKey(
                name: "FK__tbEscalaB__IdPac__18EBB532",
                table: "tbEscalaBristol_Paciente_Consulta");

            migrationBuilder.DropForeignKey(
                name: "FK__tbEstado__IdPais__398D8EEE",
                table: "tbEstado");

            migrationBuilder.DropForeignKey(
                name: "FK__tbExame_X__IdExa__08B54D69",
                table: "tbExame_X_Pacientes");

            migrationBuilder.DropForeignKey(
                name: "FK__tbExame_X__IdPac__09A971A2",
                table: "tbExame_X_Pacientes");

            migrationBuilder.DropForeignKey(
                name: "FK__tbExameFi__IdHor__7A672E12",
                table: "tbExameFisico");

            migrationBuilder.DropForeignKey(
                name: "FK__tbGrupoPa__IdGru__5070F446",
                table: "tbGrupoPatologico_X_Patologia");

            migrationBuilder.DropForeignKey(
                name: "FK__tbGrupoPa__IdPat__5165187F",
                table: "tbGrupoPatologico_X_Patologia");

            migrationBuilder.DropForeignKey(
                name: "FK__tbHistori__IdPac__76969D2E",
                table: "tbHistoriaPatologica");

            migrationBuilder.DropForeignKey(
                name: "FK__tbHistori__IdPat__778AC167",
                table: "tbHistoriaPatologica");

            migrationBuilder.DropForeignKey(
                name: "FK__tbHistori__IdPac__00200768",
                table: "tbHistoricoAlimentarNutricional");

            migrationBuilder.DropForeignKey(
                name: "FK__tbHistori__IdPac__72C60C4A",
                table: "tbHistoricoDoencaAtual");

            migrationBuilder.DropForeignKey(
                name: "FK__tbHistori__IdPat__73BA3083",
                table: "tbHistoricoDoencaAtual");

            migrationBuilder.DropForeignKey(
                name: "FK__tbHistori__IdPac__7D439ABD",
                table: "tbHistoricoSocialAlimentar");

            migrationBuilder.DropForeignKey(
                name: "FK__tbHoraPac__IdPac__6EF57B66",
                table: "tbHoraPaciente_Profissional");

            migrationBuilder.DropForeignKey(
                name: "FK__tbHoraPac__IdPro__6FE99F9F",
                table: "tbHoraPaciente_Profissional");

            migrationBuilder.DropForeignKey(
                name: "FK__tbLancarR__IdRec__1EA48E88",
                table: "tbLancarReceitasDespesas");

            migrationBuilder.DropForeignKey(
                name: "FK__tbMedicam__IdCat__5812160E",
                table: "tbMedicamento");

            migrationBuilder.DropForeignKey(
                name: "FK__tbMedico___IdPac__6B24EA82",
                table: "tbMedico_Paciente");

            migrationBuilder.DropForeignKey(
                name: "FK__tbMedico___IdPro__6C190EBB",
                table: "tbMedico_Paciente");

            migrationBuilder.DropForeignKey(
                name: "FK__tbPacient__IdCid__68487DD7",
                table: "tbPaciente");

            migrationBuilder.DropForeignKey(
                name: "FK__tbPergunt__IdPro__0C85DE4D",
                table: "tbPergunta");

            migrationBuilder.DropForeignKey(
                name: "FK__tbProfiss__IdCid__49C3F6B7",
                table: "tbProfissional");

            migrationBuilder.DropForeignKey(
                name: "FK__tbProfiss__IdCon__47DBAE45",
                table: "tbProfissional");

            migrationBuilder.DropForeignKey(
                name: "FK__tbProfiss__IdTip__48CFD27E",
                table: "tbProfissional");

            migrationBuilder.DropForeignKey(
                name: "FK__tbRastrea__IdHor__1332DBDC",
                table: "tbRastreamentoMetabolico");

            migrationBuilder.DropForeignKey(
                name: "FK__tbRastrea__IdRas__123EB7A3",
                table: "tbRastreamentoMetabolico");

            migrationBuilder.DropForeignKey(
                name: "FK__tbRastrea__IdPer__0F624AF8",
                table: "tbRastreamentoResposta");

            migrationBuilder.DropForeignKey(
                name: "FK__tbReceita__IdPro__5EBF139D",
                table: "tbReceitaAlimentarPadrao");

            migrationBuilder.DropForeignKey(
                name: "FK__tbReceita__IdAli__656C112C",
                table: "tbReceitaAlimentarPadrao_X_Alimento");

            migrationBuilder.DropForeignKey(
                name: "FK__tbReceita__IdRec__6477ECF3",
                table: "tbReceitaAlimentarPadrao_X_Alimento");

            migrationBuilder.DropForeignKey(
                name: "FK__tbReceita__IdPro__619B8048",
                table: "tbReceitaMedicaPadrao");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbTipoPr__358F03BEAA1B9B6E",
                table: "tbTipoProfissional");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbTipoAc__FFC17AE5BEE97553",
                table: "tbTipoAcesso");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbSuplem__EC3A6B160D0E538F",
                table: "tbSuplemento");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbSubsta__13276D321A469721",
                table: "tbSubstancia");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbReceit__E6DF7D77D9F2691C",
                table: "tbReceitaMedicaPadrao");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbReceit__2843B293137E4EBF",
                table: "tbReceitaAlimentarPadrao_X_Alimento");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbReceit__63863561B967240D",
                table: "tbReceitaAlimentarPadrao");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbRastre__ABA70EB6ADFF52D5",
                table: "tbRastreamentoResposta");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbRastre__E5AA062354B3AF6E",
                table: "tbRastreamentoMetabolico");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbProfis__B9503FBCD9D3008C",
                table: "tbProfissional");

            migrationBuilder.DropIndex(
                name: "IX_tbProfissional_Cpf",
                table: "tbProfissional");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbPlano__4C970C540297154D",
                table: "tbPlano");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbPergun__6DC6D9A7D4EDA3D1",
                table: "tbPergunta");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbPatolo__6D573A32CB2159DD",
                table: "tbPatologia");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbPais__FC850A7B0E4B8FB8",
                table: "tbPais");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbPacien__C93DB49B87CE1DFE",
                table: "tbPaciente");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbMedico__1F0BE44C0A2AD1D5",
                table: "tbMedico_Paciente");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbMedica__AC96376E90E9D5E4",
                table: "tbMedicamento");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbLancar__2E531549C4400B28",
                table: "tbLancarReceitasDespesas");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbHoraPa__A67184260E014819",
                table: "tbHoraPaciente_Profissional");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbHistor__7735810FEB315D96",
                table: "tbHistoricoSocialAlimentar");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbHistor__0B5E79E21AD7740A",
                table: "tbHistoricoDoencaAtual");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbHistor__43605910B8D41005",
                table: "tbHistoricoAlimentarNutricional");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbHistor__86BDE8CF1E996F4D",
                table: "tbHistoriaPatologica");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbGrupos__6D0EB5405BF2A8A2",
                table: "tbGruposReceitasDespesas");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbGrupoP__2BA30300C74D500A",
                table: "tbGrupoPatologico_X_Patologia");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbGrupoP__A7D4244D8473F997",
                table: "tbGrupoPatologico");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbExameF__C8897518CD27158B",
                table: "tbExameFisico");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbExame___8F261547D75B06D7",
                table: "tbExame_X_Pacientes");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbExame__0C2F360F255CCA14",
                table: "tbExame");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbEstado__FBB0EDC188F0ED55",
                table: "tbEstado");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbEscala__44B7B8966A35F545",
                table: "tbEscalaBristol_Paciente_Consulta");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbEscala__A6FB417FE5BEBAC8",
                table: "tbEscalaBristol");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbContra__8569F05AC291EB56",
                table: "tbContrato");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbCidade__160879A3F9A62446",
                table: "tbCidade");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbCatego__14A80672AD9984E8",
                table: "tbCategoriaMedicamento");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbAntrop__53A9E5941381DBE2",
                table: "tbAntropometria");

            migrationBuilder.DropPrimaryKey(
                name: "PK__tbAlimen__2406570577A5EC2C",
                table: "tbAlimento");

            migrationBuilder.DropIndex(
                name: "UserNameIndex",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "tbProfissional");

            migrationBuilder.AlterColumn<string>(
                name: "Telefone2",
                table: "tbProfissional",
                type: "varchar(25)",
                unicode: false,
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(25)",
                oldUnicode: false,
                oldMaxLength: 25);

            migrationBuilder.AlterColumn<string>(
                name: "Telefone1",
                table: "tbProfissional",
                type: "varchar(25)",
                unicode: false,
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(25)",
                oldUnicode: false,
                oldMaxLength: 25);

            migrationBuilder.AlterColumn<string>(
                name: "Numero",
                table: "tbProfissional",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldUnicode: false,
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "tbProfissional",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Logradouro",
                table: "tbProfissional",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "IdUser",
                table: "tbProfissional",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<int>(
                name: "IdContrato",
                table: "tbProfissional",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "IdCidade",
                table: "tbProfissional",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "tbProfissional",
                type: "varchar(2)",
                unicode: false,
                maxLength: 2,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(2)",
                oldUnicode: false,
                oldMaxLength: 2);

            migrationBuilder.AlterColumn<string>(
                name: "Especialidade",
                table: "tbProfissional",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "DDD2",
                table: "tbProfissional",
                type: "varchar(2)",
                unicode: false,
                maxLength: 2,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(2)",
                oldUnicode: false,
                oldMaxLength: 2);

            migrationBuilder.AlterColumn<string>(
                name: "DDD1",
                table: "tbProfissional",
                type: "varchar(2)",
                unicode: false,
                maxLength: 2,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(2)",
                oldUnicode: false,
                oldMaxLength: 2);

            migrationBuilder.AlterColumn<string>(
                name: "Cidade",
                table: "tbProfissional",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "CRM_CRN",
                table: "tbProfissional",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldUnicode: false,
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "CPF",
                table: "tbProfissional",
                type: "varchar(11)",
                unicode: false,
                maxLength: 11,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(11)",
                oldUnicode: false,
                oldMaxLength: 11);

            migrationBuilder.AlterColumn<string>(
                name: "CEP",
                table: "tbProfissional",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldUnicode: false,
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "Bairro",
                table: "tbProfissional",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Sexo",
                table: "tbPaciente",
                type: "varchar(1)",
                unicode: false,
                maxLength: 1,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "char(1)",
                oldUnicode: false,
                oldFixedLength: true,
                oldMaxLength: 1);

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbTipoProfissional",
                table: "tbTipoProfissional",
                column: "IdTipoProfissional");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbTipoAcesso",
                table: "tbTipoAcesso",
                column: "IdTipoAcesso");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbSuplemento",
                table: "tbSuplemento",
                column: "IdSuplemento");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbSubstancia",
                table: "tbSubstancia",
                column: "IdSubstancia");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbReceitaMedicaPadrao",
                table: "tbReceitaMedicaPadrao",
                column: "IdReceitaMedicaPadrao");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbReceitaAlimentarPadrao_X_Alimento",
                table: "tbReceitaAlimentarPadrao_X_Alimento",
                column: "IdReceitaAlimentarPadrao_X_Alimento_X_QuantidadeAlimento");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbReceitaAlimentarPadrao",
                table: "tbReceitaAlimentarPadrao",
                column: "IdReceitaAlimentarPadrao");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbRastreamentoResposta",
                table: "tbRastreamentoResposta",
                column: "IdRastreamentoResposta");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbRastreamentoMetabolico",
                table: "tbRastreamentoMetabolico",
                column: "IdRastreamentoMetabolico");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbProfissional",
                table: "tbProfissional",
                column: "IdProfissional");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbPlano",
                table: "tbPlano",
                column: "IdPlano");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbPergunta",
                table: "tbPergunta",
                column: "IdPergunta");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbPatologia",
                table: "tbPatologia",
                column: "IdPatologia");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbPais",
                table: "tbPais",
                column: "IdPais");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbPaciente",
                table: "tbPaciente",
                column: "IdPaciente");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbMedico_Paciente",
                table: "tbMedico_Paciente",
                column: "IdMedico_Paciente");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbMedicamento",
                table: "tbMedicamento",
                column: "IdMedicamento");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbLancarReceitasDespesas",
                table: "tbLancarReceitasDespesas",
                column: "IdLancamento");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbHoraPaciente_Profissional",
                table: "tbHoraPaciente_Profissional",
                column: "IdHoraPaciente_Profissional");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbHistoricoSocialAlimentar",
                table: "tbHistoricoSocialAlimentar",
                column: "IdHistSocialAlimentar");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbHistoricoDoencaAtual",
                table: "tbHistoricoDoencaAtual",
                column: "IdHDA");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbHistoricoAlimentarNutricional",
                table: "tbHistoricoAlimentarNutricional",
                column: "IdHistAlimentarNutricional");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbHistoriaPatologica",
                table: "tbHistoriaPatologica",
                column: "IdHistoriaPatologica");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbGruposReceitasDespesas",
                table: "tbGruposReceitasDespesas",
                column: "IdReceitaDespesa");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbGrupoPatologico_X_Patologia",
                table: "tbGrupoPatologico_X_Patologia",
                column: "IdPatologia_X_GrupoPatologico");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbGrupoPatologico",
                table: "tbGrupoPatologico",
                column: "IdGrupoPatologico");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbExameFisico",
                table: "tbExameFisico",
                column: "IdExameFisico");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbExame_X_Pacientes",
                table: "tbExame_X_Pacientes",
                column: "IdExame_X_Paciente");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbExame",
                table: "tbExame",
                column: "IdExame");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbEstado",
                table: "tbEstado",
                column: "IdEstado");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbEscalaBristol_Paciente_Consulta",
                table: "tbEscalaBristol_Paciente_Consulta",
                column: "IdEscalaBristol_Paciente_Consulta");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbEscalaBristol",
                table: "tbEscalaBristol",
                column: "IdEscalaBristol");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbContrato",
                table: "tbContrato",
                column: "IdContrato");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbCidade",
                table: "tbCidade",
                column: "IdCidade");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbCategoriaMedicamento",
                table: "tbCategoriaMedicamento",
                column: "IdCategoriaMedicamento");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbAntropometria",
                table: "tbAntropometria",
                column: "IdAntropometria");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbAlimento",
                table: "tbAlimento",
                column: "IdAlimento");

            migrationBuilder.CreateIndex(
                name: "IX_tbProfissional_Cpf",
                table: "tbProfissional",
                column: "CPF",
                unique: true,
                filter: "[CPF] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_tbAntropometria_tbHoraPaciente_Profissional_IdHoraPaciente_Profissional",
                table: "tbAntropometria",
                column: "IdHoraPaciente_Profissional",
                principalTable: "tbHoraPaciente_Profissional",
                principalColumn: "IdHoraPaciente_Profissional",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbAntropometria_tbPaciente_IdPaciente",
                table: "tbAntropometria",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbCidade_tbEstado_IdEstado",
                table: "tbCidade",
                column: "IdEstado",
                principalTable: "tbEstado",
                principalColumn: "IdEstado");

            migrationBuilder.AddForeignKey(
                name: "FK_tbContrato_tbPlano_IdPlano",
                table: "tbContrato",
                column: "IdPlano",
                principalTable: "tbPlano",
                principalColumn: "IdPlano",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbEscalaBristol_Paciente_Consulta_tbEscalaBristol_IdEscalaBristol",
                table: "tbEscalaBristol_Paciente_Consulta",
                column: "IdEscalaBristol",
                principalTable: "tbEscalaBristol",
                principalColumn: "IdEscalaBristol",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbEscalaBristol_Paciente_Consulta_tbHoraPaciente_Profissional_IdHora_Paciente_Profissional",
                table: "tbEscalaBristol_Paciente_Consulta",
                column: "IdHora_Paciente_Profissional",
                principalTable: "tbHoraPaciente_Profissional",
                principalColumn: "IdHoraPaciente_Profissional",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbEscalaBristol_Paciente_Consulta_tbPaciente_IdPaciente",
                table: "tbEscalaBristol_Paciente_Consulta",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbEstado_tbPais_IdPais",
                table: "tbEstado",
                column: "IdPais",
                principalTable: "tbPais",
                principalColumn: "IdPais",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbExame_X_Pacientes_tbExame_IdExame",
                table: "tbExame_X_Pacientes",
                column: "IdExame",
                principalTable: "tbExame",
                principalColumn: "IdExame",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbExame_X_Pacientes_tbPaciente_IdPaciente",
                table: "tbExame_X_Pacientes",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbExameFisico_tbHoraPaciente_Profissional_IdHoraPaciente_Profissional",
                table: "tbExameFisico",
                column: "IdHoraPaciente_Profissional",
                principalTable: "tbHoraPaciente_Profissional",
                principalColumn: "IdHoraPaciente_Profissional");

            migrationBuilder.AddForeignKey(
                name: "FK_tbGrupoPatologico_X_Patologia_tbGrupoPatologico_IdGrupoPatologico",
                table: "tbGrupoPatologico_X_Patologia",
                column: "IdGrupoPatologico",
                principalTable: "tbGrupoPatologico",
                principalColumn: "IdGrupoPatologico",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbGrupoPatologico_X_Patologia_tbPatologia_IdPatologia",
                table: "tbGrupoPatologico_X_Patologia",
                column: "IdPatologia",
                principalTable: "tbPatologia",
                principalColumn: "IdPatologia",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbHistoriaPatologica_tbPaciente_IdPaciente",
                table: "tbHistoriaPatologica",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbHistoriaPatologica_tbPatologia_IdPatologia",
                table: "tbHistoriaPatologica",
                column: "IdPatologia",
                principalTable: "tbPatologia",
                principalColumn: "IdPatologia");

            migrationBuilder.AddForeignKey(
                name: "FK_tbHistoricoAlimentarNutricional_tbPaciente_IdPaciente",
                table: "tbHistoricoAlimentarNutricional",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbHistoricoDoencaAtual_tbPaciente_IdPaciente",
                table: "tbHistoricoDoencaAtual",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbHistoricoDoencaAtual_tbPatologia_IdPatologia",
                table: "tbHistoricoDoencaAtual",
                column: "IdPatologia",
                principalTable: "tbPatologia",
                principalColumn: "IdPatologia");

            migrationBuilder.AddForeignKey(
                name: "FK_tbHistoricoSocialAlimentar_tbPaciente_IdPaciente",
                table: "tbHistoricoSocialAlimentar",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbHoraPaciente_Profissional_tbPaciente_IdPaciente",
                table: "tbHoraPaciente_Profissional",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbHoraPaciente_Profissional_tbProfissional_IdProfissional",
                table: "tbHoraPaciente_Profissional",
                column: "IdProfissional",
                principalTable: "tbProfissional",
                principalColumn: "IdProfissional",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbLancarReceitasDespesas_tbGruposReceitasDespesas_IdReceitaDespesa",
                table: "tbLancarReceitasDespesas",
                column: "IdReceitaDespesa",
                principalTable: "tbGruposReceitasDespesas",
                principalColumn: "IdReceitaDespesa",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbMedicamento_tbCategoriaMedicamento_IdCategoriaMedicamento",
                table: "tbMedicamento",
                column: "IdCategoriaMedicamento",
                principalTable: "tbCategoriaMedicamento",
                principalColumn: "IdCategoriaMedicamento",
                onDelete: ReferentialAction.Cascade);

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

            migrationBuilder.AddForeignKey(
                name: "FK_tbPaciente_tbCidade_IdCidade",
                table: "tbPaciente",
                column: "IdCidade",
                principalTable: "tbCidade",
                principalColumn: "IdCidade");

            migrationBuilder.AddForeignKey(
                name: "FK_tbPergunta_tbProfissional_IdProfissional",
                table: "tbPergunta",
                column: "IdProfissional",
                principalTable: "tbProfissional",
                principalColumn: "IdProfissional",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbProfissional_tbCidade_IdCidade",
                table: "tbProfissional",
                column: "IdCidade",
                principalTable: "tbCidade",
                principalColumn: "IdCidade");

            migrationBuilder.AddForeignKey(
                name: "FK_tbProfissional_tbContrato_IdContrato",
                table: "tbProfissional",
                column: "IdContrato",
                principalTable: "tbContrato",
                principalColumn: "IdContrato");

            migrationBuilder.AddForeignKey(
                name: "FK_tbProfissional_tbTipoAcesso_IdTipoAcesso",
                table: "tbProfissional",
                column: "IdTipoAcesso",
                principalTable: "tbTipoAcesso",
                principalColumn: "IdTipoAcesso");

            migrationBuilder.AddForeignKey(
                name: "FK_tbRastreamentoMetabolico_tbHoraPaciente_Profissional_IdHoraPaciente_Profissional",
                table: "tbRastreamentoMetabolico",
                column: "IdHoraPaciente_Profissional",
                principalTable: "tbHoraPaciente_Profissional",
                principalColumn: "IdHoraPaciente_Profissional",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbRastreamentoMetabolico_tbRastreamentoResposta_IdRastreamentoResposta",
                table: "tbRastreamentoMetabolico",
                column: "IdRastreamentoResposta",
                principalTable: "tbRastreamentoResposta",
                principalColumn: "IdRastreamentoResposta",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbRastreamentoResposta_tbPergunta_IdPergunta",
                table: "tbRastreamentoResposta",
                column: "IdPergunta",
                principalTable: "tbPergunta",
                principalColumn: "IdPergunta",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbReceitaAlimentarPadrao_tbProfissional_IdProfissional",
                table: "tbReceitaAlimentarPadrao",
                column: "IdProfissional",
                principalTable: "tbProfissional",
                principalColumn: "IdProfissional");

            migrationBuilder.AddForeignKey(
                name: "FK_tbReceitaAlimentarPadrao_X_Alimento_tbAlimento_IdAlimento",
                table: "tbReceitaAlimentarPadrao_X_Alimento",
                column: "IdAlimento",
                principalTable: "tbAlimento",
                principalColumn: "IdAlimento",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbReceitaAlimentarPadrao_X_Alimento_tbReceitaAlimentarPadrao_IdReceitaAlimentarPadrao",
                table: "tbReceitaAlimentarPadrao_X_Alimento",
                column: "IdReceitaAlimentarPadrao",
                principalTable: "tbReceitaAlimentarPadrao",
                principalColumn: "IdReceitaAlimentarPadrao",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbReceitaMedicaPadrao_tbProfissional_IdProfissional",
                table: "tbReceitaMedicaPadrao",
                column: "IdProfissional",
                principalTable: "tbProfissional",
                principalColumn: "IdProfissional",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbAntropometria_tbHoraPaciente_Profissional_IdHoraPaciente_Profissional",
                table: "tbAntropometria");

            migrationBuilder.DropForeignKey(
                name: "FK_tbAntropometria_tbPaciente_IdPaciente",
                table: "tbAntropometria");

            migrationBuilder.DropForeignKey(
                name: "FK_tbCidade_tbEstado_IdEstado",
                table: "tbCidade");

            migrationBuilder.DropForeignKey(
                name: "FK_tbContrato_tbPlano_IdPlano",
                table: "tbContrato");

            migrationBuilder.DropForeignKey(
                name: "FK_tbEscalaBristol_Paciente_Consulta_tbEscalaBristol_IdEscalaBristol",
                table: "tbEscalaBristol_Paciente_Consulta");

            migrationBuilder.DropForeignKey(
                name: "FK_tbEscalaBristol_Paciente_Consulta_tbHoraPaciente_Profissional_IdHora_Paciente_Profissional",
                table: "tbEscalaBristol_Paciente_Consulta");

            migrationBuilder.DropForeignKey(
                name: "FK_tbEscalaBristol_Paciente_Consulta_tbPaciente_IdPaciente",
                table: "tbEscalaBristol_Paciente_Consulta");

            migrationBuilder.DropForeignKey(
                name: "FK_tbEstado_tbPais_IdPais",
                table: "tbEstado");

            migrationBuilder.DropForeignKey(
                name: "FK_tbExame_X_Pacientes_tbExame_IdExame",
                table: "tbExame_X_Pacientes");

            migrationBuilder.DropForeignKey(
                name: "FK_tbExame_X_Pacientes_tbPaciente_IdPaciente",
                table: "tbExame_X_Pacientes");

            migrationBuilder.DropForeignKey(
                name: "FK_tbExameFisico_tbHoraPaciente_Profissional_IdHoraPaciente_Profissional",
                table: "tbExameFisico");

            migrationBuilder.DropForeignKey(
                name: "FK_tbGrupoPatologico_X_Patologia_tbGrupoPatologico_IdGrupoPatologico",
                table: "tbGrupoPatologico_X_Patologia");

            migrationBuilder.DropForeignKey(
                name: "FK_tbGrupoPatologico_X_Patologia_tbPatologia_IdPatologia",
                table: "tbGrupoPatologico_X_Patologia");

            migrationBuilder.DropForeignKey(
                name: "FK_tbHistoriaPatologica_tbPaciente_IdPaciente",
                table: "tbHistoriaPatologica");

            migrationBuilder.DropForeignKey(
                name: "FK_tbHistoriaPatologica_tbPatologia_IdPatologia",
                table: "tbHistoriaPatologica");

            migrationBuilder.DropForeignKey(
                name: "FK_tbHistoricoAlimentarNutricional_tbPaciente_IdPaciente",
                table: "tbHistoricoAlimentarNutricional");

            migrationBuilder.DropForeignKey(
                name: "FK_tbHistoricoDoencaAtual_tbPaciente_IdPaciente",
                table: "tbHistoricoDoencaAtual");

            migrationBuilder.DropForeignKey(
                name: "FK_tbHistoricoDoencaAtual_tbPatologia_IdPatologia",
                table: "tbHistoricoDoencaAtual");

            migrationBuilder.DropForeignKey(
                name: "FK_tbHistoricoSocialAlimentar_tbPaciente_IdPaciente",
                table: "tbHistoricoSocialAlimentar");

            migrationBuilder.DropForeignKey(
                name: "FK_tbHoraPaciente_Profissional_tbPaciente_IdPaciente",
                table: "tbHoraPaciente_Profissional");

            migrationBuilder.DropForeignKey(
                name: "FK_tbHoraPaciente_Profissional_tbProfissional_IdProfissional",
                table: "tbHoraPaciente_Profissional");

            migrationBuilder.DropForeignKey(
                name: "FK_tbLancarReceitasDespesas_tbGruposReceitasDespesas_IdReceitaDespesa",
                table: "tbLancarReceitasDespesas");

            migrationBuilder.DropForeignKey(
                name: "FK_tbMedicamento_tbCategoriaMedicamento_IdCategoriaMedicamento",
                table: "tbMedicamento");

            migrationBuilder.DropForeignKey(
                name: "FK_tbMedico_Paciente_tbPaciente_IdPaciente",
                table: "tbMedico_Paciente");

            migrationBuilder.DropForeignKey(
                name: "FK_tbMedico_Paciente_tbProfissional_IdProfissional",
                table: "tbMedico_Paciente");

            migrationBuilder.DropForeignKey(
                name: "FK_tbPaciente_tbCidade_IdCidade",
                table: "tbPaciente");

            migrationBuilder.DropForeignKey(
                name: "FK_tbPergunta_tbProfissional_IdProfissional",
                table: "tbPergunta");

            migrationBuilder.DropForeignKey(
                name: "FK_tbProfissional_tbCidade_IdCidade",
                table: "tbProfissional");

            migrationBuilder.DropForeignKey(
                name: "FK_tbProfissional_tbContrato_IdContrato",
                table: "tbProfissional");

            migrationBuilder.DropForeignKey(
                name: "FK_tbProfissional_tbTipoAcesso_IdTipoAcesso",
                table: "tbProfissional");

            migrationBuilder.DropForeignKey(
                name: "FK_tbRastreamentoMetabolico_tbHoraPaciente_Profissional_IdHoraPaciente_Profissional",
                table: "tbRastreamentoMetabolico");

            migrationBuilder.DropForeignKey(
                name: "FK_tbRastreamentoMetabolico_tbRastreamentoResposta_IdRastreamentoResposta",
                table: "tbRastreamentoMetabolico");

            migrationBuilder.DropForeignKey(
                name: "FK_tbRastreamentoResposta_tbPergunta_IdPergunta",
                table: "tbRastreamentoResposta");

            migrationBuilder.DropForeignKey(
                name: "FK_tbReceitaAlimentarPadrao_tbProfissional_IdProfissional",
                table: "tbReceitaAlimentarPadrao");

            migrationBuilder.DropForeignKey(
                name: "FK_tbReceitaAlimentarPadrao_X_Alimento_tbAlimento_IdAlimento",
                table: "tbReceitaAlimentarPadrao_X_Alimento");

            migrationBuilder.DropForeignKey(
                name: "FK_tbReceitaAlimentarPadrao_X_Alimento_tbReceitaAlimentarPadrao_IdReceitaAlimentarPadrao",
                table: "tbReceitaAlimentarPadrao_X_Alimento");

            migrationBuilder.DropForeignKey(
                name: "FK_tbReceitaMedicaPadrao_tbProfissional_IdProfissional",
                table: "tbReceitaMedicaPadrao");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbTipoProfissional",
                table: "tbTipoProfissional");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbTipoAcesso",
                table: "tbTipoAcesso");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbSuplemento",
                table: "tbSuplemento");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbSubstancia",
                table: "tbSubstancia");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbReceitaMedicaPadrao",
                table: "tbReceitaMedicaPadrao");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbReceitaAlimentarPadrao_X_Alimento",
                table: "tbReceitaAlimentarPadrao_X_Alimento");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbReceitaAlimentarPadrao",
                table: "tbReceitaAlimentarPadrao");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbRastreamentoResposta",
                table: "tbRastreamentoResposta");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbRastreamentoMetabolico",
                table: "tbRastreamentoMetabolico");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbProfissional",
                table: "tbProfissional");

            migrationBuilder.DropIndex(
                name: "IX_tbProfissional_Cpf",
                table: "tbProfissional");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbPlano",
                table: "tbPlano");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbPergunta",
                table: "tbPergunta");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbPatologia",
                table: "tbPatologia");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbPais",
                table: "tbPais");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbPaciente",
                table: "tbPaciente");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbMedico_Paciente",
                table: "tbMedico_Paciente");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbMedicamento",
                table: "tbMedicamento");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbLancarReceitasDespesas",
                table: "tbLancarReceitasDespesas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbHoraPaciente_Profissional",
                table: "tbHoraPaciente_Profissional");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbHistoricoSocialAlimentar",
                table: "tbHistoricoSocialAlimentar");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbHistoricoDoencaAtual",
                table: "tbHistoricoDoencaAtual");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbHistoricoAlimentarNutricional",
                table: "tbHistoricoAlimentarNutricional");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbHistoriaPatologica",
                table: "tbHistoriaPatologica");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbGruposReceitasDespesas",
                table: "tbGruposReceitasDespesas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbGrupoPatologico_X_Patologia",
                table: "tbGrupoPatologico_X_Patologia");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbGrupoPatologico",
                table: "tbGrupoPatologico");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbExameFisico",
                table: "tbExameFisico");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbExame_X_Pacientes",
                table: "tbExame_X_Pacientes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbExame",
                table: "tbExame");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbEstado",
                table: "tbEstado");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbEscalaBristol_Paciente_Consulta",
                table: "tbEscalaBristol_Paciente_Consulta");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbEscalaBristol",
                table: "tbEscalaBristol");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbContrato",
                table: "tbContrato");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbCidade",
                table: "tbCidade");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbCategoriaMedicamento",
                table: "tbCategoriaMedicamento");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbAntropometria",
                table: "tbAntropometria");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbAlimento",
                table: "tbAlimento");

            migrationBuilder.DropIndex(
                name: "UserNameIndex",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles");

            migrationBuilder.AlterColumn<string>(
                name: "Telefone2",
                table: "tbProfissional",
                type: "varchar(25)",
                unicode: false,
                maxLength: 25,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(25)",
                oldUnicode: false,
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Telefone1",
                table: "tbProfissional",
                type: "varchar(25)",
                unicode: false,
                maxLength: 25,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(25)",
                oldUnicode: false,
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Numero",
                table: "tbProfissional",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldUnicode: false,
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "tbProfissional",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Logradouro",
                table: "tbProfissional",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdUser",
                table: "tbProfissional",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdContrato",
                table: "tbProfissional",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdCidade",
                table: "tbProfissional",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "tbProfissional",
                type: "varchar(2)",
                unicode: false,
                maxLength: 2,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(2)",
                oldUnicode: false,
                oldMaxLength: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Especialidade",
                table: "tbProfissional",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DDD2",
                table: "tbProfissional",
                type: "varchar(2)",
                unicode: false,
                maxLength: 2,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(2)",
                oldUnicode: false,
                oldMaxLength: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DDD1",
                table: "tbProfissional",
                type: "varchar(2)",
                unicode: false,
                maxLength: 2,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(2)",
                oldUnicode: false,
                oldMaxLength: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cidade",
                table: "tbProfissional",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CRM_CRN",
                table: "tbProfissional",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldUnicode: false,
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CPF",
                table: "tbProfissional",
                type: "varchar(11)",
                unicode: false,
                maxLength: 11,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(11)",
                oldUnicode: false,
                oldMaxLength: 11,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CEP",
                table: "tbProfissional",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldUnicode: false,
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Bairro",
                table: "tbProfissional",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "tbProfissional",
                type: "varchar(150)",
                unicode: false,
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Sexo",
                table: "tbPaciente",
                type: "char(1)",
                unicode: false,
                fixedLength: true,
                maxLength: 1,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(1)",
                oldUnicode: false,
                oldMaxLength: 1);

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbTipoPr__358F03BEAA1B9B6E",
                table: "tbTipoProfissional",
                column: "IdTipoProfissional");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbTipoAc__FFC17AE5BEE97553",
                table: "tbTipoAcesso",
                column: "IdTipoAcesso");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbSuplem__EC3A6B160D0E538F",
                table: "tbSuplemento",
                column: "IdSuplemento");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbSubsta__13276D321A469721",
                table: "tbSubstancia",
                column: "IdSubstancia");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbReceit__E6DF7D77D9F2691C",
                table: "tbReceitaMedicaPadrao",
                column: "IdReceitaMedicaPadrao");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbReceit__2843B293137E4EBF",
                table: "tbReceitaAlimentarPadrao_X_Alimento",
                column: "IdReceitaAlimentarPadrao_X_Alimento_X_QuantidadeAlimento");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbReceit__63863561B967240D",
                table: "tbReceitaAlimentarPadrao",
                column: "IdReceitaAlimentarPadrao");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbRastre__ABA70EB6ADFF52D5",
                table: "tbRastreamentoResposta",
                column: "IdRastreamentoResposta");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbRastre__E5AA062354B3AF6E",
                table: "tbRastreamentoMetabolico",
                column: "IdRastreamentoMetabolico");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbProfis__B9503FBCD9D3008C",
                table: "tbProfissional",
                column: "IdProfissional");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbPlano__4C970C540297154D",
                table: "tbPlano",
                column: "IdPlano");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbPergun__6DC6D9A7D4EDA3D1",
                table: "tbPergunta",
                column: "IdPergunta");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbPatolo__6D573A32CB2159DD",
                table: "tbPatologia",
                column: "IdPatologia");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbPais__FC850A7B0E4B8FB8",
                table: "tbPais",
                column: "IdPais");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbPacien__C93DB49B87CE1DFE",
                table: "tbPaciente",
                column: "IdPaciente");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbMedico__1F0BE44C0A2AD1D5",
                table: "tbMedico_Paciente",
                column: "IdMedico_Paciente");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbMedica__AC96376E90E9D5E4",
                table: "tbMedicamento",
                column: "IdMedicamento");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbLancar__2E531549C4400B28",
                table: "tbLancarReceitasDespesas",
                column: "IdLancamento");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbHoraPa__A67184260E014819",
                table: "tbHoraPaciente_Profissional",
                column: "IdHoraPaciente_Profissional");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbHistor__7735810FEB315D96",
                table: "tbHistoricoSocialAlimentar",
                column: "IdHistSocialAlimentar");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbHistor__0B5E79E21AD7740A",
                table: "tbHistoricoDoencaAtual",
                column: "IdHDA");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbHistor__43605910B8D41005",
                table: "tbHistoricoAlimentarNutricional",
                column: "IdHistAlimentarNutricional");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbHistor__86BDE8CF1E996F4D",
                table: "tbHistoriaPatologica",
                column: "IdHistoriaPatologica");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbGrupos__6D0EB5405BF2A8A2",
                table: "tbGruposReceitasDespesas",
                column: "IdReceitaDespesa");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbGrupoP__2BA30300C74D500A",
                table: "tbGrupoPatologico_X_Patologia",
                column: "IdPatologia_X_GrupoPatologico");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbGrupoP__A7D4244D8473F997",
                table: "tbGrupoPatologico",
                column: "IdGrupoPatologico");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbExameF__C8897518CD27158B",
                table: "tbExameFisico",
                column: "IdExameFisico");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbExame___8F261547D75B06D7",
                table: "tbExame_X_Pacientes",
                column: "IdExame_X_Paciente");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbExame__0C2F360F255CCA14",
                table: "tbExame",
                column: "IdExame");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbEstado__FBB0EDC188F0ED55",
                table: "tbEstado",
                column: "IdEstado");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbEscala__44B7B8966A35F545",
                table: "tbEscalaBristol_Paciente_Consulta",
                column: "IdEscalaBristol_Paciente_Consulta");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbEscala__A6FB417FE5BEBAC8",
                table: "tbEscalaBristol",
                column: "IdEscalaBristol");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbContra__8569F05AC291EB56",
                table: "tbContrato",
                column: "IdContrato");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbCidade__160879A3F9A62446",
                table: "tbCidade",
                column: "IdCidade");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbCatego__14A80672AD9984E8",
                table: "tbCategoriaMedicamento",
                column: "IdCategoriaMedicamento");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbAntrop__53A9E5941381DBE2",
                table: "tbAntropometria",
                column: "IdAntropometria");

            migrationBuilder.AddPrimaryKey(
                name: "PK__tbAlimen__2406570577A5EC2C",
                table: "tbAlimento",
                column: "IdAlimento");

            migrationBuilder.CreateIndex(
                name: "IX_tbProfissional_Cpf",
                table: "tbProfissional",
                column: "CPF",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "([NormalizedUserName] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "([NormalizedName] IS NOT NULL)");

            migrationBuilder.AddForeignKey(
                name: "FK__tbAntropo__IdHor__02FC7413",
                table: "tbAntropometria",
                column: "IdHoraPaciente_Profissional",
                principalTable: "tbHoraPaciente_Profissional",
                principalColumn: "IdHoraPaciente_Profissional");

            migrationBuilder.AddForeignKey(
                name: "FK__tbAntropo__IdPac__03F0984C",
                table: "tbAntropometria",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente");

            migrationBuilder.AddForeignKey(
                name: "FK__tbCidade__IdEsta__3C69FB99",
                table: "tbCidade",
                column: "IdEstado",
                principalTable: "tbEstado",
                principalColumn: "IdEstado");

            migrationBuilder.AddForeignKey(
                name: "FK__tbContrat__IdPla__412EB0B6",
                table: "tbContrato",
                column: "IdPlano",
                principalTable: "tbPlano",
                principalColumn: "IdPlano");

            migrationBuilder.AddForeignKey(
                name: "FK__tbEscalaB__IdEsc__17F790F9",
                table: "tbEscalaBristol_Paciente_Consulta",
                column: "IdEscalaBristol",
                principalTable: "tbEscalaBristol",
                principalColumn: "IdEscalaBristol");

            migrationBuilder.AddForeignKey(
                name: "FK__tbEscalaB__IdHor__19DFD96B",
                table: "tbEscalaBristol_Paciente_Consulta",
                column: "IdHora_Paciente_Profissional",
                principalTable: "tbHoraPaciente_Profissional",
                principalColumn: "IdHoraPaciente_Profissional");

            migrationBuilder.AddForeignKey(
                name: "FK__tbEscalaB__IdPac__18EBB532",
                table: "tbEscalaBristol_Paciente_Consulta",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente");

            migrationBuilder.AddForeignKey(
                name: "FK__tbEstado__IdPais__398D8EEE",
                table: "tbEstado",
                column: "IdPais",
                principalTable: "tbPais",
                principalColumn: "IdPais");

            migrationBuilder.AddForeignKey(
                name: "FK__tbExame_X__IdExa__08B54D69",
                table: "tbExame_X_Pacientes",
                column: "IdExame",
                principalTable: "tbExame",
                principalColumn: "IdExame");

            migrationBuilder.AddForeignKey(
                name: "FK__tbExame_X__IdPac__09A971A2",
                table: "tbExame_X_Pacientes",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente");

            migrationBuilder.AddForeignKey(
                name: "FK__tbExameFi__IdHor__7A672E12",
                table: "tbExameFisico",
                column: "IdHoraPaciente_Profissional",
                principalTable: "tbHoraPaciente_Profissional",
                principalColumn: "IdHoraPaciente_Profissional");

            migrationBuilder.AddForeignKey(
                name: "FK__tbGrupoPa__IdGru__5070F446",
                table: "tbGrupoPatologico_X_Patologia",
                column: "IdGrupoPatologico",
                principalTable: "tbGrupoPatologico",
                principalColumn: "IdGrupoPatologico");

            migrationBuilder.AddForeignKey(
                name: "FK__tbGrupoPa__IdPat__5165187F",
                table: "tbGrupoPatologico_X_Patologia",
                column: "IdPatologia",
                principalTable: "tbPatologia",
                principalColumn: "IdPatologia");

            migrationBuilder.AddForeignKey(
                name: "FK__tbHistori__IdPac__76969D2E",
                table: "tbHistoriaPatologica",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente");

            migrationBuilder.AddForeignKey(
                name: "FK__tbHistori__IdPat__778AC167",
                table: "tbHistoriaPatologica",
                column: "IdPatologia",
                principalTable: "tbPatologia",
                principalColumn: "IdPatologia");

            migrationBuilder.AddForeignKey(
                name: "FK__tbHistori__IdPac__00200768",
                table: "tbHistoricoAlimentarNutricional",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente");

            migrationBuilder.AddForeignKey(
                name: "FK__tbHistori__IdPac__72C60C4A",
                table: "tbHistoricoDoencaAtual",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente");

            migrationBuilder.AddForeignKey(
                name: "FK__tbHistori__IdPat__73BA3083",
                table: "tbHistoricoDoencaAtual",
                column: "IdPatologia",
                principalTable: "tbPatologia",
                principalColumn: "IdPatologia");

            migrationBuilder.AddForeignKey(
                name: "FK__tbHistori__IdPac__7D439ABD",
                table: "tbHistoricoSocialAlimentar",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente");

            migrationBuilder.AddForeignKey(
                name: "FK__tbHoraPac__IdPac__6EF57B66",
                table: "tbHoraPaciente_Profissional",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente");

            migrationBuilder.AddForeignKey(
                name: "FK__tbHoraPac__IdPro__6FE99F9F",
                table: "tbHoraPaciente_Profissional",
                column: "IdProfissional",
                principalTable: "tbProfissional",
                principalColumn: "IdProfissional");

            migrationBuilder.AddForeignKey(
                name: "FK__tbLancarR__IdRec__1EA48E88",
                table: "tbLancarReceitasDespesas",
                column: "IdReceitaDespesa",
                principalTable: "tbGruposReceitasDespesas",
                principalColumn: "IdReceitaDespesa");

            migrationBuilder.AddForeignKey(
                name: "FK__tbMedicam__IdCat__5812160E",
                table: "tbMedicamento",
                column: "IdCategoriaMedicamento",
                principalTable: "tbCategoriaMedicamento",
                principalColumn: "IdCategoriaMedicamento");

            migrationBuilder.AddForeignKey(
                name: "FK__tbMedico___IdPac__6B24EA82",
                table: "tbMedico_Paciente",
                column: "IdPaciente",
                principalTable: "tbPaciente",
                principalColumn: "IdPaciente");

            migrationBuilder.AddForeignKey(
                name: "FK__tbMedico___IdPro__6C190EBB",
                table: "tbMedico_Paciente",
                column: "IdProfissional",
                principalTable: "tbProfissional",
                principalColumn: "IdProfissional");

            migrationBuilder.AddForeignKey(
                name: "FK__tbPacient__IdCid__68487DD7",
                table: "tbPaciente",
                column: "IdCidade",
                principalTable: "tbCidade",
                principalColumn: "IdCidade");

            migrationBuilder.AddForeignKey(
                name: "FK__tbPergunt__IdPro__0C85DE4D",
                table: "tbPergunta",
                column: "IdProfissional",
                principalTable: "tbProfissional",
                principalColumn: "IdProfissional");

            migrationBuilder.AddForeignKey(
                name: "FK__tbProfiss__IdCid__49C3F6B7",
                table: "tbProfissional",
                column: "IdCidade",
                principalTable: "tbCidade",
                principalColumn: "IdCidade");

            migrationBuilder.AddForeignKey(
                name: "FK__tbProfiss__IdCon__47DBAE45",
                table: "tbProfissional",
                column: "IdContrato",
                principalTable: "tbContrato",
                principalColumn: "IdContrato");

            migrationBuilder.AddForeignKey(
                name: "FK__tbProfiss__IdTip__48CFD27E",
                table: "tbProfissional",
                column: "IdTipoAcesso",
                principalTable: "tbTipoAcesso",
                principalColumn: "IdTipoAcesso");

            migrationBuilder.AddForeignKey(
                name: "FK__tbRastrea__IdHor__1332DBDC",
                table: "tbRastreamentoMetabolico",
                column: "IdHoraPaciente_Profissional",
                principalTable: "tbHoraPaciente_Profissional",
                principalColumn: "IdHoraPaciente_Profissional");

            migrationBuilder.AddForeignKey(
                name: "FK__tbRastrea__IdRas__123EB7A3",
                table: "tbRastreamentoMetabolico",
                column: "IdRastreamentoResposta",
                principalTable: "tbRastreamentoResposta",
                principalColumn: "IdRastreamentoResposta");

            migrationBuilder.AddForeignKey(
                name: "FK__tbRastrea__IdPer__0F624AF8",
                table: "tbRastreamentoResposta",
                column: "IdPergunta",
                principalTable: "tbPergunta",
                principalColumn: "IdPergunta");

            migrationBuilder.AddForeignKey(
                name: "FK__tbReceita__IdPro__5EBF139D",
                table: "tbReceitaAlimentarPadrao",
                column: "IdProfissional",
                principalTable: "tbProfissional",
                principalColumn: "IdProfissional");

            migrationBuilder.AddForeignKey(
                name: "FK__tbReceita__IdAli__656C112C",
                table: "tbReceitaAlimentarPadrao_X_Alimento",
                column: "IdAlimento",
                principalTable: "tbAlimento",
                principalColumn: "IdAlimento");

            migrationBuilder.AddForeignKey(
                name: "FK__tbReceita__IdRec__6477ECF3",
                table: "tbReceitaAlimentarPadrao_X_Alimento",
                column: "IdReceitaAlimentarPadrao",
                principalTable: "tbReceitaAlimentarPadrao",
                principalColumn: "IdReceitaAlimentarPadrao");

            migrationBuilder.AddForeignKey(
                name: "FK__tbReceita__IdPro__619B8048",
                table: "tbReceitaMedicaPadrao",
                column: "IdProfissional",
                principalTable: "tbProfissional",
                principalColumn: "IdProfissional");
        }
    }
}
