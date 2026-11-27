using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ec.Edu.Monster.Models;

namespace SIGH_GR06_ORM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestOrmController : ControllerBase
    {
        private readonly SIGHContext _context;

        public TestOrmController(SIGHContext context)
        {
            _context = context;
        }

        // GET: api/TestOrm/status
        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            bool canConnect = _context.Database.CanConnect();
            return Ok(new
            {
                mensaje = "Conexión ORM exitosa con Entity Framework Core",
                baseDatos = "SIGH_GR06",
                conectado = canConnect
            });
        }

        // GET: api/TestOrm/usuarios
        [HttpGet("usuarios")]
        public async Task<IActionResult> GetUsuarios()
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("UsuarioLogueado")))
            {
                return Unauthorized();
            }

            var usuarios = await _context.XeusuUsuars
                .Select(u => new
                {
                    codigo = u.XeusuCodigo,
                    estado = u.XeestCodigo,
                    empleado = u.PeperCodigoNavigation.PeperNombre + " " + u.PeperCodigoNavigation.PeperApelli,
                    email = u.PeperCodigoNavigation.PeperEmail,
                    fechaCreacion = u.XeusuFeccre
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        // GET: api/TestOrm/departamentos
        [HttpGet("departamentos")]
        public async Task<IActionResult> GetDepartamentos()
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("UsuarioLogueado")))
            {
                return Unauthorized();
            }

            var departamentos = await _context.PedepDepars.ToListAsync();
            return Ok(departamentos);
        }
    }
}
