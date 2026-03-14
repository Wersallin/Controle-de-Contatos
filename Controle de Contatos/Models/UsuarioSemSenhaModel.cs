using Controle_de_Contatos.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Controle_de_Contatos.Models
{
    public class UsuarioSemSenhaModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Digite o nome do usuário.")]

        public required string Name { get; set; }

        [Required(ErrorMessage = "Digite o login do usuário.")]
        public required string Login { get; set; }
        
        [Required(ErrorMessage = "Digite o e-mail do usuário.")]
        [EmailAddress(ErrorMessage = "O e-mail informado não é válido.")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Informe o perfil do usuário.")]

        public PerfilEnum? Perfil { get; set; }
        public bool Ativo { get; set; } = true;
    }
}



