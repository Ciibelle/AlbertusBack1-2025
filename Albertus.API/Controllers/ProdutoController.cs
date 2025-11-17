using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Models;
using Albertus.Domain.Services;
using Albertus.Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Albertus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoService _service;

        public ProdutoController(IProdutoService service)
        {
            _service = service;
        }

        // POST: api/produto
        [HttpPost]
        public async Task<IActionResult> Cadastrar([FromForm] ProdutoRegisterDTO dto, IFormFile? imagem)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _service.CadastrarAsync(dto, imagem); // passa a imagem se houver
                return Ok(new { mensagem = "Produto cadastrado com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = $"Erro interno no servidor: {ex.Message}" });
            }
        }

        //[HttpPost("verificar-semelhantes")]
        //public async Task<IActionResult> VerificarSemelhantes([FromBody] ProdutoRegisterDTO dto)
        //{
        //    var similares = await _service.VerificarSemelhantesAsync(dto.Nome);
        //    return Ok(similares);
        //}

        [HttpPost("verificar-semelhantes")]
        public async Task<IActionResult> VerificarSemelhantes([FromBody] string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return BadRequest(new { mensagem = "Nome não pode ser vazio." });

            var similares = await _service.VerificarSemelhantesAsync(nome);
            return Ok(similares);
        }

        // GET: api/produto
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
            var produtos = await _service.ListarTodosAsync();
            return Ok(produtos);
        }

        //// GET: api/produto/{id}
        //[HttpGet("{id}")]
        //public async Task<ActionResult<ProdutoDetailsDTO>> ObterPorId(int id)
        //{
        //    var produto = await _service.ObterDetalhadoPorIdAsync(id);
        //    if (produto == null)
        //        return NotFound(new { mensagem = "Produto não encontrado." });

        //    return Ok(produto);
        //}

        // GET: api/produto/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProdutoDetailsDTO>> ObterPorId(int id)
        {
            var produto = await _service.ObterDetalhadoPorIdAsync(id);
            if (produto == null)
                return NotFound(new { mensagem = "Produto não encontrado." });

            return Ok(produto);
        }

        [HttpGet("total-ativos")]
        public async Task<IActionResult> ObterTotalProdutosAtivos()
        {
            var total = await _service.ObterTotalAtivosAsync();
            return Ok(total);
        }

        // PUT: api/produto/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromForm] ProdutoRegisterDTO dto, IFormFile? imagem)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var atualizado = await _service.AtualizarAsync(id, dto, imagem);

                if (!atualizado)
                    return NotFound(new { mensagem = "Produto não encontrado para atualização." });

                return Ok(new { mensagem = "Produto atualizado com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = $"Erro interno no servidor: {ex.Message}" });
            }
        }

        // PATCH: api/produto/{id}
        [HttpPatch("{id}")]
        public async Task<IActionResult> AtivarOuDesativar(int id)
        {
            await _service.AtivarOuDesativarAsync(id);
            return Ok(new { mensagem = "Status do produto atualizado com sucesso." });
        }
    }
}