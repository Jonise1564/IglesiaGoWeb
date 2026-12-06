// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using IglesiaGo.Data;
// using IglesiaGo.Models;

// namespace IglesiaGo.Controllers.Api
// {
//     [ApiController]
//     [Route("api/[controller]")]
//     public class UsuariosController : ControllerBase
//     {
//         private readonly ApplicationDbContext _context;

//         public UsuariosController(ApplicationDbContext context)
//         {
//             _context = context;
//         }

//         // GET: api/usuarios
//         [HttpGet]
//         public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
//         {
//             return await _context.Usuarios.ToListAsync();
//         }

//         // GET: api/usuarios/5
//         [HttpGet("{id}")]
//         public async Task<ActionResult<Usuario>> GetUsuario(int id)
//         {
//             var usuario = await _context.Usuarios.FindAsync(id);
//             if (usuario == null)
//             {
//                 return NotFound(new { mensaje = "Usuario no encontrado" });
//             }
//             return usuario;
//         }

//         // POST: api/usuarios (Crear usuario)
//         [HttpPost]
//         public async Task<ActionResult<Usuario>> PostUsuario([FromBody] UsuarioDto dto)
//         {
//             if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email))
//             {
//                 return BadRequest(new { mensaje = "El correo electrónico ya se encuentra registrado." });
//             }

//             var nuevoUsuario = new Usuario
//             {
//                 Nombre = dto.Nombre,
//                 Email = dto.Email,
//                 PasswordHash = dto.PasswordHash,
//                 Rol = dto.Rol,
//                 FechaRegistro = DateTime.Now
//             };

//             _context.Usuarios.Add(nuevoUsuario);
//             await _context.SaveChangesAsync();

//             return CreatedAtAction(nameof(GetUsuario), new { id = nuevoUsuario.Id }, nuevoUsuario);
//         }

//         // PUT: api/usuarios/5 (Modificar usuario)
//         [HttpPut("{id}")]
//         public async Task<IActionResult> PutUsuario(int id, [FromBody] UsuarioDto dto)
//         {
//             var usuarioExistente = await _context.Usuarios.FindAsync(id);
//             if (usuarioExistente == null)
//             {
//                 return NotFound(new { mensaje = "Usuario no encontrado" });
//             }

//             usuarioExistente.Nombre = dto.Nombre;
//             usuarioExistente.Email = dto.Email;
//             usuarioExistente.Rol = dto.Rol;

//             // Si se proporciona un nuevo PasswordHash, se actualiza; de lo contrario se mantiene el anterior
//             if (!string.IsNullOrEmpty(dto.PasswordHash))
//             {
//                 usuarioExistente.PasswordHash = dto.PasswordHash;
//             }

//             try
//             {
//                 await _context.SaveChangesAsync();
//             }
//             catch (DbUpdateConcurrencyException)
//             {
//                 if (!_context.Usuarios.Any(e => e.Id == id)) return NotFound();
//                 throw;
//             }

//             return NoContent();
//         }

//         // DELETE: api/usuarios/5
//         [HttpDelete("{id}")]
//         public async Task<IActionResult> DeleteUsuario(int id)
//         {
//             var usuario = await _context.Usuarios.FindAsync(id);
//             if (usuario == null)
//             {
//                 return NotFound(new { mensaje = "Usuario no encontrado" });
//             }

//             _context.Usuarios.Remove(usuario);
//             await _context.SaveChangesAsync();

//             return NoContent();
//         }
//     }
// }