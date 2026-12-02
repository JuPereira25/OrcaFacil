namespace OrcaFacil.Api.Models.Dtos.Auth
{
    public class AuthResponseDtos
    {
        public long Id { get; set; }
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;
    }
}