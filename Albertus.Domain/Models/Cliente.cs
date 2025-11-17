using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.Models
{
    public class Cliente
    {
        public Cliente() { }

        public Cliente(string nome, string cpf, string cnpj, string telefone, string cep, string endereco, int numero, string bairro, string email)
        {
            Nome = nome;
            CPF = cpf;
            CNPJ = cnpj;
            Telefone = telefone;
            CEP = cep;
            Endereco = endereco;
            Numero = numero;
            Bairro = bairro;
            Email = email;
        }

        public int Id { get; set; }
        public string Nome { get; set; }
        public string? CPF { get; set; }
        public string? CNPJ { get; set; }
        public string Telefone { get; set; }
        public string? CEP { get; set; }
        public string? Endereco { get; set; }
        public int? Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Email { get; set; }
        public bool Ativo { get; set; } = true;

        public ICollection<Venda> Vendas { get; set; }
    }
}
