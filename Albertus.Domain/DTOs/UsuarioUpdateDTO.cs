using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    public class UsuarioUpdateDTO
    {
        public string nome { get; set; }
        public string email { get; set; }
        public string senha { get; set; }
        public string confSenha { get; set; }

        public bool atualizandoSenhaProvisoria { get; set; } = false;
    }
}