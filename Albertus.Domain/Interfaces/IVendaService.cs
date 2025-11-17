using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Interfaces
{
    public interface IVendaService
    {
        Task<int> CadastrarVendaAsync(VendaCreateDTO dto);
        Task<IEnumerable<VendaTableDTO>> ListarVendasAsync(int pagina, int quantidade);
        Task<VendaDetailsDTO> ObterDetalhesAsync(int id);
        Task<bool> ExcluirVendaAsync(int id);
        Task<IEnumerable<VendaTableDTO>> ListarVendasAPrazoPorClienteAsync(int clienteId);
        Task<int> ReceberVendasAsync(List<int> ids, FormaPag formaPagamento);
    }
}
