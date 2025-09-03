using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    public class LoginResponseDTO
    {
        public string Token { get; set; }
        public bool CredencialProvisoriaADM { get; set; }
    }

}
