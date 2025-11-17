using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Albertus.Domain.Models;

namespace Albertus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendaController : ControllerBase
    {
        private readonly IVendaService _vendaService;

        public VendaController(IVendaService vendaService)
        {
            _vendaService = vendaService;
        }

        // =========================================
        // Lista todas as vendas paginadas para Tabela-Venda
        // =========================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VendaTableDTO>>> GetVendas([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var vendas = await _vendaService.ListarVendasAsync(page, size);
            return Ok(vendas);
        }

        // =========================================
        // Retorna detalhes de uma venda (Ver Mais)
        // =========================================
        [HttpGet("{id}")]
        public async Task<ActionResult<VendaDetailsDTO>> GetVenda(int id)
        {
            var venda = await _vendaService.ObterDetalhesAsync(id);
            if (venda == null)
                return NotFound();

            return Ok(venda);
        }

        [HttpGet("cliente/{clienteId}")]
        public async Task<ActionResult<IEnumerable<VendaTableDTO>>> GetVendasCliente(int clienteId)
        {
            try
            {
                var vendasCliente = await _vendaService.ListarVendasAPrazoPorClienteAsync(clienteId);
                return Ok(vendasCliente);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = ex.Message });
            }
        }

        [HttpPut("receber")]
        public async Task<ActionResult> ReceberVendas([FromBody] ReceberVendasDTO dto)
        {
            if (dto?.Ids == null || !dto.Ids.Any())
                return BadRequest(new { mensagem = "Nenhuma venda selecionada." });

            var novaVendaId = await _vendaService.ReceberVendasAsync(dto.Ids, dto.FormaPagamento);

            return Ok(new { mensagem = "Vendas marcadas como concluídas com sucesso.", novaVendaId });
        }

        // =========================================
        // Cria uma nova venda (Nova Venda)
        // =========================================
        [HttpPost]
        public async Task<ActionResult> CriarVenda([FromBody] VendaCreateDTO dto)
        {
            try
            {
                var id = await _vendaService.CadastrarVendaAsync(dto);

                // retornar o objeto criado
                var created = await _vendaService.ObterDetalhesAsync(id);

                return CreatedAtAction(nameof(GetVenda), new { id = id }, created);
            }
            catch (Exception ex)
            {
                // Retorna a mensagem do erro para o front
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        // =========================================
        // Atualiza/edita uma venda existente
        // =========================================
        //[HttpPut("{id}")]
        //public async Task<ActionResult> AtualizarVenda(int id, [FromBody] VendaUpdateDTO dto)
        //{
        //    var atualizado = await _vendaService.AtualizarVendaAsync(id, dto);
        //    if (!atualizado)
        //        return NotFound();

        //    return NoContent();
        //}

        // =========================================
        // Exclui uma venda inteira
        // =========================================
        [HttpDelete("{id}")]
        public async Task<ActionResult> ExcluirVenda(int id)
        {
            try
            {
                var excluido = await _vendaService.ExcluirVendaAsync(id);
                if (!excluido)
                    return NotFound(new { mensagem = "Venda não encontrada." });

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
    }
}
