using AutoClean.Core.Models;
using AutoClean.Data;
using AutoClean.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AutoClean.Controllers
{
    public class ServiciosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServiciosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Servicios (Consultar Historial - HU0205)
        public async Task<IActionResult> Index(DateTime? fechaInicio, DateTime? fechaFin, string estado)
        {
            var servicios = _context.Servicios
                .Include(s => s.Cliente)
                .Include(s => s.Empleado)
                .Include(s => s.Vehiculo)
                .Include(s => s.TipoServicio)
                .Include(s => s.Observaciones)
                .AsQueryable();

            // Aplicar filtros
            if (fechaInicio.HasValue)
            {
                servicios = servicios.Where(s => s.Fecha.Date >= fechaInicio.Value.Date);
            }

            if (fechaFin.HasValue)
            {
                servicios = servicios.Where(s => s.Fecha.Date <= fechaFin.Value.Date);
            }

            if (!string.IsNullOrEmpty(estado))
            {
                servicios = servicios.Where(s => s.Estado == estado);
            }

            ViewBag.Estados = new SelectList(new[] { "Pendiente", "En proceso", "Finalizado" });

            return View(await servicios.OrderByDescending(s => s.Fecha).ToListAsync());
        }

        // GET: Servicios/Create (Registrar Servicio - HU0201)
        public IActionResult Create()
        {
            CargarViewBags();
            return View();
        }

        // POST: Servicios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Servicio servicio)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    servicio.Fecha = DateTime.Now;
                    servicio.Estado = "Pendiente";

                    _context.Add(servicio);
                    await _context.SaveChangesAsync();

                    // Registrar en historial
                    var historial = new HistorialServicio
                    {
                        IdServicio = servicio.IdServicio,
                        Accion = "Servicio registrado",
                        Fecha = DateTime.Now,
                        UsuarioRegistro = "Administrador"
                    };
                    _context.HistorialServicios.Add(historial);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Servicio registrado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error: {ex.Message}");
                }
            }

            CargarViewBags();
            return View(servicio);
        }

        // GET: Servicios/AsignarTipo/5 (Asignar Tipo - HU0202)
        public async Task<IActionResult> AsignarTipo(int? id)
        {
            if (id == null) return NotFound();

            var servicio = await _context.Servicios
                .Include(s => s.Cliente)
                .Include(s => s.Vehiculo)
                .Include(s => s.TipoServicio)
                .FirstOrDefaultAsync(s => s.IdServicio == id);

            if (servicio == null) return NotFound();

            ViewBag.TiposServicio = new SelectList(_context.TiposServicio.ToList(), "IdTipoServicio", "Nombre");
            return View(servicio);
        }

        // POST: Servicios/AsignarTipo/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsignarTipo(int id, int idTipoServicio)
        {
            var servicio = await _context.Servicios.FindAsync(id);
            if (servicio == null) return NotFound();

            servicio.IdTipoServicio = idTipoServicio;
            _context.Update(servicio);
            await _context.SaveChangesAsync();

            // Registrar en historial
            var tipoServicio = await _context.TiposServicio.FindAsync(idTipoServicio);
            var historial = new HistorialServicio
            {
                IdServicio = servicio.IdServicio,
                Accion = $"Tipo de servicio asignado: {tipoServicio?.Nombre}",
                Fecha = DateTime.Now,
                UsuarioRegistro = "Administrador"
            };
            _context.HistorialServicios.Add(historial);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Tipo de servicio asignado exitosamente";
            return RedirectToAction(nameof(Index));
        }

        // GET: Servicios/AnadirObservacion/5 (Añadir Observación - HU0203)
        public async Task<IActionResult> AnadirObservacion(int? id)
        {
            if (id == null) return NotFound();

            var servicio = await _context.Servicios
                .Include(s => s.Cliente)
                .Include(s => s.Vehiculo)
                .Include(s => s.TipoServicio)
                .Include(s => s.Observaciones)
                .FirstOrDefaultAsync(s => s.IdServicio == id);

            if (servicio == null) return NotFound();

            ViewBag.Servicio = servicio;
            return View(new Observacion { IdServicio = servicio.IdServicio });
        }

        // POST: Servicios/AnadirObservacion
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnadirObservacion(Observacion observacion)
        {
            if (ModelState.IsValid)
            {
                observacion.FechaRegistro = DateTime.Now;
                observacion.UsuarioRegistro = "Empleado";

                _context.Observaciones.Add(observacion);
                await _context.SaveChangesAsync();

                // Registrar en historial
                var historial = new HistorialServicio
                {
                    IdServicio = observacion.IdServicio,
                    Accion = "Observación añadida",
                    Fecha = DateTime.Now,
                    UsuarioRegistro = observacion.UsuarioRegistro
                };
                _context.HistorialServicios.Add(historial);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Observación añadida exitosamente";
                return RedirectToAction(nameof(Details), new { id = observacion.IdServicio });
            }

            var servicio = await _context.Servicios.FindAsync(observacion.IdServicio);
            ViewBag.Servicio = servicio;
            return View(observacion);
        }

        // GET: Servicios/GuardarResultado/5 (Guardar Resultado - HU0204)
        public async Task<IActionResult> GuardarResultado(int? id)
        {
            if (id == null) return NotFound();

            var servicio = await _context.Servicios
                .Include(s => s.Cliente)
                .Include(s => s.Vehiculo)
                .Include(s => s.TipoServicio)
                .Include(s => s.Resultados)
                .FirstOrDefaultAsync(s => s.IdServicio == id);

            if (servicio == null) return NotFound();

            ViewBag.Servicio = servicio;
            return View(new Resultado { IdServicio = servicio.IdServicio });
        }

        // POST: Servicios/GuardarResultado
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarResultado(Resultado resultado)
        {
            if (ModelState.IsValid)
            {
                resultado.FechaRegistro = DateTime.Now;

                _context.Resultados.Add(resultado);

                // Actualizar estado del servicio a Finalizado
                var servicio = await _context.Servicios.FindAsync(resultado.IdServicio);
                if (servicio != null)
                {
                    servicio.Estado = "Finalizado";
                    _context.Update(servicio);
                }

                await _context.SaveChangesAsync();

                // Registrar en historial
                var historial = new HistorialServicio
                {
                    IdServicio = resultado.IdServicio,
                    Accion = "Resultado guardado - Servicio finalizado",
                    Fecha = DateTime.Now,
                    UsuarioRegistro = "Empleado"
                };
                _context.HistorialServicios.Add(historial);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Resultado guardado y servicio finalizado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            var servicioActual = await _context.Servicios.FindAsync(resultado.IdServicio);
            ViewBag.Servicio = servicioActual;
            return View(resultado);
        }

        // GET: Servicios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var servicio = await _context.Servicios
                .Include(s => s.Cliente)
                .Include(s => s.Empleado)
                .Include(s => s.Vehiculo)
                .Include(s => s.TipoServicio)
                .Include(s => s.Observaciones)
                .Include(s => s.Resultados)
                .FirstOrDefaultAsync(s => s.IdServicio == id);

            if (servicio == null) return NotFound();

            // Cargar historial relacionado
            var historial = await _context.HistorialServicios
                .Where(h => h.IdServicio == id)
                .OrderByDescending(h => h.Fecha)
                .ToListAsync();

            ViewBag.Historial = historial;

            return View(servicio);
        }

        // GET: Servicios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var servicio = await _context.Servicios.FindAsync(id);
            if (servicio == null) return NotFound();

            CargarViewBags();
            return View(servicio);
        }

        // POST: Servicios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Servicio servicio)
        {
            if (id != servicio.IdServicio) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(servicio);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Servicio actualizado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ServicioExists(servicio.IdServicio))
                        return NotFound();
                    else
                        throw;
                }
            }

            CargarViewBags();
            return View(servicio);
        }

        // GET: Servicios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var servicio = await _context.Servicios
                .Include(s => s.Cliente)
                .Include(s => s.Vehiculo)
                .Include(s => s.TipoServicio)
                .FirstOrDefaultAsync(s => s.IdServicio == id);

            if (servicio == null) return NotFound();

            return View(servicio);
        }

        // POST: Servicios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var servicio = await _context.Servicios.FindAsync(id);
            if (servicio != null)
            {
                _context.Servicios.Remove(servicio);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Servicio eliminado exitosamente";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ServicioExists(int id)
        {
            return _context.Servicios.Any(e => e.IdServicio == id);
        }

        private void CargarViewBags()
        {
            ViewBag.Clientes = new SelectList(_context.Clientes.ToList(), "IdCliente", "NombreCompleto");
            ViewBag.Empleados = new SelectList(_context.Empleados.ToList(), "CodigoEmpleado", "NombreEmpleado");
            ViewBag.Vehiculos = new SelectList(_context.Vehiculos.Include(v => v.Cliente).ToList(), "IdVehiculo", "Placa");
            ViewBag.TiposServicio = new SelectList(_context.TiposServicio.ToList(), "IdTipoServicio", "Nombre");
        }
    }
}