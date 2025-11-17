using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Interfaces
{
    public interface IProdutoRepository
    {
        Task AdicionarAsync(Produto produto);
        Task<Produto> ObterPorIdAsync(int id);
        Task<IEnumerable<ProdutoTableDTO>> ObterPaginadoAsync(int pagina, int quantidade);
        Task<IEnumerable<ProdutoTableDTO>> ObterDesativadosPaginadoAsync(int pagina, int quantidade);
        Task AtualizarAsync(Produto produto);
        Task<Produto> ObterDetalhadoPorIdAsync(int id);
        Task<IEnumerable<ProdutoTableDTO>> ListarTodosAsync();
        Task<IEnumerable<ProdutoTableDTO>> VerificarSemelhantesAsync(string nome);
        Task<int> ObterTotalAtivosAsync();
    }
}