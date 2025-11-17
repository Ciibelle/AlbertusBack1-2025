using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Models;

namespace Albertus.Domain.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaService(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        public async Task<Categoria> CadastrarAsync(CategoriaRegisterDTO dto)
        {
            var categoria = new Categoria(dto.Nome);
            await _repository.AdicionarAsync(categoria);
            return categoria;
        }

        public async Task<IEnumerable<CategoriaTableDTO>> ListarTodasAsync()
        {
            return await _repository.ListarTodasAsync();
        }

        public async Task<CategoriaDetailsDTO?> ObterPorIdAsync(int id)
        {
            var categoria = await _repository.ObterPorIdAsync(id);
            if (categoria == null)
                return null;

            return new CategoriaDetailsDTO
            {
                Id = categoria.Id,
                Nome = categoria.Nome
            };
        }

        public async Task<bool> AtualizarAsync(int id, CategoriaRegisterDTO dto)
        {
            var categoria = await _repository.ObterPorIdAsync(id);
            if (categoria == null)
                return false;

            categoria.Nome = dto.Nome;
            await _repository.AtualizarAsync(categoria);
            return true;
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            var categoria = await _repository.ObterPorIdAsync(id);
            if (categoria == null)
                return false;

            await _repository.ExcluirAsync(categoria);
            return true;
        }
    }
}