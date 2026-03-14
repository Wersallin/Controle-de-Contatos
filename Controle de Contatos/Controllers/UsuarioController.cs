using Controle_de_Contatos.Filters;
using Controle_de_Contatos.Models;
using Controle_de_Contatos.Repositorio;
using Microsoft.AspNetCore.Mvc;

namespace Controle_de_Contatos.Controllers
{
    [PaginaRestritaSomenteAdmin]

    public class UsuarioController : Controller
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly IContatoRepositorio _contatoRepositorio;

        public UsuarioController(IUsuarioRepositorio usuarioRepositorio, IContatoRepositorio contatoRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _contatoRepositorio = contatoRepositorio;
        }

        public IActionResult Index()
        {
            List<UsuarioModel> usuarios = _usuarioRepositorio.BuscarTodos();     

            return View(usuarios);
        }

        [HttpGet]
        public IActionResult TesteContatos(int usuarioId)
        {
            return Json(new
            {
                sucesso = true,
                mensagem = "Método funcionando!",
                usuarioId = usuarioId,
                data = DateTime.Now.ToString()
            });
        }
        public IActionResult Criar()
        {
            return View();
        }

        public IActionResult Editar(int id)
        {
            UsuarioModel? usuario = _usuarioRepositorio.BuscarPorId(id);
            if (usuario == null)
            {
                return RedirectToAction("Index");
            }
            return View(usuario);
        }

        [HttpPost]
        public IActionResult Editar(UsuarioSemSenhaModel usuarioSemSenhaModel)
        {
            try
            {
                // Buscar usuário existente para manter propriedades obrigatórias como Senha e DataCadastro
                var usuarioExistente = _usuarioRepositorio.BuscarPorId(usuarioSemSenhaModel.Id);
                if (usuarioExistente == null)
                {
                    TempData["MensagemErro"] = "Usuário não encontrado.";
                    return RedirectToAction("Index");
                }

                if (!ModelState.IsValid)
                {
                    return View(usuarioExistente);
                }

                UsuarioModel usuario = new UsuarioModel()
                {
                    Id = usuarioSemSenhaModel.Id,
                    Name = usuarioSemSenhaModel.Name,
                    Login = usuarioSemSenhaModel.Login,
                    Email = usuarioSemSenhaModel.Email,
                    Perfil = usuarioSemSenhaModel.Perfil,
                    Ativo = usuarioSemSenhaModel.Ativo,
                    // Copiar a senha existente (propriedade required)
                    Senha = usuarioExistente.Senha,
                    // Preservar DataCadastro
                    DataCadastro = usuarioExistente.DataCadastro
                };

                usuario = _usuarioRepositorio.Atualizar(usuario);
                TempData["MensagemSucesso"] = "Usuário alterado com sucesso!";
                return RedirectToAction("Index");
            }
            catch (System.Exception erro)
            {
                TempData["MensagemErro"] = $"Ops, não conseguimos alterar seu usuário, tente novamente! Erro: {erro.Message}";
                return RedirectToAction("Index");
            }
        }

        public IActionResult ApagarConfirmacao(int id)
        {
            UsuarioModel? usuario = _usuarioRepositorio.BuscarPorId(id);
            if (usuario == null)
            {
                return RedirectToAction("Index");
            }
            return View(usuario);
        }
        public IActionResult Apagar(int id)
        {
            try
            {
                bool apagado = _usuarioRepositorio.Apagar(id);
                if (apagado)
                {
                    TempData["MensagemSucesso"] = "Usuário apagado com sucesso!";
                }
                else
                {
                    TempData["MensagemErro"] = "Ops, não conseguimos apagar seu usuário, tente novamente!";
                }
                return RedirectToAction("Index");
            }
            catch (System.Exception erro)
            {
                TempData["MensagemErro"] = $"Ops, não conseguimos apagar seu usuário, mais detalhes do erro: {erro.Message}";
                return RedirectToAction("Index");
            }
        }

        public IActionResult ListarContatos(int usuarioId)
        {
            try
            {
                // Busca o usuário
                var usuario = _usuarioRepositorio.BuscarPorId(usuarioId);
                if (usuario == null)
                {
                    return Json(new { sucesso = false, mensagem = "Usuário não encontrado" });
                }

                // Busca os contatos do usuário
                var contatos = _contatoRepositorio.BuscarTodos(usuarioId); // Você precisa injetar IContatoRepositorio

                var resultado = contatos.Select(c => new
                {
                    c.Id,
                    c.Nome,
                    c.Email,
                    c.Celular
                }).ToList();

                return Json(new
                {
                    sucesso = true,
                    usuario = usuario.Name,
                    total = resultado.Count,
                    contatos = resultado
                });
            }
            catch (Exception erro)
            {
                return Json(new { sucesso = false, mensagem = erro.Message });
            }
        }

        [HttpPost]
        public IActionResult Criar(UsuarioModel usuario)
        {
            try
            {
                Console.WriteLine("=== TENTATIVA DE CADASTRO ===");
                Console.WriteLine($"Nome: {usuario.Name}");
                Console.WriteLine($"Email: {usuario.Email}");
                Console.WriteLine($"Login: {usuario.Login}");
                Console.WriteLine($"Perfil: {usuario.Perfil}");
                Console.WriteLine($"Senha: {(string.IsNullOrEmpty(usuario.Senha) ? "VAZIA" : "PREECHIDA")}");
                Console.WriteLine($"ModelState Válido: {ModelState.IsValid}");

                if (ModelState.IsValid)
                {
                    // Verifica se já existe usuário com mesmo login
                    var usuarioExistente = _usuarioRepositorio.BuscarPorLogin(usuario.Login);
                    if (usuarioExistente != null)
                    {
                        Console.WriteLine("Login já existe!");
                        TempData["MensagemErro"] = "Este login já está em uso!";
                        return View(usuario);
                    }

                    Console.WriteLine("Chamando repositório...");
                    _usuarioRepositorio.Adicionar(usuario);

                    Console.WriteLine("Usuário cadastrado com sucesso!");
                    TempData["MensagemSucesso"] = "Usuário cadastrado com sucesso!";
                    return RedirectToAction("Index");
                }
                else
                {
                    Console.WriteLine("Erros de validação:");
                    foreach (var state in ModelState)
                    {
                        foreach (var error in state.Value.Errors)
                        {
                            Console.WriteLine($"Erro em {state.Key}: {error.ErrorMessage}");
                        }
                    }
                }

                return View(usuario);
            }
            catch (Exception erro)
            {
                Console.WriteLine($"ERRO: {erro.Message}");
                Console.WriteLine($"StackTrace: {erro.StackTrace}");
                TempData["MensagemErro"] = $"Ops, não conseguimos cadastrar seu usuário! Erro: {erro.Message}";
                return View(usuario);
            }
        }
    }
}

