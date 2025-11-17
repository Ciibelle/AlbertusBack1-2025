using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    public class MarcaRegisterDTO
    {
        [Required]
        [MinLength(2)]
        [RegularExpression(@"^[A-Za-zÀ-ÿ0-9\s]+$", ErrorMessage = "Use apenas letras, números e espaços.")]
        public string Nome { get; set; } = string.Empty;
    }
}