using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.Models;

namespace Albertus.Domain.DTOs
{
    public class VendaDetailsDTO
    {
        public int Id { get; set; }
        public int? ClienteId { get; set; }
        public string NomeCliente { get; set; }
        public DateTime DataVenda { get; set; }
        public decimal ValorTotal { get; set; }
        public FormaPag FormaPagamento { get; set; }
        public StatusVenda Status { get; set; }
        public bool IsRecebimento { get; set; }
        public List<VendaProdutoDTO> Itens { get; set; } = new();
    }
}