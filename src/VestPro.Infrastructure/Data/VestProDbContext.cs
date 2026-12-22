using Microsoft.EntityFrameworkCore;
using VestPro.Domain.Entities;

namespace VestPro.Infrastructure.Data;

public class VestProDbContext : DbContext
{
    public VestProDbContext(DbContextOptions<VestProDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Marca> Marcas => Set<Marca>();
    public DbSet<Cor> Cores => Set<Cor>();
    public DbSet<Tamanho> Tamanhos => Set<Tamanho>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<ProdutoVariacao> Variacoes => Set<ProdutoVariacao>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Venda> Vendas => Set<Venda>();
    public DbSet<ItemVenda> ItensVenda => Set<ItemVenda>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produto>(entity =>
        {
            entity.Property(p => p.PrecoCompra).HasPrecision(18, 2);
            entity.Property(p => p.PrecoVenda).HasPrecision(18, 2);
            entity.Property(p => p.PrecoPromocional).HasPrecision(18, 2);
            entity.HasIndex(p => p.CodigoAuto).IsUnique();
            entity.HasIndex(p => p.Nome);

            entity.HasOne(p => p.Marca)
                  .WithMany()
                  .HasForeignKey(p => p.MarcaId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProdutoVariacao>(entity =>
        {
            entity.HasOne(v => v.Produto)
                  .WithMany(p => p.Variacoes)
                  .HasForeignKey(v => v.ProdutoId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(v => v.Cor)
                  .WithMany()
                  .HasForeignKey(v => v.CorId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(v => v.Tamanho)
                  .WithMany()
                  .HasForeignKey(v => v.TamanhoId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(v => v.CodigoBarras);
            entity.HasIndex(v => new { v.ProdutoId, v.CorId, v.TamanhoId, v.VolumeMl, v.TipoPerfume });
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasIndex(c => c.Telefone);
            entity.HasIndex(c => c.NomeCompleto);
            entity.HasOne(c => c.Vendedor)
                  .WithMany()
                  .HasForeignKey(c => c.VendedorId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Venda>(entity =>
        {
            entity.Property(v => v.Subtotal).HasPrecision(18, 2);
            entity.Property(v => v.Desconto).HasPrecision(18, 2);
            entity.Property(v => v.Total).HasPrecision(18, 2);
            entity.Property(v => v.ValorRecebido).HasPrecision(18, 2);
            entity.Property(v => v.Troco).HasPrecision(18, 2);
            entity.HasIndex(v => v.DataHora);
            entity.HasOne(v => v.Cliente)
                  .WithMany()
                  .HasForeignKey(v => v.ClienteId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ItemVenda>(entity =>
        {
            entity.Property(i => i.PrecoUnitario).HasPrecision(18, 2);
            entity.Property(i => i.Subtotal).HasPrecision(18, 2);

            entity.HasOne(i => i.ProdutoVariacao)
                  .WithMany()
                  .HasForeignKey(i => i.ProdutoVariacaoId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        base.OnModelCreating(modelBuilder);
    }
}