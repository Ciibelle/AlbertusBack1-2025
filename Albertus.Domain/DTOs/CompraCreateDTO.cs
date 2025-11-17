using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    public class CompraCreateDTO
    {
        public int FornecedorId { get; set; }
        public DateTime DataCompra { get; set; }
        public List<CompraProdutoDTO> Itens { get; set; } = new();
    }
}