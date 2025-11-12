using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SysInventarioDeploy.Data;
using SysInventarioDeploy.Models;
using System.Diagnostics;

namespace SysInventarioDeploy.Controllers
{
    public class HomeController : Controller
    {
        private readonly InventarioContext _context;

       

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger , InventarioContext context)
        {
            _logger = logger;
            _context = context;

        }
        [HttpGet]
        public IActionResult ObtenerDatosGrafico()
        {
            var productos = _context.Producto
                .Select(p => new {
                    p.Nombre,
                    p.Cantidad,
                    p.StockMinimo
                })
                .ToList();

            return Json(productos);
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
