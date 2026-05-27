using System.Diagnostics;
using LoginCore.Libraries.Login;
using LoginCore.Models;
using LoginCore.Repository.Contract;
using Microsoft.AspNetCore.Mvc;

namespace LoginCore.Controllers
{
    public class HomeController : Controller
    {

        public HomeController(IClienteRepository clienteRepository, Login loginCliente) 
        {
            _clienteRepository = clienteRepository;
            _loginCliente = loginCliente;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
    public IActionResult Login([FromForm]Cliente cliente)
        {
            Cliente clienteDB = _clienteRepository.Login(cliente.email, cliente.Senha);

            if (clienteDB.email != null && clienteDB.senha != null)
            {
                _loginCliente.Login(clienteDB);
                return new RedirectResult(Url.Action(nameof(PainelCliente)));
            }
            else
            {
                ViewData["MSG_E"] = "Usuário não localizado, por favor verifique e-mail e senha digitado";
                return View();
            }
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