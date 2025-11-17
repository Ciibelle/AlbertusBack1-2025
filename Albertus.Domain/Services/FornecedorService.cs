using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.DTOs;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Albertus.Domain.Services
{
    public class FornecedorService : IFornecedorService
    {
        private readonly IFornecedorRepository _repository;
        private readonly IMarcaRepository _marcaRepository;

        public FornecedorService(IFornecedorRepository repository, IMarcaRepository marcaRepository)
        {
            _repository = repository;
            _marcaRepository = marcaRepository;
        }

        public async Task CadastrarAsync(FornecedorRegisterDTO dto, List<int>? marcasSelecionadas = null)
        {
            var fornecedor = new Fornecedor
            {
                Empresa = dto.Empresa,
                Representante = dto.Representante,
                CEP = dto.CEP,
                Endereco = dto.Endereco,
                Numero = dto.Numero,
                Bairro = dto.Bairro,
                Cidade = dto.Cidade,
                Estado = dto.Estado,
                Email = dto.Email,
                Telefone = dto.Telefone,
                CNPJ = dto.CNPJ,
                Ativo = true
            };

            if (marcasSelecionadas != null && marcasSelecionadas.Any())
            {
                foreach (var marcaId in marcasSelecionadas)
                {
                    var marca = new Marca { Id = marcaId };
                    _marcaRepository.Anexar(marca);
                    fornecedor.Marcas.Add(marca);
                }
            }

            await _repository.AdicionarAsync(fornecedor);
        }

        public async Task<IEnumerable<FornecedorTableDTO>> ListarPaginadoAsync(int pagina, int quantidade)
        {
            return await _repository.ObterPaginadoAsync(pagina, quantidade);
        }

        public async Task<IEnumerable<FornecedorTableDTO>> ListarDesativadosAsync(int pagina, int quantidade)
        {
            return await _repository.ObterDesativadosPaginadoAsync(pagina, quantidade);
        }

        public async Task<FornecedorDetailsDTO> ObterDetalhesAsync(int id)
        {
            var fornecedor = await _repository.ObterPorIdComMarcasAsync(id);
            if (fornecedor == null)
                return null;

            return new FornecedorDetailsDTO
            {
                Id = fornecedor.Id,
                Empresa = fornecedor.Empresa,
                Representante = fornecedor.Representante,
                CEP = fornecedor.CEP,
                Endereco = fornecedor.Endereco,
                Numero = fornecedor.Numero,
                Bairro = fornecedor.Bairro,
                Cidade = fornecedor.Cidade,
                Estado = fornecedor.Estado,
                Email = fornecedor.Email,
                Telefone = fornecedor.Telefone,
                CNPJ = fornecedor.CNPJ,
                //Ativo = fornecedor.Ativo,
                Marcas = fornecedor.Marcas
                    .Select(m => new MarcaTableDTO { Id = m.Id, Nome = m.Nome })
                    .ToList()
            };
        }

        public async Task<bool> AtualizarAsync(int id, FornecedorRegisterDTO dto, List<int>? marcasSelecionadas = null)
        {
            var fornecedor = await _repository.ObterPorIdComMarcasParaEdicaoAsync(id);
            if (fornecedor == null)
                return false;

            fornecedor.Empresa = dto.Empresa;
            fornecedor.Representante = dto.Representante;
            fornecedor.CEP = dto.CEP;
            fornecedor.Endereco = dto.Endereco;
            fornecedor.Numero = dto.Numero;
            fornecedor.Bairro = dto.Bairro;
            fornecedor.Cidade = dto.Cidade;
            fornecedor.Estado = dto.Estado;
            fornecedor.Email = dto.Email;
            fornecedor.Telefone = dto.Telefone;
            fornecedor.CNPJ = dto.CNPJ;

            // Não recria nem adiciona marcas aqui
            fornecedor.Marcas.Clear();

            await _repository.AtualizarAsync(fornecedor, marcasSelecionadas);
            return true;
        }

        public async Task<Fornecedor> ObterPorIdAsync(int id)
        {
            return await _repository.ObterPorIdAsync(id);
        }

        public async Task AtivarOuDesativarAsync(int id)
        {
            var fornecedor = await _repository.ObterPorIdAsync(id);
            if (fornecedor != null)
            {
                fornecedor.Ativo = !fornecedor.Ativo;
                await _repository.AtualizarAsync(fornecedor);
            }
        }

        public async Task<IEnumerable<FornecedorTableDTO>> ListarTodosAsync()
        {
            return await _repository.ListarTodosAsync();
        }

        public async Task<IEnumerable<FornecedorTableDTO>> VerificarSemelhantesAsync(string empresa, string representante, string telefone, string cnpj)
        {
            return await _repository.VerificarSemelhantesAsync(empresa, representante, telefone, cnpj);
        }
    }
}