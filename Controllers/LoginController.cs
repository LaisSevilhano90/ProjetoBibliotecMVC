
using Microsoft.AspNetCore.Mvc;
using Projeto_Blibiotec_MVC.ViewModels;

namespace Projeto_Blibiotec_MVC.Controllers
{
    public class LoginController : Controller
    {   
        // exibi a telan di login
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Recebe os dados enviados pelo formulário
        [HttpPost]
        public IActionResult Index(LoginViewModel model)
        {
            //verifica se os dados recebidos atendem as regras de validação
            if(!ModelState.IsValid)
            {
                return View(model);
            }

            //mensagem temporária para testar o recebimento dos dados
            ModelState.AddModelError("", "Autenticação ainda não implementada");
            return View(model);

            
        }
    }
}