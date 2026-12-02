using System.ComponentModel.DataAnnotations;

namespace OrcaFacil.Api.Models.Dtos.Auth;

// informações que chegam
public class RegisterRequestDtos
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    public string FirstName { get; set; } = null!;
  

    [Required(ErrorMessage = "Sobrenome é obrigatório")]
    public string LastName { get; set; } = null!;


    [Required(ErrorMessage = "Email é obrigatório")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "A senha é obrigatória")]
    [MinLength(8, ErrorMessage = "A senha deve ter no mínimo 8 caracteres")]
    public string Password { get; set; } = null!;


}