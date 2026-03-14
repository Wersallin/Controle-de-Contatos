using Controle_de_Contatos.Data;
using Controle_de_Contatos.Helper;
using Controle_de_Contatos.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Controle_de_Contatos.Repositorio
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly BancoContext _bancoContext;

        public UsuarioRepositorio(BancoContext bancoContext)
        {
            _bancoContext = bancoContext;
        }

        public UsuarioModel BuscarPorLogin(string login)
        {
            return _bancoContext.Usuarios.FirstOrDefault(x => x.Login.ToUpper() == login.ToUpper());
        }

        public UsuarioModel BuscarPorEmailELogin(string email, string login)
        {
            return _bancoContext.Usuarios.FirstOrDefault(x => x.Email.ToUpper() == email.ToUpper() && x.Login.ToUpper() == login.ToUpper());
        }

        // RENOMEADO: ListarPorId (antes era ListarPorld)
        public UsuarioModel? ListarPorId(int id)
        {
            return _bancoContext.Usuarios.FirstOrDefault(x => x.Id == id);
        }

        // MANTÉM: BuscarPorId (opcional)
        public UsuarioModel? BuscarPorId(int id)
        {
            return _bancoContext.Usuarios.FirstOrDefault(x => x.Id == id);
        }

        public List<UsuarioModel> Buscar(string termo)
        {
            return _bancoContext.Usuarios
                .Where(c => c.Ativo &&
                           (c.Name.Contains(termo) ||
                            c.Email.Contains(termo) ||
                            c.Login.Contains(termo)))
                .OrderBy(c => c.Id)
                .ToList();
        }

        public List<UsuarioModel> BuscarTodos()
        {
            // Melhor: filtrar no banco de dados, não em memória
            return _bancoContext.Usuarios
                .Include(x => x.Contatos) // Carrega os contatos relacionados
                .Where(u => u.Ativo)
                .ToList();
        }
        public bool Apagar(int id)
        {
            UsuarioModel? usuarioDB = ListarPorId(id);  // ATUALIZADO
            if (usuarioDB == null) return false;

            usuarioDB.Ativo = false;
            _bancoContext.Usuarios.Update(usuarioDB);
            _bancoContext.SaveChanges();

            return true;
        }

        // Implementação adicionada para satisfazer IUsuarioRepositorio
        public UsuarioModel Adicionar(UsuarioModel usuario)
        {
            try
            {
                Console.WriteLine("=== REPOSITÓRIO: Adicionar ===");

                // Define a data de cadastro
                usuario.DataCadastro = DateTime.Now;

                // Verifica se a senha não está vazia
                if (string.IsNullOrEmpty(usuario.Senha))
                {
                    throw new Exception("A senha não pode estar vazia!");
                }

                Console.WriteLine("Senha original: " + usuario.Senha);

                // Gera o hash da senha
                usuario.SetSenhaHash();

                Console.WriteLine("Hash gerado: " + usuario.Senha);

                usuario.Ativo = true;

                _bancoContext.Usuarios.Add(usuario);
                int linhas = _bancoContext.SaveChanges();

                Console.WriteLine($"Linhas afetadas: {linhas}");
                Console.WriteLine($"ID gerado: {usuario.Id}");

                return usuario;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERRO NO REPOSITÓRIO: {ex.Message}");
                throw;
            }
        }
        public UsuarioModel Atualizar(UsuarioModel usuario)
        {
            UsuarioModel? usuarioDB = BuscarPorId(usuario.Id);  // ATUALIZADO

            if (usuarioDB == null)
                throw new System.Exception("Houve um erro na atualização do usuário!");

            usuarioDB.Name = usuario.Name;
            usuarioDB.Email = usuario.Email;
            usuarioDB.Login = usuario.Login;
            usuarioDB.Perfil = usuario.Perfil;
            usuarioDB.DataAtualizacao = DateTime.Now;
            _bancoContext.Usuarios.Update(usuarioDB);
            _bancoContext.SaveChanges();

            return usuarioDB;
        }

        public UsuarioModel AlterarSenha(AlterarSenhaModel alterarSenhaModel)
        {
            try
            {
                // Busca o usuário pelo ID
                UsuarioModel usuarioDB = BuscarPorId(alterarSenhaModel.Id);

                if (usuarioDB == null)
                    throw new Exception("Usuário não encontrado!");

                // Verifica se a senha atual está correta
                if (!usuarioDB.SenhaValida(alterarSenhaModel.SenhaAtual))
                    throw new Exception("A senha atual está incorreta!");

                // Verifica se a nova senha é diferente da atual
                if (usuarioDB.SenhaValida(alterarSenhaModel.NovaSenha))
                    throw new Exception("A nova senha deve ser diferente da senha atual!");

                // Atualiza a senha (já aplica hash pelo método SetNovaSenha)
                usuarioDB.SetNovaSenha(alterarSenhaModel.NovaSenha);
                usuarioDB.DataAtualizacao = DateTime.Now;

                // Salva no banco
                _bancoContext.Usuarios.Update(usuarioDB);
                _bancoContext.SaveChanges();

                return usuarioDB;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public bool ApagarPermanente(int id)
        {
            UsuarioModel? usuarioDB = ListarPorId(id);  // ATUALIZADO
            if (usuarioDB == null) throw new System.Exception("Houve um erro na deleção do usuário!");

            _bancoContext.Usuarios.Remove(usuarioDB);
            _bancoContext.SaveChanges();

            return true;
        }

    }
}       