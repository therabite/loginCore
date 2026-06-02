using System.Diagnostics;
using LoginCore.Libraries.Login;
using LoginCore.Models;
using LoginCore.Repository.Contract;
using Microsoft.AspNetCore.Mvc;

namespace LoginCore.Controllers
{
    public class HomeCntroller : Controller 
    {
        private IClienteRepository _clienteRepository;
        private IColaboradorRepository _colaboradorRepository;
        private LoginColaborador _loginColaborador;
        private LoginCliente _loginCliente;
        public HomeCntroller(IClienteRepository clienteRepository, IColaboradorRepository colaboradorRepository, LoginCliente loginCliente, LoginColaborador loginColaborador)
        {
            _clienteRepository = clienteRepository;
            _colaboradorRepository = colaboradorRepository;
            _loginCliente = loginCliente;
            _loginColaborador = loginColaborador;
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

        public IActionResult Login()
        {
            return View();
        }
        public IActionResult LoginCliente()
        {
            return View();
        }
        [HttpPost]

        public IActionResult LoginCliente([FromForm] Cliente cliente)
        {
            Cliente clienteDB = _clienteRepository.Login(cliente.email, cliente.senha);

            if (clienteDB.email != null && clienteDB.senha != null)
            {
                _loginCliente.Login(clienteDB);
                return new RedirectResult(Url.Action(nameof(PainelCliente)));
            }
            else
            {
                // erro na sessão
                ViewData["MSG_E"] = "Usuário não localizado, por favor verifique e-mail e senha digitado";
                return View();
            }


        }

        [HttpGet]
        public IActionResult LoginColaborador()
        {
            return View();
        }

        [HttpPost]
        public IActionResult LoginColaborador([FromForm] Colaborador colaborador)
        {
            Colaborador colaboradorDB = _colaboradorRepository.Login(colaborador.email, colaborador.senha);

            if (colaboradorDB.email != null && colaboradorDB.senha != null)
            {
                _loginColaborador.Login(colaboradorDB);
                return new RedirectResult(Url.Action(nameof(PainelColaborador)));
            }
            else
            {
                ViewData["MSG_E"] = "Colaborador não localizado, por favor verifique e-mail e senha digitado";
                return View();
            }
        }

        public IActionResult PainelCliente()
        {
            ViewBag.Nome = _loginCliente.GetCliente().nome;
            ViewBag.CPF = _loginCliente.GetCliente().cpf;
            ViewBag.email = _loginCliente.GetCliente().email;
            //return new ContentResult() { Content = "Este é o Painel do Cliente!};
            return View();
        }

        public IActionResult PainelColaborador()
        {
            ViewBag.Nome = _loginColaborador.GetColaborador().nome;
            ViewBag.Tipo = _loginColaborador.GetColaborador().tipo;
            ViewBag.email = _loginColaborador.GetColaborador().email;

            return View();
        }

        public IActionResult LogoutCliente()
        {
            _loginCliente.Logout();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult LogoutColaborador()
        {
            _loginCliente.Logout();
            return RedirectToAction(nameof(Index));
        }

    }
}