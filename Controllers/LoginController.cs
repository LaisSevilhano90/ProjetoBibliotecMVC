
using System.Security.Claims;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_Blibiotec_MVC.Data;
using Projeto_Blibiotec_MVC.Models;
using Projeto_Blibiotec_MVC.ViewModels;

namespace Projeto_Blibiotec_MVC.Controllers
{
    public class LoginController : Controller
    {   
        // Recebendo dependencias( registradas na program)
        // permite consultar e manipular os dados do banco
        private readonly AppDbContext _context;
        // permite gerar e validar o hash das senhas
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public LoginController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }


        // exibi a telan di login
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Recebe os dados enviados pelo formulário
        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            //verifica se os dados recebidos atendem as regras de validação
            if(!ModelState.IsValid)
            {
                return View(model);
            }    

            //Busa um usuário pelo email informado e verifica se ele não está excluido
            //se não encontrar nenhum usuário ou se estiver excluido -> retorna null
            Usuario usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.Email == model.Email && u.Excluido == false);

            if(usuario == null)
            {
                ModelState.AddModelError("", "E-mail ou senha inválidos");
                return View(model);
            }

            //verifica se a senha informada corresponde ao hash armazenado.
            // o metodo recebe 3 parametros
            var resultadoSenha = _passwordHasher.VerifyHashedPassword(
                usuario,        // objeto que representa o usuario encontrado no banco.
                usuario.Senha,  // hash da senha armazenada no banco de dados.
                model.Senha     // senha digitada pelo usuario no formulario de login.
            );

            //Verifica se a senha ta incorreta
            if(resultadoSenha == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "E-mail ou senha inválidos");
                return View(model);
            }

            //verifica se a senha esta correta, mass o hash precisa ser atualizado
            if(resultadoSenha == PasswordVerificationResult.Success)
            {
                // gera um novo hash da senha utilizando as configurações de segurança atuais.
                usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

                //salva o novo hash no banco de dados
                await _context.SaveChangesAsync();
            }

            //verifica se o usuario ta cadastrado como administrador
            //verifica dentro da tabela de adm se o usuario possui registro
            //retorna true se existir pelo menos um registro que atende a uma condição informada.
            bool administrador = await _context.Administrador.AnyAsync( a => a.IdAdministrador == usuario.IdUsuario);

            bool aluno = await _context.Aluno.AnyAsync(a => a.IdAluno == usuario.IdUsuario);

            string? tipoUsuario = administrador ? "Administrador" : aluno ? "Aluno" : null;

            // cira uma lista de claim com as informações do usuario autenticado
            // claims -> sao informaçoes o usuario autenticado, permitindo identificar e controlar o acesso.
            var claims = new List<Claim>
            {
                // armazena o identificador(id) do usuario
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),

                // Armazena o nome do usuario
                new Claim(ClaimTypes.Name, usuario.Nome),

                //Armazena o email do usuario
                new Claim(ClaimTypes.Email, usuario.Email),

                // Armazena o tipo de usuario para controle de acesso
                new Claim(ClaimTypes.Role, tipoUsuario)
            };

            //cria a identidade do usuario utilisando as claims
            // ClaimsIdentity -> como se fosse uma carteirinha de identificação do usuario dentro do sistema
            // cookies -> informa que estamos utilizando o tipo de autenticação por cookies
            var identidade = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            // representar o usuario autenticado
            // classe do asp.net para representar usuario
            var principal = new ClaimsPrincipal(identidade);

             await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
             );

             return RedirectToAction("Index", "Home");
        }
             [HttpPost]
             public async Task <IActionResult> Logout()
            {
                // remove os cookies de autenticação
                await HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme
                );

                // redireciona o usuario para a tela de login
                return RedirectToAction("Index", "Login");
            }

            [HttpGet]
            public IActionResult AcessoNegado()
            {
                return View();
            }
    }
}