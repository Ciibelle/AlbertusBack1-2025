using System;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> BuscarPorEmailAsync(string email);
        Task<Usuario?> BuscarPorIdAsync(Guid id);
        Task AdicionarAsync(Usuario usuario);
        Task<bool> UsuarioExisteAsync(string email);
        Task AtualizarUsuarioAsync(Usuario usuario);
        Task<IEnumerable<UsuarioTableDTO>> ObterPaginadoAsync(int pagina, int quantidade, Guid? usuarioLogadoId = null, int? perfilLogado = null);
        Task<IEnumerable<UsuarioTableDTO>> ObterDesativadosPaginadoAsync(int pagina, int quantidade, Guid? usuarioLogadoId = null, int? perfilLogado = null);
        Task<IEnumerable<UsuarioTableDTO>> ListarTodosAsync(Guid? usuarioLogadoId = null, int? perfilLogado = null);
        Task<IEnumerable<UsuarioTableDTO>> VerificarSemelhantesAsync(string nome, string email, PerfilUsuario perfil);
        Task<bool> ExisteAdminMasterAsync();
    }
}