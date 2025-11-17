using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Interfaces
{
    public interface IFornecedorRepository
    {
        Task AdicionarAsync(Fornecedor fornecedor);
        Task<Fornecedor> ObterPorIdAsync(int id);
        Task<Fornecedor> ObterPorIdComMarcasAsync(int id);
        Task<Fornecedor> ObterPorIdComMarcasParaEdicaoAsync(int id);
        Task<IEnumerable<Marca>> ObterMarcasPorIdsAsync(List<int> ids);
        Task AtualizarAsync(Fornecedor fornecedor, List<int>? marcasSelecionadas = null);
        Task<IEnumerable<FornecedorTableDTO>> ObterPaginadoAsync(int pagina, int quantidade);
        Task<IEnumerable<FornecedorTableDTO>> ObterDesativadosPaginadoAsync(int pagina, int quantidade);
        Task<IEnumerable<FornecedorTableDTO>> ListarTodosAsync();
        Task<IEnumerable<FornecedorTableDTO>> VerificarSemelhantesAsync(string empresa, string representante, string telefone, string cnpj);
    }
}