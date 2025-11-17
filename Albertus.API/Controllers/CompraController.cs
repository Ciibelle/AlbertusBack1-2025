using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Albertus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompraController : ControllerBase
    {
        private readonly ICompraService _compraService;

        public CompraController(ICompraService compraService)
        {
            _compraService = compraService;
        }

        // =========================================
        // Lista todas as compras paginadas para Tabela-Compra
        // =========================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CompraTableDTO>>> GetCompras([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var compras = await _compraService.ListarComprasAsync(page, size);
            return Ok(compras);
        }

        // =========================================
        // Retorna detalhes de uma compra para Verificar-Compra
        // =========================================
        [HttpGet("{id}")]
        public async Task<ActionResult<CompraDetailsDTO>> GetCompra(int id)
        {
            var compra = await _compraService.ObterDetalhesAsync(id);
            if (compra == null)
                return NotFound();

            return Ok(compra);
        }

        [HttpGet("paginado")]
        public async Task<IActionResult> ListarPaginado([FromQuery] int pagina = 1, [FromQuery] int quantidade = 10)
        {
            var resultado = await _compraService.ListarPaginadoAsync(pagina, quantidade);
            return Ok(resultado);
        }

        // =========================================
        // Cria uma nova compra (Nova-Compra)
        // =========================================
        [HttpPost]
        public async Task<ActionResult> CriarCompra([FromBody] CompraCreateDTO dto)
        {
            await _compraService.CadastrarCompraAsync(dto);
            return CreatedAtAction(nameof(GetCompra), new { id = 0 }, dto); // Pode retornar o ID se desejar
        }

        [HttpPost("{id}/confirmar-recebimento")]
        public async Task<ActionResult> ConfirmarRecebimento(int id)
        {
            var sucesso = await _compraService.ConfirmarRecebimentoAsync(id);
            if (!sucesso)
                return NotFound();
            return NoContent();
        }

        //[HttpPost("verificar-semelhantes")]
        //public async Task<IActionResult> VerificarSemelhantes([FromBody] VerificarCompraDTO dto)
        //{
        //    var similares = await _compraService.VerificarSemelhantesAsync(
        //        dto.FornecedorId,
        //        dto.DataCompra,
        //        dto.ProdutoIds
        //    );

        //    return Ok(similares);
        //}

        // =========================================
        // Atualiza uma compra inteira (Verificar-Compra)
        // =========================================
        [HttpPut("{id}")]
        public async Task<ActionResult> AtualizarCompra(int id, [FromBody] CompraUpdateDTO dto)
        {
            var atualizado = await _compraService.AtualizarCompraAsync(id, dto);
            if (!atualizado)
                return NotFound();

            return NoContent();
        }

        // =========================================
        // Exclui uma compra inteira
        // =========================================
        [HttpDelete("{id}")]
        public async Task<ActionResult> ExcluirCompra(int id)
        {
            var excluido = await _compraService.ExcluirCompraAsync(id);
            if (!excluido)
                return NotFound();

            return NoContent();
        }

        // =========================================
        // Exclui um produto específico de uma compra
        // =========================================
        [HttpDelete("{compraId}/produto/{produtoId}")]
        public async Task<ActionResult> ExcluirProdutoDaCompra(int compraId, int produtoId)
        {
            var excluido = await _compraService.ExcluirProdutoDaCompraAsync(compraId, produtoId);
            if (!excluido)
                return NotFound();

            return NoContent();
        }
    }
}