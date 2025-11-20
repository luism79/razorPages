using Microsoft.EntityFrameworkCore;
using RazorPagesFilmes.Model;

namespace RazorPagesFilmes.Data
{
    public class FilmesContext : DbContext
    {
        public FilmesContext (DbContextOptions<FilmesContext> options)
            : base(options)
        {
        }

        public DbSet<RazorPagesFilmes.Model.Filme> Filme { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RazorPagesFilmes.Model.Filme>(entity =>
                entity.Property(e => e.Preco)
                .HasDefaultValue(0));

            modelBuilder.Entity<RazorPagesFilmes.Model.Filme>(entity => entity
                .ToTable(b => b.HasCheckConstraint("ck_avaliacao", "avaliacao >= 0 and avaliacao <= 10"))
                .Property(e => e.Avaliacao)
                .HasDefaultValue(0));

            base.OnModelCreating(modelBuilder);

            // Configura o nome da tabela em minúsculas (convenção PostgreSQL)
            // Isso evita o uso de aspas duplas e permite consultas sem aspas
            modelBuilder.Entity<RazorPagesFilmes.Model.Filme>()
                .ToTable("filmes");
        }
    }
}
