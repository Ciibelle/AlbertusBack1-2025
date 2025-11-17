using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Interfaces
{
    public interface ICategoriaService
    {
        Task<Categoria> CadastrarAsync(CategoriaRegisterDTO dto);
        Task<IEnumerable<CategoriaTableDTO>> ListarTodasAsync();
        Task<CategoriaDetailsDTO?> ObterPorIdAsync(int id);
        Task<bool> AtualizarAsync(int id, CategoriaRegisterDTO dto);
        Task<bool> ExcluirAsync(int id);
    }
}