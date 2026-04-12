using Microsoft.AspNetCore.Mvc;

namespace TiendaBack.Controllers
{
    public class Productos : Controller
    {
        [HttpGet("ping")]
        public IActionResult Ping()
        {
            Console.WriteLine("✅ Frontend conectado desde React");

            return Ok(new
            {
                mensaje = "Conectado correctamente al backend"
            });
        }
    }
}
