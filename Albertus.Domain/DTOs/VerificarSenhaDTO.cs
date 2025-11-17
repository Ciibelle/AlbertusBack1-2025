using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    public class VerificarSenhaDTO
    {
        public Guid UsuarioId { get; set; }
        public string Senha { get; set; } = string.Empty;
    }
}