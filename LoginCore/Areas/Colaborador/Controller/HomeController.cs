using LoginCore.Libraries.Login;
using LoginCore.Models.Constant;
using LoginCore.Repository.Contract;
using Microsoft.AspNetCore.Mvc;

namespace LoginCore.Areas.Colaborador
{
    public class HomeController : Controller
    {
        private IColaboradorRepository _colaboradorRepository;
        private LoginColaborador _loginColaborador;

        public HomeController(IColaboradorRepository colaboradorRepository, LoginColaborador loginColaborador)
        {
            _colaboradorRepository = colaboradorRepository;
            _loginColaborador = loginColaborador;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login() {
            return View();
        }

        [HttpPost]
        public IActionResult Login([FromForm] Models.Colaborador colaborador)
        {
            Models.Colaborador colaborador = _colaboradorRepository.Login(colaborador.email, colaborador.senha, colaborador.tipo);
            if(colaborador.email != null && colaborador.senha != null && colaborador.tipo != ColaboradorTipoConstant)
            {
                _loginColaborador.Login(colaboradorDB);

                return new RedirectResult(Url.Action(nameof(PainelGerente)));
            }
            if (colaborador.email != null && colaborador.senha != null && colaborador.tipo != ColaboradorTipoConstant)
            {
                _loginColaborador.Login(colaboradorDB);

                return new RedirectResult(Url.Action(nameof(PainelGerente)));                                                                                       
            }
        }
    }
}
