using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.Models;

namespace Albertus.Domain.DTOs
{
    public class VendaCreateDTO
    {
        public int? ClienteId { get; set; }
        public decimal? ValorTotal { get; set; }
        public FormaPag FormaPagamento { get; set; }
        public bool IsRecebimento { get; set; } = false;
        public List<VendaProdutoDTO> Itens { get; set; } = new();
    }
}