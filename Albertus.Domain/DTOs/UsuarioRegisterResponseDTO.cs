using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.Models;

namespace Albertus.Domain.DTOs
{
    public class UsuarioRegisterResponseDTO
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public int Perfil { get; set; }
        public string SenhaProvisoria { get; set; }
    }
}
