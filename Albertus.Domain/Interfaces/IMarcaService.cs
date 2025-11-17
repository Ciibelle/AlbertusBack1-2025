using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Models;

namespace Albertus.Domain.Interfaces
{
    public interface IMarcaService
    {
        Task<IEnumerable<MarcaTableDTO>> ListarTodasAsync();
        Task<MarcaTableDTO> CadastrarAsync(MarcaRegisterDTO dto);
        Task AtualizarAsync(int id, MarcaUpdateDTO dto);
        Task RemoverAsync(int id);
    }
}
