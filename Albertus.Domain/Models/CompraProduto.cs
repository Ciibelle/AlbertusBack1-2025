using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.Models
{
    public class CompraProduto
    {
        public CompraProduto() { }

        public CompraProduto(int produtoId, decimal valorUnitario, int quantidade)
        {
            ProdutoId = produtoId;
            ValorUnitario = valorUnitario;
            Quantidade = quantidade;
        }

        public int Id { get; set; }

        // FK - Compra
        public int CompraId { get; set; }
        public Compra Compra { get; set; }

        // FK - Produto
        public int ProdutoId { get; set; }
        public Produto Produto { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorUnitario { get; set; }
        public int Quantidade { get; set; }

        public decimal ValorTotal => ValorUnitario * Quantidade;
    }
}