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
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repository;

        public ClienteService(IClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task CadastrarAsync(ClienteRegisterDTO dto)
        {
            var cliente = new Cliente
            {
                Nome = dto.Nome,
                CPF = dto.CPF,
                CNPJ = dto.CNPJ,
                Telefone = dto.Telefone,
                CEP = dto.CEP,
                Endereco = dto.Endereco,
                Numero = dto.Numero,
                Bairro = dto.Bairro,
                Email = dto.Email,
                Ativo = true
            };

            await _repository.AdicionarAsync(cliente);
        }

        public async Task<IEnumerable<ClienteTableDTO>> ListarPaginadoAsync(int pagina, int quantidade)
        {
            return await _repository.ObterPaginadoAsync(pagina, quantidade);
        }

        public async Task<IEnumerable<ClienteTableDTO>> ListarDesativadosAsync(int pagina, int quantidade)
        {
            return await _repository.ObterDesativadosPaginadoAsync(pagina, quantidade);
        }

        public async Task<Cliente> ObterPorIdAsync(int id)
        {
            return await _repository.ObterPorIdAsync(id);
        }

        public async Task AtivarOuDesativarAsync(int id)
        {
            var cliente = await _repository.ObterPorIdAsync(id);
            if (cliente != null)
            {
                cliente.Ativo = !cliente.Ativo;
                await _repository.AtualizarAsync(cliente);
            }
        }

        public async Task<bool> AtualizarAsync(int id, ClienteRegisterDTO dto)
        {
            var cliente = await _repository.ObterPorIdAsync(id);

            if (cliente == null)
                return false;

            cliente.Nome = dto.Nome;
            cliente.CPF = dto.CPF;
            cliente.Telefone = dto.Telefone;
            cliente.CEP = dto.CEP;
            cliente.Endereco = dto.Endereco;
            cliente.Numero = dto.Numero;
            cliente.Bairro = dto.Bairro;
            cliente.Email = dto.Email;

            await _repository.AtualizarAsync(cliente);
            return true;
        }

        public async Task<IEnumerable<ClienteTableDTO>> ListarTodosAsync()
        {
            return await _repository.ListarTodosAsync();
        }

        public async Task<IEnumerable<ClienteTableDTO>> VerificarSemelhantesAsync(string nome, string telefone)
        {
            return await _repository.VerificarSemelhantesAsync(nome, telefone);
        }
    }
}
