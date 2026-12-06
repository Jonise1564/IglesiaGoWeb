// using System.Security.Claims;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using IglesiaGo.Data;
// using IglesiaGo.Models;

// namespace IglesiaGo.Controllers.Api
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class NoticiasApiController : ControllerBase
//     {
//         private readonly ApplicationDbContext _context;

//         public NoticiasApiController(ApplicationDbContext context)
//         {
//             _context = context;
//         }

//         // GET: api/noticiasapi
//         [HttpGet]
//         public async Task<IActionResult> GetNoticias()
//         {
//             var noticias = await _context.Noticias
//                 .OrderByDescending(n => n.Fecha)
//                 .ToListAsync();

//             return Ok(noticias);
//         }

//         // GET: api/noticiasapi/5
//         [HttpGet("{id}")]
//         public async Task<IActionResult> GetNoticia(int id)
//         {
//             var noticia = await _context.Noticias.FindAsync(id);

//             if (noticia == null) return NotFound();

//             return Ok(noticia);
//         }

//         // PUT: api/noticiasapi/5
//         [HttpPut("{id}")]
//         [Authorize(Roles = "Admin")]
//         public async Task<IActionResult> PutNoticia(int id, [FromBody] NoticiaUpdateDto dto)
//         {
//             if (dto == null || string.IsNullOrWhiteSpace(dto.Cuerpo))
//             {
//                 return BadRequest(new { mensaje = "El cuerpo de la noticia es obligatorio." });
//             }

//             if (dto.Id != 0 && id != dto.Id)
//             {
//                 return BadRequest(new { mensaje = "El ID de la ruta no coincide con el del cuerpo." });
//             }

//             var noticia = await _context.Noticias.FindAsync(id);
//             if (noticia == null)
//             {
//                 return NotFound(new { mensaje = "Noticia no encontrada." });
//             }

//             int usuarioId = await ResolverUsuarioIdAsync();
//             if (usuarioId <= 0)
//             {
//                 return Unauthorized(new { mensaje = "No se pudo identificar el usuario autenticado." });
//             }

//             noticia.Cuerpo = dto.Cuerpo.Trim();

//             if (dto.Fecha.HasValue)
//             {
//                 noticia.Fecha = dto.Fecha.Value;
//             }

//             if (dto.ImagenPortada != null)
//             {
//                 noticia.ImagenPortada = dto.ImagenPortada.Trim();
//             }

//             noticia.UsuarioId = usuarioId;

//             await _context.SaveChangesAsync();

//             return Ok(noticia);
//         }

//         // POST: api/noticiasapi
//         [HttpPost]
//         [Authorize(Roles = "Admin")]
//         public async Task<IActionResult> PostNoticia([FromBody] NoticiaUpdateDto dto)
//         {
//             if (dto == null || string.IsNullOrWhiteSpace(dto.Cuerpo))
//             {
//                 return BadRequest(new { mensaje = "El cuerpo de la noticia es obligatorio." });
//             }

//             int usuarioId = await ResolverUsuarioIdAsync();
//             if (usuarioId <= 0)
//             {
//                 return Unauthorized(new { mensaje = "No se pudo identificar el usuario autenticado." });
//             }

//             var noticia = new Noticia
//             {
//                 Cuerpo = dto.Cuerpo.Trim(),
//                 Fecha = dto.Fecha ?? DateTime.Now,
//                 ImagenPortada = dto.ImagenPortada?.Trim() ?? string.Empty,
//                 UsuarioId = usuarioId
//             };

//             _context.Noticias.Add(noticia);
//             await _context.SaveChangesAsync();

//             return CreatedAtAction(nameof(GetNoticia), new { id = noticia.Id }, noticia);
//         }

//         private async Task<int> ResolverUsuarioIdAsync()
//         {
//             string[] posiblesClaims =
//             {
//                 ClaimTypes.NameIdentifier,
//                 "nameid",
//                 "id",
//                 "sub",
//                 "userId",
//                 "UserId"
//             };

//             foreach (var claimType in posiblesClaims)
//             {
//                 var val = User.FindFirstValue(claimType);
//                 if (!string.IsNullOrWhiteSpace(val) && int.TryParse(val, out int parsedId) && parsedId > 0)
//                 {
//                     if (await _context.Usuarios.AnyAsync(u => u.Id == parsedId))
//                     {
//                         return parsedId;
//                     }
//                 }
//             }

