using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    public class VerificarCompraDTO
    {
        public int FornecedorId { get; set; }
        public DateTime DataCompra { get; set; }
        public List<int> ProdutoIds { get; set; } = new();
    }
}