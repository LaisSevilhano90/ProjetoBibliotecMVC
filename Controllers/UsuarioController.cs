
using Projeto_Blibiotec_MVC.Data;
using Projeto_Blibiotec_MVC.Models;
using Projeto_Blibiotec_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_Blibiotec_MVC.Data;
using Projeto_Blibiotec_MVC.Models;


namespace Projeto_Blibiotec_MVC.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuarioController : Controller
{
    private readonly AppDbContext _context;

    //permite acessar as informações do ambiente da aplicaçã, como o caminho da pasta wwwroot
    private readonly IWebHostEnvironment _environment;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioController(AppDbContext context, IWebHostEnvironment environment, IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _environment = environment;
        _passwordHasher = passwordHasher;
    }


    //carrega os cursos cadastrados no banco de dados
    //ViewBag -> utiliza tipagem dinâmica, permitindo criar e acessar as propriedades sem precisar realizar uma conversão explicita de tipo
    private async Task CarregarCursos()
    {
        ViewBag.Cursos = await _context.Curso
         .OrderBy(c => c.Nome)
         .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        // carrega os cursos cadastrados
        await CarregarCursos();
        //retorna a view com uma viewmodel vazia
        // por boa praticas é bom retornar a viewmodel para garantir que o model seja inicializado
        //instanciando o objeto CadstrarUsuarioViewMoedl
        return View(new CadastrarUsuarioViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
    {
        if (model.TipoUsuario != "Aluno" && model.TipoUsuario != "Adiministrador")
        {
            ModelState.AddModelError("TipoUsuario", "Tipo de usuario Inválido.");
        }

        bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == model.Email);

        if (emailExiste)
        {
            ModelState.AddModelError("Email", "Este email ja está cadastrado.");
        }

        //valida campos especificos de aluno
        if (model.TipoUsuario == "Aluno")
        {
            //valida se o campo está vazio ou se possui espaços em branco
            if (string.IsNullOrWhiteSpace(model.Matricula))
            {
                ModelState.AddModelError("Matricula", "Informe a matricula.");
            }
            else
            {
                bool matriculaExiste = await _context.Aluno.AnyAsync(a => a.Matricula == model.Matricula);

                if (matriculaExiste)
                {
                    ModelState.AddModelError("Matricula", "Esta matricula já está cadastrada.");
                }
            }

            if (!model.DataNascimento.HasValue)
            {
                ModelState.AddModelError("DataNascimento", "Informe a data de nascimento.");
            }
            else if (model.DataNascimento.Value >= DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError("DataNacimento", "Data de nascimento inválida.");
            }

            bool cursoExiste = await _context.Curso.AnyAsync(c => c.IdCurso == model.IdCurso)

              if (!cursoExiste)
            {
                ModelState.AddModelError("IdCurso", "Selecione um curso válido.");
            }
        }
    }
}