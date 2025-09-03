using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    internal class UsuarioUpdate
    {
        public class UsuarioUpdateDTO
        {
            public string nome { get; set; } = string.Empty;
            public string email { get; set; } = string.Empty;
            public string senha { get; set; } = string.Empty;
        }

    }
}
