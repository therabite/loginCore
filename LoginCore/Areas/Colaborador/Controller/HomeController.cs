using LoginCore.Libraries.Login;
using LoginCore.Models.Constant;
using LoginCore.Repository.Contract;
using Microsoft.AspNetCore.Mvc;

namespace ProjetoNilson4.Areas.Colaborador.Controllers
{
    [Area("Colaborador")]
    public class HomeController : Controller
    {
        private IColaboradorRepository _repositoryColaborador;
        private LoginColaborador _loginColaborador;

        public HomeController(IColaboradorRepository repositoryColaborador, LoginColaborador loginColaborador)
        {
            _repositoryColaborador = repositoryColaborador;
            _loginColaborador = loginColaborador;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Logout()
        {
            _loginColaborador.Logout();
            return RedirectToAction("Login", "Home");
        }

        [HttpPost]
        public IActionResult Login([FromForm] LoginCore.Models.Colaborador colaborador)
        {
            var colaboradorDB = _repositoryColaborador.Login(colaborador.email, colaborador.senha);

            if (colaboradorDB != null && !string.IsNullOrEmpty(colaboradorDB.email) && !string.IsNullOrEmpty(colaboradorDB.senha))
            {
                if (colaboradorDB.tipo == ColaboradorTipoConstant.Gerente)
                {
                    _loginColaborador.Login(colaboradorDB);
                    var redirectUrl = Url.Action(nameof(PainelGerente));
                    if (!string.IsNullOrEmpty(redirectUrl))
                    {
                        return new RedirectResult(redirectUrl);
                    }
                    return RedirectToAction(nameof(Index));
                }
                else if (colaboradorDB.tipo == ColaboradorTipoConstant.Comum)
                {
                    _loginColaborador.Login(colaboradorDB);
                    var redirectUrl = Url.Action(nameof(PainelComum));
                    if (!string.IsNullOrEmpty(redirectUrl))
                    {
                        return new RedirectResult(redirectUrl);
                    }
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewData["MSG_E"] = "Usuário não encontrado, verifique email e senha digitado";
            return View();
        }


        public IActionResult PainelGerente()
        {
            ViewBag.Nome = _loginColaborador.GetColaborador().nome;
            ViewBag.Tipo = _loginColaborador.GetColaborador().tipo;
            ViewBag.Email = _loginColaborador.GetColaborador().email;
            return View();

        }

        public IActionResult PainelComum()
        {
            ViewBag.Nome = _loginColaborador.GetColaborador().nome;
            ViewBag.Tipo = _loginColaborador.GetColaborador().tipo;
            ViewBag.Email = _loginColaborador.GetColaborador().email;
            return View();

        }
        public IActionResult Painel()
        {
            return View();
        }
    }
}