using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Api.Controllers;

public record LoginRequest(string Usuario, string Senha);

[ApiController, AllowAnonymous, Route("api/auth")]
public class AuthController(IConfiguration config, SymmetricSecurityKey chave) : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login(LoginRequest d)
    {
        var senha = config["Auth:Senha"];
        if (string.IsNullOrEmpty(senha) || d.Senha != senha || d.Usuario != (config["Auth:Usuario"] ?? "admin"))
            return Problem("Usuário ou senha inválidos.", statusCode: 401);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([new Claim("sub", d.Usuario)]),
            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new(chave, SecurityAlgorithms.HmacSha256)
        });
        return Ok(new { token });
    }
}
