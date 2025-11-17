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
    public class VendaService : IVendaService
    {
        private readonly IVendaRepository _repository;
        private readonly IProdutoRepository _produtoRepository;
        private readonly IClienteRepository _clienteRepository;

        public VendaService(IVendaRepository repository, IProdutoRepository produtoRepository, IClienteRepository clienteRepository)
        {
            _repository = repository;
            _produtoRepository = produtoRepository;
            _clienteRepository = clienteRepository;
        }

        public async Task<int> CadastrarVendaAsync(VendaCreateDTO dto)
        {
            var venda = new Venda
            {
                ClienteId = dto.ClienteId,
                DataVenda = DateTime.Now,
                FormaPagamento = dto.FormaPagamento,
                Itens = new List<VendaProduto>(),
                Status = dto.FormaPagamento == FormaPag.Prazo ? StatusVenda.Pendente : StatusVenda.Concluido,
                IsRecebimento = dto.IsRecebimento
            };

            var produtosComEstoqueBaixo = new List<string>();

            foreach (var item in dto.Itens)
            {
                var produto = await _produtoRepository.ObterPorIdAsync(item.ProdutoId);
                if (produto == null)
                {
                    produtosComEstoqueBaixo.Add($"Produto ID {item.ProdutoId} não encontrado.");
                    continue;
                }

                if (produto.Estoque < item.Quantidade)
                {
                    produtosComEstoqueBaixo.Add($"{produto.Nome} (Estoque atual: {produto.Estoque})");
                    continue;
                }

                venda.Itens.Add(new VendaProduto
                {
                    ProdutoId = item.ProdutoId,
                    Quantidade = item.Quantidade,
                    ValorUnitario = produto.PrecoVenda
                });

                produto.Estoque -= item.Quantidade;
                await _produtoRepository.AtualizarAsync(produto);
            }

            // Caso algum produto esteja com estoque insuficiente
            if (produtosComEstoqueBaixo.Any())
            {
                var mensagemErro = "Estoque insuficiente para o(s) seguinte(s) produto(s):\n" +
                                   string.Join("\n", produtosComEstoqueBaixo);
                throw new Exception(mensagemErro);
            }

            // Define o valor total corretamente
            if (dto.IsRecebimento)
            {
                venda.ValorTotal = dto.ValorTotal ?? 0;
            }
            else
            {
                venda.ValorTotal = venda.Itens.Sum(i => i.ValorUnitario * i.Quantidade);
            }

            // Define o status da venda
            venda.Status = venda.FormaPagamento == FormaPag.Prazo ? StatusVenda.Pendente : StatusVenda.Concluido;

            await _repository.AdicionarAsync(venda);

            return venda.Id;
        }

        public async Task<IEnumerable<VendaTableDTO>> ListarVendasAsync(int pagina, int quantidade)
        {
            return await _repository.ObterPaginadoAsync(pagina, quantidade);
        }

        public async Task<VendaDetailsDTO> ObterDetalhesAsync(int id)
        {
            var venda = await _repository.ObterDetalhesAsync(id);
            if (venda == null) return null;

            return new VendaDetailsDTO
            {
                Id = venda.Id,
                ClienteId = venda.ClienteId,
                NomeCliente = venda.Cliente?.Nome ?? "Cliente não informado",
                DataVenda = venda.DataVenda,
                ValorTotal = venda.ValorTotal,
                FormaPagamento = venda.FormaPagamento,
                Status = venda.Status,
                Itens = venda.Itens.Select(i => new VendaProdutoDTO
                {
                    ProdutoId = i.ProdutoId,
                    NomeProduto = i.Produto?.Nome,
                    Quantidade = i.Quantidade,
                    ValorUnitario = i.ValorUnitario
                }).ToList()
            };
        }

        //public async Task<bool> AtualizarVendaAsync(int id, VendaUpdateDTO dto)
        //{
        //    var venda = await _repository.ObterPorIdAsync(id);
        //    if (venda == null)
        //        return false;

        //    venda.FormaPagamento = dto.FormaPagamento;
        //    venda.Status = dto.Status;

        //    venda.Itens.Clear();
        //    foreach (var item in dto.Itens)
        //    {
        //        venda.Itens.Add(new VendaProduto
        //        {
        //            ProdutoId = item.ProdutoId,
        //            Quantidade = item.Quantidade,
        //            ValorUnitario = item.ValorUnitario
        //        });
        //    }

        //    venda.ValorTotal = venda.Itens.Sum(i => i.PrecoUnitario * i.Quantidade);
        //    await _repository.AtualizarAsync(venda);
        //    return true;
        //}

        public async Task<bool> ExcluirVendaAsync(int id)
        {
            var venda = await _repository.ObterPorIdAsync(id);
            if (venda == null)
                return false;

            // Ao excluir, devolve o estoque dos produtos
            foreach (var item in venda.Itens)
            {
                var produto = await _produtoRepository.ObterPorIdAsync(item.ProdutoId);
                if (produto != null)
                {
                    produto.Estoque += item.Quantidade;
                    await _produtoRepository.AtualizarAsync(produto);
                }
            }

            await _repository.ExcluirAsync(venda);
            return true;
        }

        public async Task<IEnumerable<VendaTableDTO>> ListarVendasAPrazoPorClienteAsync(int clienteId)
        {
            return await _repository.ObterVendasAPrazoPorClienteAsync(clienteId);
        }

        public async Task<int> ReceberVendasAsync(List<int> ids, FormaPag formaPagamento)
        {
            var vendasOriginais = new List<Venda>();

            foreach (var id in ids)
            {
                var vendaOriginal = await _repository.ObterPorIdAsync(id);
                if (vendaOriginal != null && vendaOriginal.Status == StatusVenda.Pendente)
                {
                    vendaOriginal.FoiPaga = true;
                    vendasOriginais.Add(vendaOriginal);
                }
            }

            await _repository.SalvarAlteracoesAsync();

            if (!vendasOriginais.Any()) return 0;

            var clienteId = vendasOriginais.First().ClienteId;
            var valorTotalSomado = vendasOriginais.Sum(v => v.ValorTotal);
            var itensCombinados = vendasOriginais
                .SelectMany(v => v.Itens)
                .GroupBy(i => i.ProdutoId)
                .Select(g => new VendaProduto
                {
                    ProdutoId = g.Key,
                    Quantidade = g.Sum(x => x.Quantidade),
                    ValorUnitario = g.First().ValorUnitario
                }).ToList();

            var novaVenda = new Venda
            {
                ClienteId = clienteId,
                DataVenda = DateTime.Now,
                FormaPagamento = formaPagamento,
                ValorTotal = valorTotalSomado,
                Status = StatusVenda.Concluido,
                IsRecebimento = true,
                Itens = itensCombinados
            };

            await _repository.AdicionarAsync(novaVenda);
            await _repository.SalvarAlteracoesAsync();

            return novaVenda.Id;
        }
    }
}