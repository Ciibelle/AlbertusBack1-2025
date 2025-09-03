using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Define o namespace onde a classe está localizada
namespace Albertus.Domain.Models
{
    // Classe que representa o modelo de domínio "Usuario"
    public class Usuario
    {
        // Construtor padrão sem parâmetros (necessário para algumas operações do Entity Framework - útil para serialização e frameworks)
        public Usuario() { }

        public Usuario(Guid id, string nome, string email, string senhaHash, PerfilUsuario perfil, bool senhaProvisoria = false)
        {
            Id = id;
            this.nome = nome;
            this.email = email;
            this.senhaHash = senhaHash;
            this.perfil = perfil;
            this.ativo = true;
            this.senhaProvisoria = senhaProvisoria;
        }

        public Guid Id { get; set; }
        public string nome { get; set; }
        public string email { get; set; }
        public string senhaHash { get; set; }

        // Enum com os perfis permitidos (Admin, Colaborador, etc.)
        public PerfilUsuario perfil { get; set; }
        public bool ativo { get; set; } = true;
        public bool senhaProvisoria { get; set; } = true;
    }

    // Enum para tipos de perfil
    public enum PerfilUsuario
    {
        Admin = 1,
        Colaborador = 2
    }
}