using Controle_de_Contatos.Filters;
using Controle_de_Contatos.Helper;
using Controle_de_Contatos.Models;
using Controle_de_Contatos.Repositorio;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace Controle_de_Contatos.Controllers
{
    [PaginaParaUsuarioLogado]
    public class ContatoController : Controller
    {
        private readonly IContatoRepositorio _contatoRepositorio;
        private readonly ISessao _sessao;

        // CORREÇÃO: Atribuir _sessao no construtor!
        public ContatoController(IContatoRepositorio contatoRepositorio, ISessao sessao)
        {
            _contatoRepositorio = contatoRepositorio;
            _sessao = sessao; // <-- FALTAVA ESSA LINHA!
        }

        // LISTAGEM DE CONTATOS
        public IActionResult Index(string termoBusca)
        {
            try
            {
                // Verifica se o usuário está logado
                UsuarioModel usuarioLogado = _sessao.BuscarSessaoDoUsuario();

                if (usuarioLogado == null)
                {
                    TempData["MensagemErro"] = "Sessão expirada. Faça login novamente.";
                    return RedirectToAction("Index", "Login");
                }

                List<ContatoModel> contatos;

                if (!string.IsNullOrEmpty(termoBusca))
                {
                    // Busca com filtro APENAS do usuário logado
                    contatos = _contatoRepositorio.Buscar(usuarioLogado.Id, termoBusca);
                    ViewBag.TermoBusca = termoBusca;
                    ViewBag.ResultadoBusca = $"Resultados para: {termoBusca}";
                }
                else
                {
                    // Busca todos os contatos APENAS do usuário logado
                    contatos = _contatoRepositorio.BuscarTodos(usuarioLogado.Id);
                }

                return View(contatos);
            }
            catch (Exception erro)
            {
                TempData["MensagemErro"] = $"Erro ao carregar contatos: {erro.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        // EXIBIR FORMULÁRIO DE CRIAÇÃO (GET)
        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Criar(ContatoModel contato)
        {
            try
            {
                // PEGA O USUÁRIO LOGADO (IMPORTANTE!)

                UsuarioModel usuarioLogado = _sessao.BuscarSessaoDoUsuario();
                contato.UsuarioId = usuarioLogado.Id;
                contato = _contatoRepositorio.Adicionar(contato);

                if (usuarioLogado == null)
                {
                    TempData["MensagemErro"] = "Sessão expirada. Faça login novamente.";
                    return RedirectToAction("Index", "Login");
                }

                // ASSOCIA O CONTATO AO USUÁRIO LOGADO
                contato.UsuarioId = usuarioLogado.Id;

                // Verifica se já existe contato com mesmo email para ESTE USUÁRIO
                var contatoExistente = _contatoRepositorio.BuscarPorEmail(contato.Email, usuarioLogado.Id);

                if (contatoExistente != null)
                {
                    TempData["MensagemAviso"] = "Já existe um contato com este e-mail na sua lista!";
                    return View(contato);
                }

                // Salva o contato
                _contatoRepositorio.Adicionar(contato);

                TempData["MensagemSucesso"] = "Contato cadastrado com sucesso!";
                return RedirectToAction("Index");
            }
            catch (Exception erro)
            {
                TempData["MensagemErro"] = $"Erro ao cadastrar: {erro.Message}";
                return View(contato);
            }
        }
        public IActionResult Sobre()
        {
            // INFORMAÇÃO
            TempData["MensagemInfo"] = "Esta aplicação foi desenvolvida para gerenciar seus contatos.";
            return View();
        }        // EXIBIR FORMULÁRIO DE EDIÇÃO (GET)
        public IActionResult Editar(int id)
        {
            try
            {
                UsuarioModel usuarioLogado = _sessao.BuscarSessaoDoUsuario();

                if (usuarioLogado == null)
                {
                    TempData["MensagemErro"] = "Sessão expirada. Faça login novamente.";
                    return RedirectToAction("Index", "Login");
                }

                ContatoModel contato = _contatoRepositorio.BuscarPorId(id, usuarioLogado.Id);

                if (contato == null)
                {
                    TempData["MensagemErro"] = "Contato não encontrado ou você não tem permissão para editá-lo.";
                    return RedirectToAction("Index");
                }

                return View(contato);
            }
            catch (Exception erro)
            {
                TempData["MensagemErro"] = $"Erro ao carregar contato: {erro.Message}";
                return RedirectToAction("Index");
            }
        }

        // RECEBER DADOS DO FORMULÁRIO DE EDIÇÃO (POST)
        [HttpPost]
        public IActionResult Alterar(ContatoModel contato)
        {
            try
            {
                UsuarioModel usuarioLogado = _sessao.BuscarSessaoDoUsuario();

                if (usuarioLogado == null)
                {
                    TempData["MensagemErro"] = "Sessão expirada. Faça login novamente.";
                    return RedirectToAction("Index", "Login");
                }

                if (ModelState.IsValid)
                {
                    _contatoRepositorio.Atualizar(contato, usuarioLogado.Id);
                    TempData["MensagemSucesso"] = "Contato alterado com sucesso!";
                    return RedirectToAction("Index");
                }
                return View("Editar", contato);
            }
            catch (Exception erro)
            {
                TempData["MensagemErro"] = $"Ops, não conseguimos alterar seu contato: {erro.Message}";
                return RedirectToAction("Index");
            }
        }

        // EXIBIR PÁGINA DE CONFIRMAÇÃO DE EXCLUSÃO (GET)
        public IActionResult ApagarConfirmacao(int id)
        {
            try
            {
                UsuarioModel usuarioLogado = _sessao.BuscarSessaoDoUsuario();

                if (usuarioLogado == null)
                {
                    TempData["MensagemErro"] = "Sessão expirada. Faça login novamente.";
                    return RedirectToAction("Index", "Login");
                }

                ContatoModel contato = _contatoRepositorio.BuscarPorId(id, usuarioLogado.Id);

                if (contato == null)
                {
                    TempData["MensagemErro"] = "Contato não encontrado ou você não tem permissão para apagá-lo.";
                    return RedirectToAction("Index");
                }

                return View(contato);
            }
            catch (Exception erro)
            {
                TempData["MensagemErro"] = $"Erro ao carregar contato: {erro.Message}";
                return RedirectToAction("Index");
            }
        }

        // EXECUTAR A EXCLUSÃO (POST)
        [HttpPost]
        public IActionResult Apagar(int id)
        {
            try
            {
                UsuarioModel usuarioLogado = _sessao.BuscarSessaoDoUsuario();

                if (usuarioLogado == null)
                {
                    TempData["MensagemErro"] = "Sessão expirada. Faça login novamente.";
                    return RedirectToAction("Index", "Login");
                }

                bool apagado = _contatoRepositorio.Apagar(id, usuarioLogado.Id);

                if (apagado)
                {
                    TempData["MensagemSucesso"] = "Contato apagado com sucesso!";
                }
                else
                {
                    TempData["MensagemErro"] = "Não foi possível apagar o contato.";
                }

                return RedirectToAction("Index");
            }
            catch (Exception erro)
            {
                TempData["MensagemErro"] = $"Erro ao apagar contato: {erro.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}