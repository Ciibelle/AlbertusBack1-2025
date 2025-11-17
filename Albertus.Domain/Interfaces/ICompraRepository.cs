using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Services
{
    public interface ICompraRepository
    {
        Task AdicionarAsync(Compra compra);
        Task AtualizarAsync(Compra compra);
        Task ExcluirAsync(Compra compra);
        Task<Compra> ObterPorIdAsync(int id);
        Task<Compra> ObterDetalhesAsync(int id);
        Task<IEnumerable<CompraTableDTO>> ObterPaginadoAsync(int pagina, int quantidade);
        Task<bool> ExcluirProdutoDaCompraAsync(int compraId, int produtoId);
        Task<IEnumerable<Compra>> ListarPaginadoAsync(int pagina, int quantidade);
        //Task<IEnumerable<VerificarCompraDTO>> VerificarSemelhantesAsync(int fornecedorId, DateTime dataCompra, List<int> produtoIds);
    }
}