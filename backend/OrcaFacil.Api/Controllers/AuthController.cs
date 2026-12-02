using Microsoft.AspNetCore.Mvc;
using OrcaFacil.Api.Models.Dtos.Auth;

namespace OrcaFacil.Api.Controllers;
[ApiController]
[Route("api/v1/auth")]

public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDtos>> Register(RegisterRequestDtos request)
    {
        var user = await _authService.RegisterAsync(request);

        if (user is null)
            return Conflict("Este e-mail já está cadastrado.");

        return Created("", user);
    }
}