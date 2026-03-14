using System.ComponentModel.DataAnnotations;

namespace Controle_de_Contatos.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "O login é obrigatório.")]
        public required string Login { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória.")]
        public required string Senha { get; set; }

    }
}
