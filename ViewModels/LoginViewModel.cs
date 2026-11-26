using System.ComponentModel.DataAnnotations;

namespace Projeto_Blibiotec_MVC.ViewModels;
public class LoginViewModel
{
    [Required(ErrorMessage = "Informe o e-mail")]
    [EmailAddress(ErrorMessage = "Informe um email válido")]
    public string Email { get; set;}
    [Required(ErrorMessage = "Informe a senha")]
    public string? Senha {get;set;} 
}