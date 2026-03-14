using System.ComponentModel.DataAnnotations;

namespace Controle_de_Contatos.Models
{
    public class ContatoModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "O e-mail informado não é válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O celular é obrigatório.")]
        [Phone(ErrorMessage = "O número de celular informado não é válido.")]
        public string Celular { get; set; } = string.Empty;

        public int? UsuarioId { get; set; }

        public UsuarioModel? Usuario { get; set; }

        // Novo campo
        public bool Ativo { get; set; } = true;
    }
}
