using Microsoft.AspNetCore.Mvc;
using AutoClean.Data;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace AutoClean.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            // Estadísticas para el dashboard
            ViewBag.TotalClientes = await _context.Clientes.CountAsync();
            ViewBag.TotalTurnos = await _context.Turnos.CountAsync();
            ViewBag.TurnosPendientes = await _context.Turnos.CountAsync(t => t.EstadoTurno == "Pendiente");
            ViewBag.TurnosHoy = await _context.Turnos.CountAsync(t => t.FechaTurno.Date == DateTime.Today);
            ViewBag.ServiciosActivos = await _context.Servicios.CountAsync(s => s.Estado != "Finalizado");
            ViewBag.TotalVehiculos = await _context.Vehiculos.CountAsync();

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

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}