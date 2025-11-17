using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Albertus.Domain.Models
{
    public class Usuario
    {
        public Usuario() { }

        public Usuario(Guid id, string nome, string email, string senhaHash, PerfilUsuario perfil, bool senhaProvisoria, bool dadosConfirmados, int tentativasLogin, DateTime? bloqueadoAte, bool verificar)
        {
            Id = id;
            Nome = nome;
            Email = email;
            SenhaHash = senhaHash;
            Perfil = perfil;
            SenhaProvisoria = senhaProvisoria;
            DadosConfirmados = dadosConfirmados;
            TentativasLogin = tentativasLogin;
            BloqueadoAte = bloqueadoAte;
            Verificar = verificar;
        }

        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string SenhaHash { get; set; }

        public PerfilUsuario Perfil { get; set; }

        public bool SenhaProvisoria { get; set; }
        public bool DadosConfirmados { get; set; }
        public bool Ativo { get; set; } = true;

        public int TentativasLogin { get; set; } = 0;
        public DateTime? BloqueadoAte { get; set; } = null;
        public bool Verificar { get; set; } = false;
    }

    public enum PerfilUsuario
    {
        AdminMaster = 1,
        Admin = 2,
        Colaborador = 3
    }
}