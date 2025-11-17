using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Interfaces
{
    public interface IFornecedorService
    {
        Task CadastrarAsync(FornecedorRegisterDTO dto, List<int>? marcasSelecionadas = null);
        Task<IEnumerable<FornecedorTableDTO>> ListarPaginadoAsync(int pagina, int quantidade);
        Task<IEnumerable<FornecedorTableDTO>> ListarDesativadosAsync(int pagina, int quantidade);
        Task<FornecedorDetailsDTO> ObterDetalhesAsync(int id);
        Task<bool> AtualizarAsync(int id, FornecedorRegisterDTO dto, List<int>? marcasSelecionadas = null);
        Task<Fornecedor> ObterPorIdAsync(int id);
        Task AtivarOuDesativarAsync(int id);
        Task<IEnumerable<FornecedorTableDTO>> ListarTodosAsync();
        Task<IEnumerable<FornecedorTableDTO>> VerificarSemelhantesAsync(string empresa, string representante, string telefone, string cnpj);
    }
}