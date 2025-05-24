using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Define o namespace onde esta classe está localizada
namespace Albertus.Domain.DTOs
{
    // DTO (Data Transfer Object) usado para login de usuário
    public class UsuarioLoginDTO
    {
        public string email { get; set; } // Propriedade que armazena o email do usuário
        public string senha { get; set; } // Propriedade que armazena a senha do usuário
    }
}