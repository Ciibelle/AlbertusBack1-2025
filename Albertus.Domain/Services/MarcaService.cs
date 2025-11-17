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
    public class MarcaService : IMarcaService
    {
        private readonly IMarcaRepository _repository;

        public MarcaService(IMarcaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<MarcaTableDTO>> ListarTodasAsync()
        {
            var marcas = await _repository.ListarTodasAsync();
            return marcas.Select(m => new MarcaTableDTO
            {
                Id = m.Id,
                Nome = m.Nome
            });
        }

        public async Task<MarcaTableDTO> CadastrarAsync(MarcaRegisterDTO dto)
        {
            var marcasExistentes = await _repository.ListarTodasAsync();
            var marcaDuplicada = marcasExistentes
                .FirstOrDefault(m => m.Nome.Trim().ToLower() == dto.Nome.Trim().ToLower());

            if (marcaDuplicada != null)
                throw new InvalidOperationException($"A marca \"{dto.Nome}\" já está cadastrada.");

            var marca = new Marca { Nome = dto.Nome };
            await _repository.AdicionarAsync(marca);

            return new MarcaTableDTO
            {
                Id = marca.Id,
                Nome = marca.Nome
            };
        }

        public async Task AtualizarAsync(int id, MarcaUpdateDTO dto)
        {
            var marca = await _repository.ObterPorIdAsync(id);
            if (marca == null) return;

            marca.Nome = dto.Nome;
            await _repository.AtualizarAsync(marca);
        }

        //public async Task RemoverAsync(int id)
        //{
        //    var marca = await _repository.ObterPorIdAsync(id);
        //    if (marca != null)
        //        await _repository.RemoverAsync(marca);
        //}

        public async Task RemoverAsync(int id)
        {
            var marca = await _repository.ObterPorIdAsync(id);
            if (marca == null)
                throw new KeyNotFoundException("Marca não encontrada.");

            var temVinculo = await _repository.TemFornecedorVinculadoAsync(id);
            if (temVinculo)
                throw new InvalidOperationException("Não é possível excluir esta marca pois está vinculada a um ou mais fornecedores.");

            await _repository.RemoverAsync(marca);
        }
    }
}