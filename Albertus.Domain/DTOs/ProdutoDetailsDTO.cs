using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    public class ProdutoDetailsDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string? Descricao { get; set; }
        public int CategoriaId { get; set; }
        public string? NomeCategoria { get; set; }
        public string? Marca { get; set; }
        public decimal PrecoCusto { get; set; }
        public decimal PrecoVenda { get; set; }
        public string? Imagem { get; set; }
        public int Estoque { get; set; }
        public int FornecedorId { get; set; }
        public string NomeFornecedor { get; set; }
    }
}