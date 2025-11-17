using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Interfaces
{
    public interface IMarcaRepository
    {
        Task<IEnumerable<Marca>> ListarTodasAsync();
        Task<Marca> ObterPorIdAsync(int id);
        Task AdicionarAsync(Marca marca);
        Task AtualizarAsync(Marca marca);
        Task RemoverAsync(Marca marca);
        Task<bool> TemFornecedorVinculadoAsync(int marcaId);
        public void Anexar(Marca marca);
    }
}
