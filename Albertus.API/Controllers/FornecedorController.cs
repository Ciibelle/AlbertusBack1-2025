using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Albertus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FornecedorController : ControllerBase
    {
        private readonly IFornecedorService _service;

        public FornecedorController(IFornecedorService service)
        {
            _service = service;
        }

        // POST: api/fornecedor
        [HttpPost]
        public async Task<IActionResult> Cadastrar([FromBody] FornecedorRegisterDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState); // evita 500 ou comportamento inesperado

            await _service.CadastrarAsync(dto);
            return Ok(new { mensagem = "Fornecedor cadastrado com sucesso!" });
        }

        [HttpPost("verificar-semelhantes")]
        public async Task<IActionResult> VerificarSemelhantes([FromBody] FornecedorRegisterDTO dto)
        {
            var similares = await _service.VerificarSemelhantesAsync(dto.Empresa, dto.Representante, dto.Telefone);
            return Ok(similares);
        }

        // GET: api/fornecedor
        [HttpGet("paginado")]
        public async Task<IActionResult> ListarPaginado([FromQuery] int pagina = 1, [FromQuery] int quantidade = 10)
        {
            var resultado = await _service.ListarPaginadoAsync(pagina, quantidade);
            return Ok(resultado);
        }

        [HttpGet("desativados")]
        public async Task<IActionResult> ListarDesativados([FromQuery] int pagina = 1, [FromQuery] int quantidade = 10)
        {
            var resultado = await _service.ListarDesativadosAsync(pagina, quantidade);
            return Ok(resultado);
        }

        [HttpGet("todos")]
        public async Task<IActionResult> Listar()
        {
            var fornecedores = await _service.ListarTodosAsync();
            return Ok(fornecedores);
        }

        // GET: api/fornecedor/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Fornecedor>> ObterPorId(int id)
        {
            var fornecedor = await _service.ObterPorIdAsync(id);
            if (fornecedor == null)
                return NotFound(new { mensagem = "Fornecedor não encontrado." });

            return Ok(fornecedor);
        }

        // PUT: api/fornecedor/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] FornecedorRegisterDTO dto)
        {
            var atualizado = await _service.AtualizarAsync(id, dto);

            if (!atualizado)
                return NotFound(new { mensagem = "Fornecedor não encontrado para atualização." });

            return Ok(new { mensagem = "Fornecedor atualizado com sucesso!" });
        }

        // PATCH: api/fornecedor/{id}
        [HttpPatch("{id}")]
        public async Task<IActionResult> AtivarOuDesativar(int id)
        {
            await _service.AtivarOuDesativarAsync(id);
            return Ok(new { mensagem = "Status do fornecedor atualizado com sucesso." });
        }
    }
}