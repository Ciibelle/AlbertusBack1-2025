using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    public class CompraTableDTO
    {
        public int Id { get; set; }
        public string NomeFornecedor { get; set; }
        public decimal ValorTotal { get; set; }
        public DateTime DataCompra { get; set; }
    }
}