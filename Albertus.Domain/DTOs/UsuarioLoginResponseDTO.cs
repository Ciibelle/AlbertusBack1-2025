using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.Models;

namespace Albertus.Domain.DTOs
{
    public class UsuarioLoginResponseDTO
    {
        public string Token { get; set; }
        public string Nome { get; set; }
        public int Perfil { get; set; }
        public bool SenhaProvisoria { get; set; }
        public bool DadosConfirmados { get; set; }
    }
}