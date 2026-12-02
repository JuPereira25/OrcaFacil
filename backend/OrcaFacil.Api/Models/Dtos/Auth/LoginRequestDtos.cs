namespace OrcaFacil.Api.Models.Dtos.Auth
{
    public class LoginRequestDtos
    {
        public string Email { get; set; } = null!;
        public string Senha { get; set; } = null!;
    }
}