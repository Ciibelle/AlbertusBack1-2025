using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Interfaces
{
    public interface IClienteRepository
    {
        Task AdicionarAsync(Cliente cliente);
        Task<Cliente> ObterPorIdAsync(int id);
        Task<IEnumerable<ClienteTableDTO>> ObterPaginadoAsync(int pagina, int quantidade);
        Task<IEnumerable<ClienteTableDTO>> ObterDesativadosPaginadoAsync(int pagina, int quantidade);
        Task AtualizarAsync(Cliente cliente);
        Task<IEnumerable<ClienteTableDTO>> ListarTodosAsync();
        Task<IEnumerable<ClienteTableDTO>> VerificarSemelhantesAsync(string nome, string telefone);
    }
}
