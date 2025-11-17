using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Albertus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _service;

        public CategoriaController(ICategoriaService service)
        {
            _service = service;
        }

        // POST: api/categoria
        [HttpPost]
        public async Task<IActionResult> Cadastrar([FromBody] CategoriaRegisterDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var categoria = await _service.CadastrarAsync(dto);
                return Ok(new { id = categoria.Id, nome = categoria.Nome });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = $"Erro interno: {ex.Message}" });
            }
        }

        // GET: api/categoria
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var categorias = await _service.ListarTodasAsync();
            return Ok(categorias);
        }

        // GET: api/categoria/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var categoria = await _service.ObterPorIdAsync(id);
            if (categoria == null)
                return NotFound(new { mensagem = "Categoria não encontrada." });

            return Ok(categoria);
        }

        // PUT: api/categoria/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] CategoriaRegisterDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var sucesso = await _service.AtualizarAsync(id, dto);

            if (!sucesso)
                return NotFound(new { mensagem = "Categoria não encontrada para atualização." });

            return Ok(new { mensagem = "Categoria atualizada com sucesso!" });
        }

        // DELETE: api/categoria/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var sucesso = await _service.ExcluirAsync(id);

            if (!sucesso)
                return NotFound(new { mensagem = "Categoria não encontrada para exclusão." });

            return Ok(new { mensagem = "Categoria excluída com sucesso!" });
        }
    }
}