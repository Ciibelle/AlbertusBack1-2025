using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.Models
{
    public class VendaProduto
    {
        public VendaProduto() { }

        public VendaProduto(int produtoId, decimal valorUnitario, int quantidade)
        {
            ProdutoId = produtoId;
            ValorUnitario = valorUnitario;
            Quantidade = quantidade;
        }

        public int Id { get; set; }

        // FK - Venda
        public int VendaId { get; set; }
        public Venda Venda { get; set; }

        // FK - Produto
        public int ProdutoId { get; set; }
        public Produto Produto { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorUnitario { get; set; }
        public int Quantidade { get; set; }

        public decimal ValorTotal => ValorUnitario * Quantidade;
    }
}