using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    public class CompraDetailsDTO
    {
        public int Id { get; set; }
        public int FornecedorId { get; set; }
        public string NomeFornecedor { get; set; }
        public DateTime DataCompra { get; set; }
        public decimal ValorTotal { get; set; }
        public List<CompraProdutoDTO> Itens { get; set; } = new();
    }
}