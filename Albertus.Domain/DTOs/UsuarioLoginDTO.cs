using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.Models;

// Define o namespace onde esta classe está localizada
namespace Albertus.Domain.DTOs
{
    // DTO (Data Transfer Object) usado para login de usuário
    public class UsuarioLoginDTO
    {
        //public string Token { get; set; }
        //public string nome { get; set; }
        public string email { get; set; } // Propriedade que armazena o email do usuário
        public string senha { get; set; }
        //public PerfilUsuario perfil { get; set; }
        //public bool senhaProvisoria { get; set; }
    }
}