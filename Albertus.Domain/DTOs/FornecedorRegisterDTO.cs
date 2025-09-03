using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albertus.Domain.DTOs
{
    public class FornecedorRegisterDTO
    {
        [Required]
        [MinLength(3)]
        //[RegularExpression(@"^[A-Za-zÀ-ÿ0-9\s]+$", ErrorMessage = "Use apenas letras, números e espaços.")]
        [RegularExpression(@"^[A-Za-zÀ-ÿ\s]+$", ErrorMessage = "Empresa deve conter apenas letras e espaços.")]
        public string Empresa { get; set; }

        [Required]
        [MinLength(3)]
        //[RegularExpression(@"^[A-Za-zÀ-ÿ0-9\s]+$", ErrorMessage = "Use apenas letras, números e espaços.")]
        [RegularExpression(@"^[A-Za-zÀ-ÿ\s]+$", ErrorMessage = "Representante deve conter apenas letras e espaços.")]
        public string Representante { get; set; }

        [RegularExpression(@"^\d{8}$", ErrorMessage = "CEP inválido")]
        public string? CEP { get; set; }
        public string? Endereco { get; set; }
        public int? Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [RegularExpression(@"^\d{10,11}$", ErrorMessage = "Telefone inválido")]
        public string Telefone { get; set; }

        [RegularExpression(@"^\d{14}$", ErrorMessage = "CNPJ inválido")]
        public string? CNPJ { get; set; }
    }
}