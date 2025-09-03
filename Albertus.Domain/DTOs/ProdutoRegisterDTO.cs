using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Albertus.Domain.DTOs
{
    public class ProdutoRegisterDTO
    {
        [Required]
        [MinLength(2)]
        //[RegularExpression(@"^[A-Za-zÀ-ÿ0-9\s]+$", ErrorMessage = "Use apenas letras, números e espaços.")]
        [RegularExpression(@"^[A-Za-zÀ-ÿ0-9\s]+$", ErrorMessage = "Produto deve conter apenas letras e espaços.")]
        public string Nome { get; set; }

        [MinLength(3)]
        //[RegularExpression(@"^[A-Za-zÀ-ÿ0-9\s]+$", ErrorMessage = "Use apenas letras, números e espaços.")]
        [RegularExpression(@"^[A-Za-zÀ-ÿ0-9\s]+$", ErrorMessage = "Descrição deve conter apenas letras e espaços.")]
        public string? Descricao { get; set; }

        [MinLength(3)]
        //[RegularExpression(@"^[A-Za-zÀ-ÿ0-9\s]+$", ErrorMessage = "Use apenas letras, números e espaços.")]
        [RegularExpression(@"^[A-Za-zÀ-ÿ0-9\s]+$", ErrorMessage = "Categoria deve conter apenas letras e espaços.")]
        public string? Categoria { get; set; }

        [MinLength(3)]
        //[RegularExpression(@"^[A-Za-zÀ-ÿ0-9\s]+$", ErrorMessage = "Use apenas letras, números e espaços.")]
        [RegularExpression(@"^[A-Za-zÀ-ÿ0-9\s]+$", ErrorMessage = "Marca deve conter apenas letras e espaços.")]
        public string? Marca { get; set; }

        [Required(ErrorMessage = "Campo obrigatório.")]
        public int FornecedorId { get; set; }

        [Required]
        //[Range(0.01, 9999.99)]
        public decimal PrecoCusto { get; set; }

        [Required]
        //[Range(0.01, 9999.99)]
        public decimal PrecoVenda { get; set; }

        public IFormFile? Imagem { get; set; }

        [Required]
        [Range(1, 9999)]
        public int Estoque { get; set; }
    }
}