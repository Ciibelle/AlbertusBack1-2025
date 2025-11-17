using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;

namespace Albertus.Domain.DTOs
{
    public class FornecedorDetailsDTO
    {
        public int Id { get; set; }
        public string Empresa { get; set; }
        public string Representante { get; set; }
        public string? CEP { get; set; }
        public string? Endereco { get; set; }
        public int? Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public string? Email { get; set; }
        public string Telefone { get; set; }
        public string CNPJ { get; set; }

        public List<MarcaTableDTO> Marcas { get; set; } = new();
    }
}