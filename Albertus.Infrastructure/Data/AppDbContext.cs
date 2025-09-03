using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;    // Importa funcionalidades do Entity Framework Core, que fornece suporte ao ORM
using Albertus.Domain.Models;           // Importa o modelo de domínio que será mapeado para o banco de dados

namespace Albertus.Infrastructure.Data
{
    // Define a classe de contexto do banco de dados herdando de DbContext
    public class AppDbContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Produto>(entity =>
            {
                entity.Property(p => p.PrecoCusto)
                      .HasPrecision(18, 2);

                entity.Property(p => p.PrecoVenda)
                      .HasPrecision(18, 2);
            });
        }

        // Construtor que recebe opções de configuração (no caso, string de conexão)
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Representa a tabela "Usuario" no banco de dados
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Fornecedor> Fornecedor { get; set; }
        public DbSet<Produto> Produto { get; set; }
        public DbSet<Cliente> Cliente { get; set; }
    }
}