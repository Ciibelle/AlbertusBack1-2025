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

        // Propriedade que representa o identificador único do usuário (chave primária)
        public Guid Id { get; set; }

        // Propriedade que armazena o nome do usuário
        public string nome { get; set; }

        // Propriedade que armazena o email do usuário
        public string email { get; set; }

        // Propriedade que armazena o hash da senha (e não a senha em texto puro, por segurança)
        public string senhaHash { get; set; }

        // Construtor que permite inicializar todas as propriedades no momento da criação do objeto
        public Usuario(Guid id, string nome, string email, string senhaHash)
        {
            Id = id;
            this.nome = nome;
            this.email = email;
            this.senhaHash = senhaHash;
        }
    }
}