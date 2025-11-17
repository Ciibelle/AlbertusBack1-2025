using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    public class ProdutoTableDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal PrecoVenda { get; set; }
        public int Estoque { get; set; }
        public string NomeFornecedor { get; set; } // Nome da empresa
        public string? NomeCategoria { get; set; } // Nome da categoria
        public string? Imagem { get; set; }
        public bool Ativo { get; set; }
    }
}