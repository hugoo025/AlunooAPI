using AlunooAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlunooAPI.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options)
            : base(options)
        {
        }

        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Curso> Cursos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Aluno>()
                .HasOne(a => a.Curso)
                .WithMany(c => c.Alunos)
                .HasForeignKey(a => a.CursoId)
                .IsRequired();

            modelBuilder.Entity<Aluno>()
                .Property(a => a.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Aluno>()
                .Property(a => a.Email)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<Curso>()
                .Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(150);
        }
    }
}