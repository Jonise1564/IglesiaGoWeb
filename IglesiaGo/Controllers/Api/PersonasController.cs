using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using IglesiaGo.Data;
using IglesiaGo.Models;

namespace IglesiaGo.Controllers.Api
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class PersonasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PersonasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/personas
        [HttpGet]
        [Authorize(Roles = "Admin,Pastor")]
        public async Task<ActionResult<IEnumerable<Persona>>> GetPersonas([FromQuery] string? tipo)
        {
            var query = _context.Personas.AsQueryable();

            if (!string.IsNullOrEmpty(tipo))
            {
                query = query.Where(p => p.TipoPersona == tipo);
            }

            return await query.ToListAsync();
        }

        // GET: api/personas/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Pastor")]
        public async Task<ActionResult<object>> GetPersona(int id)
        {
            var persona = await _context.Personas.FindAsync(id);

            if (persona == null)
            {
                return NotFound(new { mensaje = "Persona no encontrada" });
            }

            string emailAccesoStr = string.Empty;

            if (persona.UsuarioId.HasValue && persona.UsuarioId.Value > 0)
            {
                var usuarioVinculado = await _context.Usuarios.FindAsync(persona.UsuarioId.Value);
                if (usuarioVinculado != null)
                {
                    emailAccesoStr = usuarioVinculado.Email ?? string.Empty;
                }
            }

            var resultado = new
            {
                id = persona.Id,
                documentoIdentidad = persona.DocumentoIdentidad,
                nombres = persona.Nombres,
                apellidos = persona.Apellidos,
                email = persona.Email,
                telefono = persona.Telefono,
                telefonoAlternativo = persona.TelefonoAlternativo,
                fechaNacimiento = persona.FechaNacimiento,
                genero = persona.Genero,
                estadoCivil = persona.EstadoCivil,
                direccion = persona.Direccion,
                ciudad = persona.Ciudad,
                estadoProvincia = persona.EstadoProvincia,
                codigoPostal = persona.CodigoPostal,
                pais = persona.Pais,
                tipoPersona = persona.TipoPersona,
                usuarioId = persona.UsuarioId,
                activo = persona.Activo,
                emailAcceso = emailAccesoStr
            };

            return Ok(resultado);
        }

        // GET: api/personas/usuario/5
        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<object>> GetPersonaByUsuarioId(int usuarioId)
        {
            if (usuarioId <= 0)
            {
                return BadRequest(new { mensaje = "El usuarioId no es válido." });
            }

            if (!EsMismoUsuarioOAdmin(usuarioId))
            {
                return Forbid();
            }

            var persona = await _context.Personas.FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);
            var usuarioVinculado = await _context.Usuarios.FindAsync(usuarioId);

            if (persona == null && usuarioVinculado == null)
            {
                return NotFound(new { mensaje = "No existe perfil asociado a este usuario" });
            }

            return Ok(new
            {
                id = persona?.Id ?? 0,
                documentoIdentidad = persona?.DocumentoIdentidad ?? string.Empty,
                nombres = persona?.Nombres ?? usuarioVinculado?.Nombre ?? string.Empty,
                apellidos = persona?.Apellidos ?? string.Empty,
                email = persona?.Email ?? usuarioVinculado?.Email ?? string.Empty,
                telefono = persona?.Telefono ?? string.Empty,
                telefonoAlternativo = persona?.TelefonoAlternativo ?? string.Empty,
                fechaNacimiento = persona?.FechaNacimiento,
                genero = persona?.Genero ?? string.Empty,
                estadoCivil = persona?.EstadoCivil ?? string.Empty,
                direccion = persona?.Direccion ?? string.Empty,
                ciudad = persona?.Ciudad ?? string.Empty,
                estadoProvincia = persona?.EstadoProvincia ?? string.Empty,
                codigoPostal = persona?.CodigoPostal ?? string.Empty,
                pais = persona?.Pais ?? string.Empty,
                tipoPersona = persona?.TipoPersona ?? usuarioVinculado?.Rol ?? string.Empty,
                rol = usuarioVinculado?.Rol ?? string.Empty,
                usuarioId = usuarioId,
                activo = persona?.Activo ?? (sbyte)1,
                emailAcceso = usuarioVinculado?.Email ?? string.Empty
            });
        }

        // POST: api/personas
        [HttpPost]
        [Authorize(Roles = "Admin,Pastor")]
        public async Task<ActionResult<object>> PostPersona([FromBody] PersonaAdminUpsertDto dto)
        {
            if (!string.IsNullOrWhiteSpace(dto.DocumentoIdentidad) &&
                await _context.Personas.AnyAsync(p => p.DocumentoIdentidad == dto.DocumentoIdentidad))
            {
                return BadRequest(new { mensaje = "El Documento de Identidad ya se encuentra registrado" });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                int? usuarioIdFinal = dto.UsuarioId > 0 ? dto.UsuarioId : null;
                string? emailAccesoLimpio = dto.EmailAcceso?.Trim();
                string nombreCompleto = $"{dto.Nombres} {dto.Apellidos}".Trim();

                if (!string.IsNullOrWhiteSpace(emailAccesoLimpio))
                {
                    if (await _context.Usuarios.AnyAsync(u => u.Email == emailAccesoLimpio))
                    {
                        return BadRequest(new { mensaje = "El correo de acceso ya está registrado." });
                    }

                    if (string.IsNullOrWhiteSpace(dto.Password))
                    {
                        return BadRequest(new { mensaje = "Debe ingresar una contraseña para crear el usuario." });
                    }

                    var nuevoUsuario = new Usuario
                    {
                        Nombre = string.IsNullOrWhiteSpace(nombreCompleto) ? emailAccesoLimpio : nombreCompleto,
                        Email = emailAccesoLimpio,
                        PasswordHash = GenerarHashPassword(dto.Password),
                        Rol = dto.TipoPersona == "Pastor" ? "Admin" : "Miembro",
                        FechaRegistro = DateTime.Now
                    };

                    _context.Usuarios.Add(nuevoUsuario);
                    await _context.SaveChangesAsync();
                    usuarioIdFinal = nuevoUsuario.Id;
                }

                var nuevaPersona = new Persona
                {
                    DocumentoIdentidad = dto.DocumentoIdentidad,
                    Nombres = dto.Nombres,
                    Apellidos = dto.Apellidos,
                    Email = dto.Email,
                    Telefono = dto.Telefono,
                    TelefonoAlternativo = dto.TelefonoAlternativo,
                    FechaNacimiento = dto.FechaNacimiento ?? DateTime.MinValue,
                    Genero = dto.Genero,
                    EstadoCivil = dto.EstadoCivil,
                    Direccion = dto.Direccion,
                    Ciudad = dto.Ciudad,
                    EstadoProvincia = dto.EstadoProvincia,
                    CodigoPostal = dto.CodigoPostal,
                    Pais = dto.Pais,
                    TipoPersona = dto.TipoPersona,
                    UsuarioId = usuarioIdFinal,
                    Activo = (sbyte)1
                };

                _context.Personas.Add(nuevaPersona);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return CreatedAtAction(
                    nameof(GetPersona),
                    new { id = nuevaPersona.Id },
                    new
                    {
                        id = nuevaPersona.Id,
                        usuarioId = nuevaPersona.UsuarioId,
                        nombres = nuevaPersona.Nombres,
                        apellidos = nuevaPersona.Apellidos,
                        email = nuevaPersona.Email
                    });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { mensaje = "Error al guardar el miembro y su usuario.", detalle = ex.Message });
            }
        }

        // PUT: api/personas/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Pastor")]
        public async Task<IActionResult> PutPersona(int id, [FromBody] PersonaAdminUpsertDto dto)
        {
            var personaExistente = await _context.Personas.FindAsync(id);

            if (personaExistente == null)
            {
                return NotFound(new { mensaje = "Persona no encontrada" });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                personaExistente.DocumentoIdentidad = dto.DocumentoIdentidad;
                personaExistente.Nombres = dto.Nombres;
                personaExistente.Apellidos = dto.Apellidos;
                personaExistente.Email = dto.Email;
                personaExistente.Telefono = dto.Telefono;
                personaExistente.TelefonoAlternativo = dto.TelefonoAlternativo;
                personaExistente.FechaNacimiento = dto.FechaNacimiento ?? personaExistente.FechaNacimiento;
                personaExistente.Genero = dto.Genero;
                personaExistente.EstadoCivil = dto.EstadoCivil;
                personaExistente.Direccion = dto.Direccion;
                personaExistente.Ciudad = dto.Ciudad;
                personaExistente.EstadoProvincia = dto.EstadoProvincia;
                personaExistente.CodigoPostal = dto.CodigoPostal;
                personaExistente.Pais = dto.Pais;
                personaExistente.TipoPersona = dto.TipoPersona;

                if (dto.UsuarioId > 0)
                {
                    personaExistente.UsuarioId = dto.UsuarioId;
                }

                string? emailAccesoLimpio = dto.EmailAcceso?.Trim();
                string nombreCompleto = $"{dto.Nombres} {dto.Apellidos}".Trim();

                if (!string.IsNullOrWhiteSpace(emailAccesoLimpio))
                {
                    if (personaExistente.UsuarioId.HasValue && personaExistente.UsuarioId.Value > 0)
                    {
                        var usuarioVinculado = await _context.Usuarios.FindAsync(personaExistente.UsuarioId.Value);
                        if (usuarioVinculado != null)
                        {
                            bool correoDuplicado = await _context.Usuarios
                                .AnyAsync(u => u.Email == emailAccesoLimpio && u.Id != usuarioVinculado.Id);

                            if (correoDuplicado)
                            {
                                return BadRequest(new { mensaje = "El correo de acceso ya está en uso por otro usuario." });
                            }

                            usuarioVinculado.Email = emailAccesoLimpio;
                            if (!string.IsNullOrWhiteSpace(nombreCompleto))
                            {
                                usuarioVinculado.Nombre = nombreCompleto;
                            }

                            if (!string.IsNullOrWhiteSpace(dto.Password))
                            {
                                usuarioVinculado.PasswordHash = GenerarHashPassword(dto.Password);
                            }
                        }
                    }
                    else
                    {
                        if (await _context.Usuarios.AnyAsync(u => u.Email == emailAccesoLimpio))
                        {
                            return BadRequest(new { mensaje = "El correo de acceso ya está registrado." });
                        }

                        if (string.IsNullOrWhiteSpace(dto.Password))
                        {
                            return BadRequest(new { mensaje = "Debe ingresar una contraseña para crear el usuario." });
                        }

                        var nuevoUsuario = new Usuario
                        {
                            Nombre = string.IsNullOrWhiteSpace(nombreCompleto) ? emailAccesoLimpio : nombreCompleto,
                            Email = emailAccesoLimpio,
                            PasswordHash = GenerarHashPassword(dto.Password),
                            Rol = dto.TipoPersona == "Pastor" ? "Admin" : "Miembro",
                            FechaRegistro = DateTime.Now
                        };

                        _context.Usuarios.Add(nuevoUsuario);
                        await _context.SaveChangesAsync();

                        personaExistente.UsuarioId = nuevoUsuario.Id;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                if (!PersonaExists(id)) return NotFound();
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { mensaje = "Error al actualizar el miembro y su usuario.", detalle = ex.Message });
            }
        }

        // PUT: api/personas/usuario/5
        [HttpPut("usuario/{usuarioId}")]
        public async Task<IActionResult> PutPersonaByUsuarioId(int usuarioId, [FromBody] PersonaPerfilUpdateDto dto)
        {
            if (usuarioId <= 0 || dto == null)
            {
                return BadRequest(new { mensaje = "Datos de actualización inválidos." });
            }

            if (!EsMismoUsuarioOAdmin(usuarioId))
            {
                return Forbid();
            }

            var usuarioVinculado = await _context.Usuarios.FindAsync(usuarioId);
            if (usuarioVinculado == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado." });
            }

            var emailLimpio = dto.Email?.Trim();
            if (!string.IsNullOrWhiteSpace(emailLimpio))
            {
                bool correoDuplicado = await _context.Usuarios
                    .AnyAsync(u => u.Email == emailLimpio && u.Id != usuarioId);

                if (correoDuplicado)
                {
                    return BadRequest(new { mensaje = "El correo electrónico ya está en uso por otro usuario." });
                }
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var personaExistente = await _context.Personas.FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

                if (personaExistente == null)
                {
                    personaExistente = new Persona
                    {
                        UsuarioId = usuarioId,
                        FechaNacimiento = DateTime.MinValue,
                        Activo = (sbyte)1
                    };
                    _context.Personas.Add(personaExistente);
                }

                personaExistente.Nombres = dto.Nombres;
                personaExistente.Apellidos = dto.Apellidos;
                personaExistente.Email = emailLimpio;
                personaExistente.Telefono = dto.Telefono;
                personaExistente.TelefonoAlternativo = dto.TelefonoAlternativo;
                personaExistente.Direccion = dto.Direccion;
                personaExistente.Ciudad = dto.Ciudad;
                personaExistente.EstadoProvincia = dto.EstadoProvincia;
                personaExistente.Pais = dto.Pais;

                if (!string.IsNullOrWhiteSpace(emailLimpio))
                {
                    usuarioVinculado.Email = emailLimpio;
                }

                string nombreCompleto = $"{dto.Nombres} {dto.Apellidos}".Trim();
                if (!string.IsNullOrWhiteSpace(nombreCompleto))
                {
                    usuarioVinculado.Nombre = nombreCompleto;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { mensaje = "Error de concurrencia al actualizar el perfil." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { mensaje = "Error al actualizar el perfil.", detalle = ex.Message });
            }
        }

        // PUT: api/personas/usuario/5/password
        [HttpPut("usuario/{usuarioId}/password")]
        public async Task<IActionResult> CambiarPasswordByUsuarioId(int usuarioId, [FromBody] CambiarPasswordPerfilDto dto)
        {
            if (usuarioId <= 0)
            {
                return BadRequest(new { mensaje = "El usuarioId no es válido." });
            }

            if (!EsMismoUsuarioOAdmin(usuarioId))
            {
                return Forbid();
            }

            if (dto == null || string.IsNullOrWhiteSpace(dto.PasswordActual) || string.IsNullOrWhiteSpace(dto.NuevaPassword))
            {
                return BadRequest(new { mensaje = "Debe completar la contraseña actual y la nueva contraseña." });
            }

            if (!string.IsNullOrEmpty(dto.ConfirmarPassword) && dto.NuevaPassword != dto.ConfirmarPassword)
            {
                return BadRequest(new { mensaje = "La nueva contraseña y su confirmación no coinciden." });
            }

            if (dto.NuevaPassword.Length < 6)
            {
                return BadRequest(new { mensaje = "La nueva contraseña debe tener al menos 6 caracteres." });
            }

            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado." });
            }

            if (!VerificarPasswordActual(usuario, dto.PasswordActual))
            {
                return BadRequest(new { mensaje = "La contraseña actual es incorrecta." });
            }

            usuario.PasswordHash = GenerarHashPassword(dto.NuevaPassword);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(500, new { mensaje = "Error de concurrencia al actualizar la contraseña." });
            }

            return Ok(new { mensaje = "Contraseña actualizada correctamente." });
        }

        // PATCH: api/personas/5/estado?activar=false
        [HttpPatch("{id}/estado")]
        [Authorize(Roles = "Admin,Pastor")]
        public async Task<IActionResult> CambiarEstadoPersona(int id, [FromQuery] bool activar = false)
        {
            sbyte nuevoEstado = activar ? (sbyte)1 : (sbyte)0;

            var filasAfectadas = await _context.Personas
                .Where(p => p.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Activo, nuevoEstado));

            if (filasAfectadas == 0)
            {
                return NotFound(new { mensaje = "Persona no encontrada" });
            }

            string mensajeEstado = activar ? "activado" : "desactivado";
            return Ok(new { mensaje = $"Miembro {mensajeEstado} con éxito" });
        }

        private bool EsMismoUsuarioOAdmin(int usuarioId)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Pastor"))
            {
                return true;
            }

            var claimId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? User.FindFirst("sub")?.Value
                       ?? User.FindFirst("usuarioId")?.Value;

            return int.TryParse(claimId, out int tokenUserId) && tokenUserId == usuarioId;
        }

        private bool PersonaExists(int id)
        {
            return _context.Personas.Any(e => e.Id == id);
        }

        private bool VerificarPasswordActual(Usuario usuario, string passwordActual)
        {
            if (string.IsNullOrWhiteSpace(usuario.PasswordHash) || string.IsNullOrEmpty(passwordActual))
            {
                return false;
            }

            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<Usuario>();

            try
            {
                var resultado = hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, passwordActual);
                if (resultado == Microsoft.AspNetCore.Identity.PasswordVerificationResult.Success ||
                    resultado == Microsoft.AspNetCore.Identity.PasswordVerificationResult.SuccessRehashNeeded)
                {
                    return true;
                }
            }
            catch (FormatException)
            {
                // Formato legado (texto plano o SHA256 Base64)
            }

            if (usuario.PasswordHash == passwordActual)
            {
                return true;
            }

            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(passwordActual));
            var hashSha256 = Convert.ToBase64String(bytes);

            return usuario.PasswordHash == hashSha256;
        }

        private string GenerarHashPassword(string password)
        {
            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<Usuario>();
            var usuarioDummy = new Usuario();
            return hasher.HashPassword(usuarioDummy, password);
        }
    }
}