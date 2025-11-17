using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.Models;

// Define o namespace onde esta classe está localizada
namespace Albertus.Domain.DTOs
{
    // DTO (Data Transfer Object) usado para o cadastro de um novo usuário
    public class UsuarioRegisterDTO
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public int Perfil { get; set; }
    }
}