// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.EntityFrameworkCore;
// using System.Threading.Tasks;
// using System.Linq;
// using IglesiaGo.Data;

// namespace IglesiaGo.Controllers
// {
//     [Authorize(Roles = "Admin,Pastor,Lider,Líder")]
//     public class AdminController : Controller
//     {
//         private readonly ApplicationDbContext _context;

//         public AdminController(ApplicationDbContext context)
//         {
//             _context = context;
//         }

//         [HttpGet]
//         public async Task<IActionResult> Dashboard()
//         {
//             var miembros = await _context.Personas.ToListAsync();
//             ViewBag.MensajesNoLeidos = await _context.Consultas.CountAsync(m => !m.Atendido);
            
//             return View(miembros);
//         }
//     }
// }


using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using IglesiaGo.Data;
using IglesiaGo.Models;

namespace IglesiaGo.Controllers
{
    [Authorize(Roles = "Admin,Pastor,Lider,Líder")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var miembros = await _context.Personas.ToListAsync();
            ViewBag.MensajesNoLeidos = await _context.Consultas.CountAsync(m => !m.Atendido);
        
            ViewBag.PersonaEdicion = new Persona(); 

            return View(miembros);
        }
    }
}