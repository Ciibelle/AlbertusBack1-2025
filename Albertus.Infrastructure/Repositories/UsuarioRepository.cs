using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Albertus.Domain.Models;
using Albertus.Domain.Interfaces;
using Albertus.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Albertus.Domain.DTOs;

namespace Albertus.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> BuscarPorEmailAsync(string email)
            => await _context.Usuario.FirstOrDefaultAsync(u => u.Email == email);

        public async Task<Usuario?> BuscarPorIdAsync(Guid id)
            => await _context.Usuario.FirstOrDefaultAsync(u => u.Id == id);

        public async Task AdicionarAsync(Usuario usuario)
        {
            _context.Usuario.Add(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarUsuarioAsync(Usuario usuario)
        {
            var usuarioExistente = await _context.Usuario.FindAsync(usuario.Id);
            if (usuarioExistente == null)
                throw new Exception("Usuário não encontrado.");

            _context.Entry(usuarioExistente).CurrentValues.SetValues(usuario);
            await _context.SaveChangesAsync();
            _context.Entry(usuarioExistente).State = EntityState.Detached;
        }

        public async Task<bool> UsuarioExisteAsync(string email)
            => await _context.Usuario.AnyAsync(u => u.Email == email);

        public async Task<IEnumerable<UsuarioTableDTO>> ObterPaginadoAsync(int pagina, int quantidade, Guid? usuarioLogadoId = null, int? perfilLogado = null)
        {
            var query = _context.Usuario.AsNoTracking()
                .Where(u => u.Ativo);

            if (usuarioLogadoId.HasValue)
                query = query.Where(u => u.Id != usuarioLogadoId.Value);

            if (perfilLogado.HasValue)
            {
                var perfil = (PerfilUsuario)perfilLogado.Value;

                query = perfil switch
                {
                    PerfilUsuario.AdminMaster => query,
                    PerfilUsuario.Admin => query.Where(u => u.Perfil == PerfilUsuario.Colaborador),
                    PerfilUsuario.Colaborador => query.Where(u => false),
                    _ => query.Where(u => false)
                };
            }

            return await query
                .OrderByDescending(u => u.Id)
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .Select(u => new UsuarioTableDTO
                {
                    Id = u.Id,
                    Nome = u.Nome,
                    Email = u.Email,
                    Perfil = (int)u.Perfil,
                    Ativo = u.Ativo
                })
                .ToListAsync();
        }

        //public async Task<IEnumerable<UsuarioTableDTO>> ObterDesativadosPaginadoAsync(int pagina, int quantidade)
        //{
        //    return await _context.Usuario
        //        .AsNoTracking()
        //        .Where(u => !u.Ativo)
        //        .OrderByDescending(u => u.Id)
        //        .Skip((pagina - 1) * quantidade)
        //        .Take(quantidade)
        //        .Select(u => new UsuarioTableDTO
        //        {
        //            Id = u.Id,
        //            Nome = u.Nome,
        //            Email = u.Email,
        //            Perfil = (int)u.Perfil,
        //            Ativo = u.Ativo
        //        })
        //        .ToListAsync();
        //}

        public async Task<IEnumerable<UsuarioTableDTO>> ObterDesativadosPaginadoAsync(int pagina, int quantidade, Guid? usuarioLogadoId = null, int? perfilLogado = null)
        {
            var query = _context.Usuario
                .AsNoTracking()
                .Where(u => !u.Ativo);

            if (usuarioLogadoId.HasValue)
                query = query.Where(u => u.Id != usuarioLogadoId.Value);

            if (perfilLogado.HasValue)
            {
                var perfil = (PerfilUsuario)perfilLogado.Value;

                query = perfil switch
                {
                    PerfilUsuario.AdminMaster => query,
                    PerfilUsuario.Admin => query.Where(u => u.Perfil == PerfilUsuario.Colaborador),
                    PerfilUsuario.Colaborador => query.Where(u => false),
                    _ => query.Where(u => false)
                };
            }

            return await query
                .OrderByDescending(u => u.Id)
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .Select(u => new UsuarioTableDTO
                {
                    Id = u.Id,
                    Nome = u.Nome,
                    Email = u.Email,
                    Perfil = (int)u.Perfil,
                    Ativo = u.Ativo
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<UsuarioTableDTO>> ListarTodosAsync(Guid? usuarioLogadoId = null, int? perfilLogado = null)
        {
            var query = _context.Usuario
                .AsNoTracking()
                .Where(u => u.Ativo);

            if (usuarioLogadoId.HasValue)
                query = query.Where(u => u.Id != usuarioLogadoId.Value);

            if (perfilLogado.HasValue)
            {
                var perfil = (PerfilUsuario)perfilLogado.Value;

                query = perfil switch
                {
                    PerfilUsuario.AdminMaster => query,
                    PerfilUsuario.Admin => query.Where(u => u.Perfil == PerfilUsuario.Colaborador),
                    PerfilUsuario.Colaborador => query.Where(u => false),
                    _ => query.Where(u => false)
                };
            }

            return await query
                .OrderBy(u => u.Nome)
                .Select(u => new UsuarioTableDTO
                {
                    Id = u.Id,
                    Nome = u.Nome,
                    Email = u.Email,
                    Perfil = (int)u.Perfil,
                    Ativo = u.Ativo
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<UsuarioTableDTO>> VerificarSemelhantesAsync(string nome, string email, PerfilUsuario perfil)
        {
            return await _context.Usuario
                .AsNoTracking()
                .Where(u =>
                    u.Nome.ToLower().Contains(nome.ToLower()) ||
                    u.Email.ToLower().Contains(email.ToLower()))
                .Select(u => new UsuarioTableDTO
                {
                    Id = u.Id,
                    Nome = u.Nome,
                    Email = u.Email,
                    Perfil = (int)u.Perfil,
                    Ativo = u.Ativo
                })
                .ToListAsync();
        }

        public async Task<bool> ExisteAdminMasterAsync()
            => await _context.Usuario.AnyAsync(u => u.Perfil == PerfilUsuario.AdminMaster);
    }
}