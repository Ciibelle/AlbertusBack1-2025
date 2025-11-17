using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Interfaces
{
    public interface ICategoriaRepository
    {
        Task AdicionarAsync(Categoria categoria);
        Task<IEnumerable<CategoriaTableDTO>> ListarTodasAsync();
        Task<Categoria?> ObterPorIdAsync(int id);
        Task AtualizarAsync(Categoria categoria);
        Task ExcluirAsync(Categoria categoria);
    }
}
