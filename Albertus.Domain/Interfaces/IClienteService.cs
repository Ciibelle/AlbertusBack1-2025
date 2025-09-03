using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Interfaces
{
    public interface IClienteService
    {
        Task CadastrarAsync(ClienteRegisterDTO dto);
        Task<IEnumerable<ClienteTableDTO>> ListarPaginadoAsync(int pagina, int quantidade);
        Task<IEnumerable<ClienteTableDTO>> ListarDesativadosAsync(int pagina, int quantidade);
        Task<Cliente> ObterPorIdAsync(int id);
        Task AtivarOuDesativarAsync(int id);
        Task<bool> AtualizarAsync(int id, ClienteRegisterDTO dto);
        Task<IEnumerable<ClienteTableDTO>> ListarTodosAsync();
        Task<IEnumerable<ClienteTableDTO>> VerificarSemelhantesAsync(string nome, string telefone);
    }
}
