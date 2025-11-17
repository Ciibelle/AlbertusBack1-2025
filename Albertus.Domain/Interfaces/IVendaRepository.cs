using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Interfaces
{
    public interface IVendaRepository
    {
        Task AdicionarAsync(Venda venda);
        Task ExcluirAsync(Venda venda);
        Task<Venda> ObterPorIdAsync(int id);
        Task<Venda> ObterDetalhesAsync(int id);
        Task<IEnumerable<VendaTableDTO>> ObterPaginadoAsync(int pagina, int quantidade);
        Task<IEnumerable<VendaTableDTO>> ObterVendasAPrazoPorClienteAsync(int clienteId);
        Task SalvarAlteracoesAsync();
    }
}
