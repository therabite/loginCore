using LoginCore.Models;
using LoginCore.Repository.Contract;
using Microsoft.AspNetCore.Mvc;

namespace ProjetoNiveisLogin.Controllers
{
    public class ClienteController : Controller
    {
        private IClienteRepository _clienteRepository;

        public ClienteController(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        [HttpGet]
        public IActionResult Cadastro()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Cadastro(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                if (cliente.senha == cliente.confirmacaoSenha)
                {
                    _clienteRepository.Cadastrar(cliente);
                    return RedirectToAction("LoginCliente", "Home");
                }
                else
                {
                    return View(cliente);
                }
            }
            else
            {
                return View(cliente);
            }
        }
    }
}