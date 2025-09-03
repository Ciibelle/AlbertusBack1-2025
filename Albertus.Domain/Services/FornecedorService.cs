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

        public FornecedorService(IFornecedorRepository repository)
        {
            _repository = repository;
        }

        public async Task CadastrarAsync(FornecedorRegisterDTO dto)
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

        public async Task<bool> AtualizarAsync(int id, FornecedorRegisterDTO dto)
        {
            var fornecedor = await _repository.ObterPorIdAsync(id);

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

            await _repository.AtualizarAsync(fornecedor);
            return true;
        }

        public async Task<IEnumerable<FornecedorTableDTO>> ListarTodosAsync()
        {
            return await _repository.ListarTodosAsync();
        }

        public async Task<IEnumerable<FornecedorTableDTO>> VerificarSemelhantesAsync(string empresa, string representante, string telefone)
        {
            return await _repository.VerificarSemelhantesAsync(empresa, representante, telefone);
        }
    }
}