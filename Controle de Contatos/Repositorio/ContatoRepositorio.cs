using Controle_de_Contatos.Data;
using Controle_de_Contatos.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Controle_de_Contatos.Repositorio
{
    public class ContatoRepositorio : IContatoRepositorio
    {
        private readonly BancoContext _bancoContext;

        public ContatoRepositorio(BancoContext bancoContext)
        {
            _bancoContext = bancoContext;
        }

        // Busca contatos com filtro (APENAS do usuário)
        public List<ContatoModel> Buscar(int usuarioId, string termo)
        {
            if (string.IsNullOrEmpty(termo))
            {
                return BuscarTodos(usuarioId);
            }

            return _bancoContext.Contatos
                .Where(c => c.UsuarioId == usuarioId &&
                           c.Ativo &&
                           (c.Nome.Contains(termo) ||
                            c.Email.Contains(termo) ||
                            c.Celular.Contains(termo)))
                .OrderBy(c => c.Nome)
                .ToList();
        }

        // Busca todos os contatos ativos do usuário
        public List<ContatoModel> BuscarTodos(int usuarioId)
        {
            return _bancoContext.Contatos
                .Where(c => c.UsuarioId == usuarioId && c.Ativo)
                .OrderBy(c => c.Nome)
                .ToList();
        }

        // Busca contato por ID (verificando se pertence ao usuário)
        public ContatoModel? BuscarPorId(int id, int usuarioId)
        {
            return _bancoContext.Contatos
                .FirstOrDefault(c => c.Id == id &&
                                     c.UsuarioId == usuarioId &&
                                     c.Ativo);
        }

        public ContatoModel? BuscarPorEmail(string email, int usuarioId)
        {
            return _bancoContext.Contatos
                .FirstOrDefault(c => c.Email.ToUpper() == email.ToUpper() &&
                                    c.UsuarioId == usuarioId &&
                                    c.Ativo);
        }
        // Adicionar novo contato
        public ContatoModel Adicionar(ContatoModel contato)
        {
            contato.Ativo = true;
            _bancoContext.Contatos.Add(contato);
            _bancoContext.SaveChanges();
            return contato;
        }

        // Atualizar contato (verificando se pertence ao usuário)
        public ContatoModel Atualizar(ContatoModel contato, int usuarioId)
        {
            ContatoModel contatoDB = BuscarPorId(contato.Id, usuarioId);

            if (contatoDB == null)
                throw new Exception("Contato não encontrado ou não pertence a este usuário!");

            contatoDB.Nome = contato.Nome;
            contatoDB.Email = contato.Email;
            contatoDB.Celular = contato.Celular;

            _bancoContext.Contatos.Update(contatoDB);
            _bancoContext.SaveChanges();

            return contatoDB;
        }

        // Apagar contato (soft delete - apenas desativa)
        public bool Apagar(int id, int usuarioId)
        {
            ContatoModel contatoDB = BuscarPorId(id, usuarioId);

            if (contatoDB == null)
                return false;

            contatoDB.Ativo = false;
            _bancoContext.Contatos.Update(contatoDB);
            _bancoContext.SaveChanges();

            return true;
        }

        public object BuscarPorEmail(string email)
        {
            throw new NotImplementedException();
        }
    }
}