using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Interfaces
{
    public interface ICompraService
    {
        Task CadastrarCompraAsync(CompraCreateDTO dto);
        Task<IEnumerable<CompraTableDTO>> ListarComprasAsync(int pagina, int quantidade);
        Task<CompraDetailsDTO> ObterDetalhesAsync(int id);
        Task<bool> AtualizarCompraAsync(int id, CompraUpdateDTO dto);
        Task<bool> ExcluirCompraAsync(int id);
        Task<bool> ExcluirProdutoDaCompraAsync(int compraId, int produtoId);
        Task<IEnumerable<CompraTableDTO>> ListarPaginadoAsync(int pagina, int quantidade);
        Task<bool> ConfirmarRecebimentoAsync(int id);
        //Task<IEnumerable<VerificarCompraDTO>> VerificarSemelhantesAsync(int fornecedorId, DateTime dataCompra, List<int> produtoIds);
    }
}