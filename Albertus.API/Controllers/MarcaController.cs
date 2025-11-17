using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Albertus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarcaController : ControllerBase
    {
        private readonly IMarcaService _service;

        public MarcaController(IMarcaService service)
        {
            _service = service;
        }

        // GET: api/marca
        [HttpGet]
        public async Task<IActionResult> ListarTodas()
        {
            var marcas = await _service.ListarTodasAsync();
            return Ok(marcas);
        }

        // POST: api/marca
        [HttpPost]
        public async Task<IActionResult> Cadastrar([FromBody] MarcaRegisterDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var novaMarca = await _service.CadastrarAsync(dto);
                return Ok(novaMarca);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensagem = ex.Message }); // HTTP 409
            }
        }

        // PUT: api/marca/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] MarcaUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _service.AtualizarAsync(id, dto);
            return Ok(new { mensagem = "Marca atualizada com sucesso!" });
        }

        // DELETE: api/marca/{id}
        //[HttpDelete("{id:int}")]
        //public async Task<IActionResult> Remover(int id)
        //{
        //    await _service.RemoverAsync(id);
        //    return Ok(new { mensagem = "Marca removida com sucesso!" });
        //}

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Remover(int id)
        {
            try
            {
                await _service.RemoverAsync(id);
                return Ok(new { mensagem = "Marca removida com sucesso!" });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensagem = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
        }
    }
}