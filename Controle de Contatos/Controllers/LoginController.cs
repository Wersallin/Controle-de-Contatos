using Controle_de_Contatos.Helper;
using Controle_de_Contatos.Models;
using Controle_de_Contatos.Repositorio;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Controle_de_Contatos.Controllers
{
    public class LoginController : Controller
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly ISessao _sessao;
        private readonly IEmail _email;
        public LoginController(IUsuarioRepositorio usuarioRepositorio, ISessao sessao, IEmail email) 
        {
               _usuarioRepositorio = usuarioRepositorio;
               _sessao = sessao;
               _email = email;
        }

        public IActionResult Index()
        {
            // Se o usuário já estiver logado, redireciona para a página inicial
            if (_sessao.BuscarSessaoDoUsuario() != null)

                return RedirectToAction("Index", "Home");

            return View();
        }

        public IActionResult RedefinirSenha()
        {
            return View();
        }
        public IActionResult Sair()
        {
            _sessao.RemoverSessaoDoUsuario();

            return RedirectToAction("Index", "Login");
        }

        [HttpPost]
        public IActionResult Entrar(LoginModel loginModel)
        {
            try
            {
                if (ModelState.IsValid)
                {

                 UsuarioModel usuario = _usuarioRepositorio.BuscarPorLogin(loginModel.Login);

                    if (usuario != null)
                    {
                        if (usuario.SenhaValida(loginModel.Senha))
                        {
                            _sessao.CriarSessaoDoUsuario(usuario);
                            return RedirectToAction("Index", "Home");
                    }

                        TempData["MensagemErro"] = "Senha inválida.";
               
                    }
                    else
                    {
                        TempData["MensagemErro"] = "Login ou senha inválidos.";
                    }

                }

                return View("Index");
            }
            catch (Exception ex)
            {
                TempData["MensagemErro"] = $"Ocorreu um erro: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        public IActionResult TestarConexaoGmail()
        {
            try
            {
                Console.WriteLine("=== TESTE DE CONEXÃO COM GMAIL ===");

                // Teste 1: Resolver DNS
                var hosts = System.Net.Dns.GetHostAddresses("smtp.gmail.com");
                Console.WriteLine($"IPs do Gmail: {string.Join(", ", hosts.Select(h => h.ToString()))}");

                // Teste 2: Conexão TCP na porta 587
                using (var client = new System.Net.Sockets.TcpClient())
                {
                    var result = client.BeginConnect("smtp.gmail.com", 587, null, null);
                    var success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(5));

                    if (success)
                    {
                        client.EndConnect(result);
                        Console.WriteLine("✅ CONEXÃO TCP NA PORTA 587 BEM SUCEDIDA!");
                        TempData["MensagemSucesso"] = "Porta 587 ABERTA! Conexão OK!";
                    }
                    else
                    {
                        Console.WriteLine("❌ CONEXÃO TCP NA PORTA 587 FALHOU - TIMEOUT");
                        TempData["MensagemErro"] = "Porta 587 BLOQUEADA! Verifique firewall/antivírus.";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERRO NO TESTE: {ex.Message}");
                TempData["MensagemErro"] = $"Erro: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult EnviarLinkParaRedefinirSenha(RedefinirSenhaModel redefinirSenhaModel)
        {
            try
            {
                Console.WriteLine("=== INÍCIO REDEFINIÇÃO DE SENHA ===");
                Console.WriteLine($"Email: {redefinirSenhaModel?.Email}");
                Console.WriteLine($"Login: {redefinirSenhaModel?.Login}");

                if (ModelState.IsValid)
                {
                    Console.WriteLine("Buscando usuário...");
                    UsuarioModel usuario = _usuarioRepositorio.BuscarPorEmailELogin(
                        redefinirSenhaModel.Email,
                        redefinirSenhaModel.Login);

                    if (usuario != null)
                    {
                        Console.WriteLine($"Usuário encontrado: {usuario.Name}");

                        string novaSenha = usuario.GerarNovaSenha();
                        string mensagem = $"Sua nova senha é: {novaSenha}";

                        Console.WriteLine("Tentando enviar email...");
                        bool emailEnviado = _email.Enviar(usuario.Email, "Redefinição de Senha", mensagem);

                        Console.WriteLine($"Email enviado: {emailEnviado}");

                        if (emailEnviado)
                        {
                            _usuarioRepositorio.Atualizar(usuario);
                            TempData["MensagemSucesso"] = "Enviamos para seu e-mail cadastrado uma nova senha.";
                        }
                        else
                        {
                            TempData["MensagemErro"] = "Não foi possível enviar o e-mail. Por favor, tente novamente.";
                        }
                        return RedirectToAction("Index", "Login");
                    }
                    else
                    {
                        Console.WriteLine("USUÁRIO NÃO ENCONTRADO!");
                        TempData["MensagemErro"] = "Não conseguimos redefinir sua senha. Por favor, verifique os dados informados";
                    }
                }
                else
                {
                    Console.WriteLine("ModelState inválido!");
                }

                return View("Index");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"ERRO CAPTURADO: {erro.Message}");
                TempData["MensagemErro"] = $"Erro: {erro.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}