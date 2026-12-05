using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Livro> Livros { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<SessaoLeitura> SessoesLeitura { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Não pode existir dois usuários com o mesmo email
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Uma conta Google só pode estar ligada a um usuário (vários usuários sem Google, com null, é permitido)
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.GoogleId)
            .IsUnique();
    }
}
