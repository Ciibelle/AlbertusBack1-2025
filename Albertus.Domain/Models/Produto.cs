using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.Models
{
    public class Produto
    {
        public Produto() { }

        public Produto(string nome, string descricao, string categoria, string marca, decimal precoCusto, decimal precoVenda, string imagem, int estoque, int fornecedorId)
        {
            Nome = nome;
            Descricao = descricao;
            Categoria = categoria;
            Marca = marca;
            PrecoCusto = precoCusto;
            PrecoVenda = precoVenda;
            Imagem = imagem;
            Estoque = estoque;
            FornecedorId = fornecedorId;
        }

        public int Id { get; set; }
        public string Nome { get; set; }
        public string? Descricao { get; set; }
        public string? Categoria { get; set; }
        public string? Marca { get; set; }

        //Foreign Key
        public int FornecedorId { get; set; }
        //Navegação
        public Fornecedor Fornecedor { get; set; }

        public decimal PrecoCusto { get; set; }
        public decimal PrecoVenda { get; set; }
        public string? Imagem { get; set; }

        //[NotMapped] //Não será mapeado no banco
        //public decimal Lucro => PrecoVenda - PrecoCusto;
        public int Estoque { get; set; }
        public bool Ativo { get; set; } = true;
    }
}