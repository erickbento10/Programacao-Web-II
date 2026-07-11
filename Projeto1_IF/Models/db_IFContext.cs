using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Projeto1_IF.Models
{
    public partial class db_IFContext : IdentityDbContext<IdentityUser>
    {
        public db_IFContext(DbContextOptions<db_IFContext> options)
            : base(options)
        {
        }

        // Suas tabelas de domínio
        public virtual DbSet<TbAlimento> TbAlimentos { get; set; }
        public virtual DbSet<TbAntropometrium> TbAntropometria { get; set; }
        public virtual DbSet<TbCategoriaMedicamento> TbCategoriaMedicamentos { get; set; }
        public virtual DbSet<TbCidade> TbCidades { get; set; }
        public virtual DbSet<TbContrato> TbContratos { get; set; }
        public virtual DbSet<TbEscalaBristol> TbEscalaBristols { get; set; }
        public virtual DbSet<TbEscalaBristolPacienteConsultum> TbEscalaBristolPacienteConsulta { get; set; }
        public virtual DbSet<TbEstado> TbEstados { get; set; }
        public virtual DbSet<TbExame> TbExames { get; set; }
        public virtual DbSet<TbExameFisico> TbExameFisicos { get; set; }
        public virtual DbSet<TbExameXPaciente> TbExameXPacientes { get; set; }
        public virtual DbSet<TbGrupoPatologico> TbGrupoPatologicos { get; set; }
        public virtual DbSet<TbGrupoPatologicoXPatologium> TbGrupoPatologicoXPatologia { get; set; }
        public virtual DbSet<TbGruposReceitasDespesa> TbGruposReceitasDespesas { get; set; }
        public virtual DbSet<TbHistoriaPatologica> TbHistoriaPatologicas { get; set; }
        public virtual DbSet<TbHistoricoAlimentarNutricional> TbHistoricoAlimentarNutricionals { get; set; }
        public virtual DbSet<TbHistoricoDoencaAtual> TbHistoricoDoencaAtuals { get; set; }
        public virtual DbSet<TbHistoricoSocialAlimentar> TbHistoricoSocialAlimentars { get; set; }
        public virtual DbSet<TbHoraPacienteProfissional> TbHoraPacienteProfissionals { get; set; }
        public virtual DbSet<TbLancarReceitasDespesa> TbLancarReceitasDespesas { get; set; }
        public virtual DbSet<TbMedicamento> TbMedicamentos { get; set; }
        public virtual DbSet<TbMedicoPaciente> TbMedicoPacientes { get; set; }
        public virtual DbSet<TbPaciente> TbPacientes { get; set; }
        public virtual DbSet<TbPai> TbPais { get; set; }
        public virtual DbSet<TbPatologium> TbPatologia { get; set; }
        public virtual DbSet<TbPerguntum> TbPergunta { get; set; }
        public virtual DbSet<TbPlano> TbPlanos { get; set; }
        public virtual DbSet<TbProfissional> TbProfissionals { get; set; }
        public virtual DbSet<TbRastreamentoMetabolico> TbRastreamentoMetabolicos { get; set; }
        public virtual DbSet<TbRastreamentoRespostum> TbRastreamentoResposta { get; set; }
        public virtual DbSet<TbReceitaAlimentarPadrao> TbReceitaAlimentarPadraos { get; set; }
        public virtual DbSet<TbReceitaAlimentarPadraoXAlimento> TbReceitaAlimentarPadraoXAlimentos { get; set; }
        public virtual DbSet<TbReceitaMedicaPadrao> TbReceitaMedicaPadraos { get; set; }
        public virtual DbSet<TbSubstancium> TbSubstancia { get; set; }
        public virtual DbSet<TbSuplemento> TbSuplementos { get; set; }
        public virtual DbSet<TbTipoAcesso> TbTipoAcessos { get; set; }
        public virtual DbSet<TbTipoProfissional> TbTipoProfissionals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // mantém configuração do Identity

            // Exclusão em cascata: Profissional -> Vínculos -> Pacientes
            modelBuilder.Entity<TbMedicoPaciente>()
                .HasOne(mp => mp.IdProfissionalNavigation)
                .WithMany(p => p.TbMedicoPacientes)
                .HasForeignKey(mp => mp.IdProfissional)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TbMedicoPaciente>()
                .HasOne(mp => mp.IdPacienteNavigation)
                .WithMany(p => p.TbMedicoPacientes)
                .HasForeignKey(mp => mp.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade);

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
