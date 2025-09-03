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
        public string nome { get; set; }       // Nome completo do usuário
        public string email { get; set; }      // Email do usuário (usado como login)
        public string senha { get; set; }      // Senha escolhida pelo usuário
        public string Confsenha { get; set; }  // Confirmação da senha (para verificar se digitou corretamente)
        //public PerfilUsuario perfil { get; set; }
    }
}