using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Albertus.Domain.Models;

namespace Albertus.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Produto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Produtos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Produto>(entity =>
            {
                entity.Property(p => p.PrecoCusto)
                      .HasPrecision(18, 2);

                entity.Property(p => p.PrecoVenda)
                      .HasPrecision(18, 2);
            });

            modelBuilder.Entity<CompraProduto>(entity =>
            {
                entity.HasOne(cp => cp.Produto)
                      .WithMany(p => p.Compras)
                      .HasForeignKey(cp => cp.ProdutoId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(cp => cp.Compra)
                      .WithMany(c => c.Itens)
                      .HasForeignKey(cp => cp.CompraId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Produto>(entity =>
            {
                entity.HasOne(p => p.Fornecedor)
                      .WithMany(f => f.Produtos)
                      .HasForeignKey(p => p.FornecedorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<VendaProduto>(entity =>
            {
                entity.HasOne(vp => vp.Produto)
                      .WithMany(p => p.Vendas)
                      .HasForeignKey(vp => vp.ProdutoId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(vp => vp.Venda)
                      .WithMany(v => v.Itens)
                      .HasForeignKey(vp => vp.VendaId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Venda>(entity =>
            {
                entity.HasOne(v => v.Cliente)
                      .WithMany(c => c.Vendas)
                      .HasForeignKey(v => v.ClienteId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(v => v.Status)
                      .HasConversion<string>();

                entity.Property(v => v.FormaPagamento)
                      .HasConversion<string>();
            });

            modelBuilder.Entity<Cliente>().HasData(
                new Cliente
                {
                    Id = 1,
                    Nome = "Não Informado",
                    Telefone = "(00) 00000-0000",
                    Ativo = true
                }
            );

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.Property(u => u.Perfil)
                      .HasConversion<int>();

                entity.HasData(new Usuario
                {
                    Id = Guid.Parse("d2a3f0e4-8f32-4c9a-a4f8-cc4e2f47b8b1"),
                    Nome = "Administrador Master",
                    Email = "adminM@adminM.com",
                    SenhaHash = "$2a$11$JlwOG2..MkbWKkJNg5iM1OxsNKTD1gtAWqWoi5De7P2SewpNj/tHG",
                    Perfil = PerfilUsuario.AdminMaster,
                    SenhaProvisoria = true,
                    DadosConfirmados = false,
                    Ativo = true,
                    TentativasLogin = 0,
                    BloqueadoAte = null,
                    Verificar = false
                });
            });

            modelBuilder.Entity<Fornecedor>()
                .HasMany(f => f.Marcas)
                .WithMany(m => m.Fornecedores)
                .UsingEntity<Dictionary<string, object>>(
                    "FornecedorMarca", // nome da tabela intermediária
                    j => j
                        .HasOne<Marca>()
                        .WithMany()
                        .HasForeignKey("MarcaId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j => j
                        .HasOne<Fornecedor>()
                        .WithMany()
                        .HasForeignKey("FornecedorId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j =>
                    {
                        j.HasKey("FornecedorId", "MarcaId");
                        j.ToTable("FornecedorMarca");
                    }
                );
        }

        // DbSets
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Fornecedor> Fornecedor { get; set; }
        public DbSet<Produto> Produto { get; set; }
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<Compra> Compra { get; set; }
        public DbSet<CompraProduto> CompraProduto { get; set; }
        public DbSet<Venda> Venda { get; set; }
        public DbSet<VendaProduto> VendaProduto { get; set; }
        public DbSet<Marca> Marca { get; set; }
        public DbSet<Categoria> Categoria { get; set; }
    }
}