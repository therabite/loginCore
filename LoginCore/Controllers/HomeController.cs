using System.Diagnostics;
using LoginCore.Libraries.Login;
using LoginCore.Models;
using LoginCore.Repository.Contract;
using Microsoft.AspNetCore.Mvc;
using static LoginCore.Libraries.Login.LoginCliente;

namespace LoginCore.Controllers
{
    public class HomeController : Controller
    {
        private IClienteRepository _clienteRepository;
        private LoginCliente _loginCliente;
        public HomeController(IClienteRepository clienteRepository, LoginCliente loginCliente)
        {
            _clienteRepository = clienteRepository;
            _loginCliente = loginCliente;
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Cliente cliente)
        {
            Cliente clienteDB = _clienteRepository.Login(cliente.email, cliente.senha);

            if (clienteDB.email != null && clienteDB.senha != null)
            {
                _loginCliente.Login(clienteDB);
                return new RedirectResult(Url.Action(nameof(PainelCliente)));
            }
            else
            {
                //Erro na sessão
                ViewData["MSG_E"] = "Usuário não localizado, por favor verifique e-mail e senha digitado";
                return View();
            }
        }
        public IActionResult PainelCliente()
        {
            ViewBag.Nome = _loginCliente.GetCliente().nome;
            ViewBag.CPF = _loginCliente.GetCliente().cpf;
            ViewBag.Email = _loginCliente.GetCliente().email;
            //return new ContentResult() { Content = "Este é o Painel do Cliente!" };
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

