using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    public class FornecedorTableDTO
    {
        public int Id { get; set; }
        public string Empresa { get; set; }
        public string Representante { get; set; }
        public string Telefone { get; set; }
        public string CNPJ { get; set; }
        public bool Ativo { get; set; }
    }
}