//             var primerUsuario = await _context.Usuarios
//                 .OrderBy(u => u.Id)
//                 .FirstOrDefaultAsync();

//             return primerUsuario?.Id ?? 0;
//         }
//     }
// }






using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IglesiaGo.Data;
using IglesiaGo.Models;

namespace IglesiaGo.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class NoticiasApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public NoticiasApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/noticiasapi
        [HttpGet]
        public async Task<IActionResult> GetNoticias()
        {
            var noticias = await _context.Noticias
                .OrderByDescending(n => n.Fecha)
                .ToListAsync();

            return Ok(noticias);
        }

        // GET: api/noticiasapi/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetNoticia(int id)
        {
            var noticia = await _context.Noticias.FindAsync(id);

            if (noticia == null) return NotFound();

            return Ok(noticia);
        }

        // PUT: api/noticiasapi/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutNoticia(int id, [FromBody] NoticiaUpdateDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Cuerpo))
            {
                return BadRequest(new { mensaje = "El cuerpo de la noticia es obligatorio." });
            }

            if (dto.Id != 0 && id != dto.Id)
            {
                return BadRequest(new { mensaje = "El ID de la ruta no coincide con el del cuerpo." });
            }

            var noticia = await _context.Noticias.FindAsync(id);
            if (noticia == null)
            {
                return NotFound(new { mensaje = "Noticia no encontrada." });
            }

            int usuarioId = await ResolverUsuarioIdAsync();
            if (usuarioId <= 0)
            {
                return Unauthorized(new { mensaje = "No se pudo identificar el usuario autenticado." });
            }

            noticia.Cuerpo = dto.Cuerpo.Trim();

            if (dto.Fecha.HasValue)
            {
                noticia.Fecha = dto.Fecha.Value;
            }

            if (dto.ImagenPortada != null)
            {
                noticia.ImagenPortada = dto.ImagenPortada.Trim();
            }

            noticia.UsuarioId = usuarioId;

            await _context.SaveChangesAsync();

            return Ok(noticia);
        }

        // POST: api/noticiasapi
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PostNoticia([FromBody] NoticiaUpdateDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Cuerpo))
            {
                return BadRequest(new { mensaje = "El cuerpo de la noticia es obligatorio." });
            }

            int usuarioId = await ResolverUsuarioIdAsync();
            if (usuarioId <= 0)
            {
                return Unauthorized(new { mensaje = "No se pudo identificar el usuario autenticado." });
            }

            var noticia = new Noticia
            {
                Cuerpo = dto.Cuerpo.Trim(),
                Fecha = dto.Fecha ?? DateTime.Now,
                ImagenPortada = dto.ImagenPortada?.Trim() ?? string.Empty,
                UsuarioId = usuarioId
            };

            _context.Noticias.Add(noticia);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetNoticia), new { id = noticia.Id }, noticia);
        }

        // DELETE: api/noticiasapi/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteNoticia(int id)
        {
            var noticia = await _context.Noticias.FindAsync(id);
            if (noticia == null)
            {
                return NotFound(new { mensaje = "Noticia no encontrada." });
            }

            _context.Noticias.Remove(noticia);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Noticia eliminada correctamente." });
        }

        private async Task<int> ResolverUsuarioIdAsync()
        {
            string[] posiblesClaims =
            {
                ClaimTypes.NameIdentifier,
                "nameid",
                "id",
                "sub",
                "userId",
                "UserId"
            };

            foreach (var claimType in posiblesClaims)
            {
                var val = User.FindFirstValue(claimType);
                if (!string.IsNullOrWhiteSpace(val) && int.TryParse(val, out int parsedId) && parsedId > 0)
                {
                    if (await _context.Usuarios.AnyAsync(u => u.Id == parsedId))
                    {
                        return parsedId;
                    }
                }
            }

            var primerUsuario = await _context.Usuarios
                .OrderBy(u => u.Id)
                .FirstOrDefaultAsync();

            return primerUsuario?.Id ?? 0;
        }
    }
}