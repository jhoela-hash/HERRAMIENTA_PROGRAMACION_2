using Microsoft.AspNetCore.Mvc;

namespace TiendaVirtual.Controllers
{
    public class CategoriasController : Controller
    {

        public IActionResult Index()
        { 
            return View();
        }
    }
}
