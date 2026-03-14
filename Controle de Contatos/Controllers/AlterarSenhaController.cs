using Controle_de_Contatos.Helper;
using Controle_de_Contatos.Models;
using Controle_de_Contatos.Repositorio;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Controle_de_Contatos.Controllers
{
    public class AlterarSenhaController : Controller
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly ISessao _sessao;

        public AlterarSenhaController(IUsuarioRepositorio usuarioRepositorio, ISessao sessao)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _sessao = sessao;
        }

        public IActionResult Index()
        {
            try
            {
                var usuarioLogado = _sessao.BuscarSessaoDoUsuario();
                if (usuarioLogado == null)
                {
                    return RedirectToAction("Index", "Login");
                }

                var model = new AlterarSenhaModel { Id = usuarioLogado.Id };
                return View(model);
            }
            catch (Exception erro)
            {
                TempData["MensagemErro"] = $"Erro ao carregar página: {erro.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public IActionResult Alterar(AlterarSenhaModel model)
        {
            try
            {
                Console.WriteLine("=====================================");
                Console.WriteLine("MÉTODO ALTERAR FOI CHAMADO!");
                Console.WriteLine($"ID: {model.Id}");
                Console.WriteLine($"SenhaAtual: {model.SenhaAtual}");
                Console.WriteLine($"NovaSenha: {model.NovaSenha}");
                Console.WriteLine("=====================================");

                // Verifica se o usuário está logado
                var usuarioLogado = _sessao.BuscarSessaoDoUsuario();
                if (usuarioLogado == null)
                {
                    TempData["MensagemErro"] = "Sessão expirada. Faça login novamente.";
                    return RedirectToAction("Index", "Login");
                }

                // Garante que o ID é do usuário logado
                model.Id = usuarioLogado.Id;

                // Valida o modelo
                if (!ModelState.IsValid)
                {
                    return View("Index", model);
                }

                // Busca o usuário completo do banco
                var usuario = _usuarioRepositorio.BuscarPorId(model.Id);

                if (usuario == null)
                {
                    TempData["MensagemErro"] = "Usuário não encontrado!";
                    return View("Index", model);
                }

                // VALIDAÇÃO 1: Senha atual correta
                if (!usuario.SenhaValida(model.SenhaAtual))
                {
                    TempData["MensagemErro"] = "A senha atual está incorreta!";
                    return View("Index", model);
                }

                // VALIDAÇÃO 2: Nova senha diferente da atual
                if (usuario.SenhaValida(model.NovaSenha))
                {
                    TempData["MensagemErro"] = "A nova senha deve ser diferente da senha atual!";
                    return View("Index", model);
                }

                // VALIDAÇÃO 3: Confirmar senha (já feita pelo Compare no Model, mas vamos reforçar)
                if (model.NovaSenha != model.ConfirmarNovaSenha)
                {
                    TempData["MensagemErro"] = "A confirmação da nova senha não coincide!";
                    return View("Index", model);
                }

                // VALIDAÇÃO 4: Tamanho mínimo da senha (opcional)
                if (model.NovaSenha.Length < 6)
                {
                    TempData["MensagemErro"] = "A nova senha deve ter pelo menos 6 caracteres!";
                    return View("Index", model);
                }

                // Tudo OK - Altera a senha
                var usuarioAlterado = _usuarioRepositorio.AlterarSenha(model);

                if (usuarioAlterado != null)
                {
                    // Atualiza a sessão
                    _sessao.CriarSessaoDoUsuario(usuarioAlterado);

                    TempData["MensagemSucesso"] = "Senha alterada com sucesso!";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["MensagemErro"] = "Não foi possível alterar a senha. Tente novamente.";
                    return View("Index", model);
                }
            }
            catch (Exception erro)
            {
                Console.WriteLine($"ERRO: {erro.Message}");
                TempData["MensagemErro"] = $"Erro ao alterar senha: {erro.Message}";
                return View("Index", model);
            }
        }
    }
}