using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IglesiaGo.Data;
using IglesiaGo.Models;

namespace IglesiaGo.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // POST: Auth/Login
        [HttpPost]
        public IActionResult Login([FromBody] LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // 1. Buscar usuario por email y validar con PasswordHasher (con migración automática de claves viejas)
                var usuario = _context.Usuarios
                    .FirstOrDefault(u => u.Email == model.Email);

                if (usuario != null && VerificarYMigrarPassword(usuario, model.Password))
                {
                    // 2. Generar el Token con el rol real proveniente de MySQL
                    var token = GenerarTokenJWT(usuario);

                    // 3. REGISTRAR LA COOKIE PARA NAVEGACIÓN WEB (C# / AdminController)
                    Response.Cookies.Append("jwtToken", token, new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = false, // Ponlo en 'true' si usas HTTPS obligatorio
                        SameSite = SameSiteMode.Lax,
                        Expires = DateTime.UtcNow.AddMinutes(60)
                    });

                    return Ok(new { token = token, message = "Login exitoso" });
                }

                return Unauthorized(new { message = "Credenciales inválidas" });
            }

            return BadRequest(ModelState);
        }

        // Método opcional pero recomendado para limpiar la Cookie al salir
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("jwtToken");
            return Ok(new { message = "Sesión cerrada correctamente" });
        }

        private bool VerificarYMigrarPassword(Usuario usuario, string passwordIngresada)
        {
            if (string.IsNullOrWhiteSpace(usuario.PasswordHash) || string.IsNullOrEmpty(passwordIngresada))
            {
                return false;
            }

            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<Usuario>();

            // 1. Validar formato actual de PasswordHasher (AQAAAA...)
            try
            {
                var resultado = hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, passwordIngresada);

                if (resultado == Microsoft.AspNetCore.Identity.PasswordVerificationResult.Success)
                {
                    return true;
                }

                if (resultado == Microsoft.AspNetCore.Identity.PasswordVerificationResult.SuccessRehashNeeded)
                {
                    usuario.PasswordHash = hasher.HashPassword(usuario, passwordIngresada);
                    _context.SaveChanges();
                    return true;
                }
            }
            catch (FormatException)
            {
                // No es Base64 válido para PasswordHasher (ej. texto plano); pasa al fallback legado
            }

            // 2. Compatibilidad temporal con contraseñas legadas (texto plano o SHA256 Base64)
            bool coincideTextoPlano = usuario.PasswordHash == passwordIngresada;
            bool coincideSha256 = usuario.PasswordHash == GenerarHashSha256Legacy(passwordIngresada);

            if (coincideTextoPlano || coincideSha256)
            {
                usuario.PasswordHash = hasher.HashPassword(usuario, passwordIngresada);
                _context.SaveChanges();
                return true;
            }

            return false;
        }

        private string GenerarHashSha256Legacy(string password)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private string GenerarTokenJWT(Usuario usuario)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            string rolUsuario = string.IsNullOrWhiteSpace(usuario.Rol) ? "Miembro" : usuario.Rol;

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim("UsuarioId", usuario.Id.ToString()),
                new Claim(ClaimTypes.Role, rolUsuario)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}