using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;
using Microsoft.AspNetCore.Http;

namespace Albertus.Domain.Interfaces
{
    public interface IProdutoService
    {
        Task CadastrarAsync(ProdutoRegisterDTO dto, IFormFile? imagem = null);
        Task<IEnumerable<ProdutoTableDTO>> ListarPaginadoAsync(int pagina, int quantidade);
        Task<IEnumerable<ProdutoTableDTO>> ListarDesativadosAsync(int pagina, int quantidade);
        Task<Produto> ObterPorIdAsync(int id);
        Task AtivarOuDesativarAsync(int id);
        Task<bool> AtualizarAsync(int id, ProdutoRegisterDTO dto, IFormFile? imagem = null);
        Task<string> UploadImagemAsync(IFormFile file);
        Task<ProdutoDetailsDTO> ObterDetalhadoPorIdAsync(int id);
        Task<IEnumerable<ProdutoTableDTO>> ListarTodosAsync();
        Task<IEnumerable<ProdutoTableDTO>> VerificarSemelhantesAsync(string nome);
        Task<int> ObterTotalAtivosAsync();
    }
}