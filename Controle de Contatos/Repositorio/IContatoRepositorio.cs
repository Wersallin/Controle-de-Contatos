using Controle_de_Contatos.Models;
using System.Collections.Generic;

namespace Controle_de_Contatos.Repositorio
{
    public interface IContatoRepositorio
    {
        // Busca com filtro (por usuário)
        List<ContatoModel> Buscar(int usuarioId, string termo);

        // Busca todos (por usuário)
        List<ContatoModel> BuscarTodos(int usuarioId);

        // Busca por ID (verificando se pertence ao usuário)
        ContatoModel? BuscarPorId(int id, int usuarioId);

        ContatoModel? BuscarPorEmail(string email, int usuarioId);
        // Adicionar novo contato
        ContatoModel Adicionar(ContatoModel contato);

        // Atualizar contato (verificando se pertence ao usuário)
        ContatoModel Atualizar(ContatoModel contato, int usuarioId);

        // Apagar contato (verificando se pertence ao usuário)
        bool Apagar(int id, int usuarioId);
        object BuscarPorEmail(string email);
    }
}