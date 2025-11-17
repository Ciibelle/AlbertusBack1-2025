using System;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Interfaces
{
    public interface IUsuarioService
    {
        Task<UsuarioRegisterResponseDTO?> RegistrarUsuarioAsync(UsuarioRegisterDTO usuarioRegisterDTO);
        Task<UsuarioLoginResponseDTO?> LoginUsuarioAsync(UsuarioLoginDTO usuarioLoginDTO);
        Task<Usuario?> ObterUsuarioPorEmailAsync(string email);
        Task<Usuario?> ObterUsuarioPorIdAsync(Guid id);
        Task<bool> AtualizarUsuarioAsync(Guid id, UsuarioUpdateDTO dto);
        Task<Usuario?> AtualizarPrimeiroAcessoAsync(Guid id, UsuarioUpdatePrimeiroAcessoDTO dto);
        Task AtivarOuDesativarAsync(Guid id);
        Task<IEnumerable<UsuarioTableDTO>> ListarPaginadoAsync(int pagina, int quantidade, Guid? usuarioLogadoId = null, int? perfilLogado = null);
        Task<IEnumerable<UsuarioTableDTO>> ListarDesativadosAsync(int pagina, int quantidade, Guid? usuarioLogadoId = null, int? perfilLogado = null);
        Task<IEnumerable<UsuarioTableDTO>> ListarTodosAsync(Guid? usuarioLogadoId = null, int? perfilLogado = null);
        Task<IEnumerable<UsuarioTableDTO>> VerificarSemelhantesAsync(string nome, string email, int perfil);
        string GerarToken(Usuario usuario);
    }
}