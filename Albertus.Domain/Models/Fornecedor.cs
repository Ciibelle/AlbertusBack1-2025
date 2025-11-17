using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.Models
{
    public class Fornecedor
    {
        public Fornecedor() { }
        public Fornecedor(string empresa, string representante, string cep, string endereco, int numero, string bairro, string cidade, string estado, string email, string telefone, string cnpj)
        {
            Empresa = empresa;
            Representante = representante;
            CEP = cep;
            Endereco = endereco;
            Numero = numero;
            Bairro = bairro;
            Cidade = cidade;
            Estado = estado;
            Email = email;
            Telefone = telefone;
            CNPJ = cnpj;
        }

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
        public bool Ativo { get; set; } = true;

        //public ICollection<Produto> Produtos { get; set; }
        public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
        public ICollection<Marca> Marcas { get; set; } = new List<Marca>();
    }
}