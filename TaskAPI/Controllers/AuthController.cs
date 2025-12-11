using Microsoft.AspNetCore.Mvc;
using TaskEntidades;
using TaskInterface;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto login)
    { 
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
         
        var token = await _authService.AuthenticateAsync(login);

        if (token == null)
        { 
            return Unauthorized(new { Message = "Credenciales inválidas o usuario no encontrado." });
        }
         
        return Ok(new { Token = token });
    }
}