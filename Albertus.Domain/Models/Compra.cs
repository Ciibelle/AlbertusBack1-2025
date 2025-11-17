using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.Models
{
    public class Compra
    {
        public Compra()
        {
            Itens = new List<CompraProduto>();
        }

        public Compra(int fornecedorId, DateTime dataCompra)
        {
            FornecedorId = fornecedorId;
            DataCompra = dataCompra;
            Itens = new List<CompraProduto>();
        }

        public int Id { get; set; }

        // FK - Fornecedor
        public int FornecedorId { get; set; }
        public Fornecedor Fornecedor { get; set; }
        public DateTime DataCompra { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorTotal { get; set; }

        // Relacionamento com os itens comprados
        public ICollection<CompraProduto> Itens { get; set; }
    }
}