using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Albertus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService _service;

        public ClienteController(IClienteService service)
        {
            _service = service;
        }

        // POST: api/cliente
        [HttpPost]
        public async Task<IActionResult> Cadastrar([FromBody] ClienteRegisterDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState); // evita 500 ou comportamento inesperado

            await _service.CadastrarAsync(dto);
            return Ok(new { mensagem = "Cliente cadastrado com sucesso!" });
        }

        [HttpPost("verificar-semelhantes")]
        public async Task<IActionResult> VerificarSemelhantes([FromBody] ClienteRegisterDTO dto)
        {
            var similares = await _service.VerificarSemelhantesAsync(dto.Nome, dto.Telefone);
            return Ok(similares);
        }

        // GET: api/cliente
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
            var clientes = await _service.ListarTodosAsync();
            return Ok(clientes);
        }

        // GET: api/cliente/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Cliente>> ObterPorId(int id)
        {
            var cliente = await _service.ObterPorIdAsync(id);
            if (cliente == null)
                return NotFound(new { mensagem = "Cliente não encontrado." });

            return Ok(cliente);
        }

        // PUT: api/cliente/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] ClienteRegisterDTO dto)
        {
            var atualizado = await _service.AtualizarAsync(id, dto);

            if (!atualizado)
                return NotFound(new { mensagem = "Cliente não encontrado para atualização." });

            return Ok(new { mensagem = "Cliente atualizado com sucesso!" });
        }

        // PATCH: api/cliente/{id}
        [HttpPatch("{id}")]
        public async Task<IActionResult> AtivarOuDesativar(int id)
        {
            await _service.AtivarOuDesativarAsync(id);
            return Ok(new { mensagem = "Status do cliente atualizado com sucesso." });
        }
    }
}
