using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    public class CompraUpdateDTO
    {
        public DateTime DataCompra { get; set; }
        public List<CompraProdutoDTO> Itens { get; set; } = new();
    }
}