using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    public class ClienteRegisterDTO
    {
        [Required]
        [MinLength(3)]
        //[RegularExpression(@"^[A-Za-zÀ-ÿ0-9\s]+$", ErrorMessage = "Use apenas letras, números e espaços.")]
        [RegularExpression(@"^[A-Za-zÀ-ÿ\s]+$", ErrorMessage = "Apenas letras e espaços.")]
        public string Nome { get; set; }

        [RegularExpression(@"^(\d{11}|\d{3}\.\d{3}\.\d{3}-\d{2})$", ErrorMessage = "CPF inválido")]
        public string? CPF { get; set; }

        [RegularExpression(@"^(\d{14}|\d{2}\.\d{3}\.\d{3}/\d{4}-\d{2})$", ErrorMessage = "CNPJ inválido")]
        public string? CNPJ { get; set; }

        [Required]
        [RegularExpression(@"^\d{10,11}$", ErrorMessage = "Telefone inválido")]
        public string Telefone { get; set; }

        [RegularExpression(@"^\d{8}$", ErrorMessage = "CEP inválido")]
        public string? CEP { get; set; }
        public string? Endereco { get; set; }
        public int? Numero { get; set; }
        public string? Bairro { get; set; }

        [EmailAddress]
        public string? Email { get; set; }
    }
}