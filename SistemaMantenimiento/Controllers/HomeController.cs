using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SistemaMantenimiento.Data;
using SistemaMantenimiento.Models;
using SistemaMantenimiento.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace SistemaMantenimiento.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var dashboard = new DashboardViewModel
            {
                TotalClientes = _context.Clientes.Count(),
                TotalEquipos = _context.Equipos.Count(),
                TotalMantenimientos = _context.Mantenimientos.Count(),

                ProximosMantenimientos = _context.Mantenimientos
                             .Include(m => m.Equipo)
                             .Where(m => m.ProximaVisita != null)
                             .OrderBy(m => m.ProximaVisita)
                             .Take(5)
                             .Select(m => new ProximoMantenimientoViewModel
                             {
                                Equipo = m.Equipo.TipoEquipo + " - " + m.Equipo.Marca,
                                ProximaVisita = m.ProximaVisita
                            })
                            .ToList()
            };

            return View(dashboard);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}