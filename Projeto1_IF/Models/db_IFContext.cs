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

        public virtual DbSet<TbProfissional> TbProfissionals { get; set; }
        public virtual DbSet<TbPaciente> TbPacientes { get; set; }
        public virtual DbSet<TbMedicoPaciente> TbMedicoPacientes { get; set; }
        public virtual DbSet<TbAlimento> TbAlimentos { get; set; } // <-- adicionado

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cascade delete: ao excluir paciente, remove vínculos
            modelBuilder.Entity<TbMedicoPaciente>()
                .HasOne(mp => mp.IdPacienteNavigation)
                .WithMany(p => p.TbMedicoPacientes)
                .HasForeignKey(mp => mp.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade);

            // Cascade delete: ao excluir profissional, remove vínculos
            modelBuilder.Entity<TbMedicoPaciente>()
                .HasOne(mp => mp.IdProfissionalNavigation)
                .WithMany(m => m.TbMedicoPacientes)
                .HasForeignKey(mp => mp.IdProfissional)
                .OnDelete(DeleteBehavior.Cascade);

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
