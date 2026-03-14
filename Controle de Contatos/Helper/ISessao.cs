namespace Controle_de_Contatos.Helper
{
    public interface ISessao
    {
        void CriarSessaoDoUsuario(Models.UsuarioModel usuario);

        void RemoverSessaoDoUsuario();
            Models.UsuarioModel? BuscarSessaoDoUsuario();
    }
}
