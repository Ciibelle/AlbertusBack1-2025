using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.Models
{
    public class Marca
    {
        public Marca() { }

        public Marca(string nome)
        {
            Nome = nome;
        }

        public int Id { get; set; }
        public string Nome { get; set; }

        public ICollection<Fornecedor> Fornecedores { get; set; } = new List<Fornecedor>();
    }
}