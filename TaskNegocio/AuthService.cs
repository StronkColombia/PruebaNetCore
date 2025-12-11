// TaskNegocio/AuthService.cs
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TaskDATA;  
using TaskEntidades;
using TaskInterface;

namespace TaskNegocio
{ 
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<string?> AuthenticateAsync(LoginDto login)
        {
            // 1. Validar el usuario: BUSCA EL USUARIO EN LA DB EN MEMORIA
            var user = await _context.Users
                .AsNoTracking() // Recomendado para solo lectura
                .FirstOrDefaultAsync(u =>
                    u.Email == login.Email &&
                    u.PasswordHash == login.Password // Compara con el valor del seed data
                );

            if (user == null)
            {
                return null; // Credenciales inválidas (causa el 401)
            }

            // 2. Generar el Token JWT
            return GenerateJwtToken(user);
        }

        private string GenerateJwtToken(User user)
        {
            // Manejo de la clave desde appsettings.json
            var jwtKey = _config["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not found in configuration.");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Claims: Contienen información del usuario dentro del token
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2), // Token expira en 2 horas
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}