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
        public string Email { get; set; }
        public string Senha { get; set; }
    }
}