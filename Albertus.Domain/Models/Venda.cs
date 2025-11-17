using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.Models
{
    public class Venda
    {
        public Venda()
        {
            Itens = new List<VendaProduto>();
        }

        public Venda(int clienteId, DateTime dataVenda, FormaPag formaPagamento, bool isRecebimento, bool foiPaga)
        {
            ClienteId = clienteId;
            DataVenda = dataVenda;
            FormaPagamento = formaPagamento;
            IsRecebimento = isRecebimento;
            FoiPaga = foiPaga;
            Status = StatusVenda.Pendente;
            Itens = new List<VendaProduto>();
        }

        public int Id { get; set; }

        // FK - Cliente
        public int? ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        public DateTime DataVenda { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorTotal { get; set; }

        public FormaPag FormaPagamento { get; set; }
        public StatusVenda Status { get; set; }
        public bool IsRecebimento { get; set; } = false;
        public bool FoiPaga { get; set; } = false;


        // Relacionamento com os itens vendidos
        public ICollection<VendaProduto> Itens { get; set; }
    }

    public enum FormaPag
    {
        Dinheiro = 1,
        Pix = 2,
        Cartao = 3,
        Prazo = 4
    }

    public enum StatusVenda
    {
        Pendente = 1,
        Concluido = 2
    }
}