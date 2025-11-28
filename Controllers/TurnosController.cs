using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AutoClean.Data;
using AutoClean.Core.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AutoClean.Controllers
{
    public class TurnosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TurnosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Turnos (Consultar Lista - HU0103)
        public async Task<IActionResult> Index(string estado, DateTime? fecha)
        {
            var turnos = _context.Turnos
                .Include(t => t.Cliente)
                .Include(t => t.Empleado)
                .Include(t => t.Vehiculo)
                .Include(t => t.Servicio)
                    .ThenInclude(s => s.TipoServicio)
                .AsQueryable();

            // Filtros
            if (!string.IsNullOrEmpty(estado))
            {
                turnos = turnos.Where(t => t.EstadoTurno == estado);
            }

            if (fecha.HasValue)
            {
                turnos = turnos.Where(t => t.FechaTurno.Date == fecha.Value.Date);
            }

            ViewBag.Estados = new SelectList(new[] { "Pendiente", "En proceso", "Finalizado", "Cancelado" });

            return View(await turnos.OrderBy(t => t.FechaTurno).ThenBy(t => t.HoraTurno).ToListAsync());
        }

        // GET: Turnos/Create (Registrar Turno - HU0101)
        public IActionResult Create()
        {
            ViewBag.Clientes = new SelectList(_context.Clientes.ToList(), "IdCliente", "NombreCompleto");
            ViewBag.Servicios = new SelectList(_context.TiposServicio.ToList(), "IdTipoServicio", "Nombre");
            ViewBag.Empleados = new SelectList(_context.Empleados.Where(e => e.Disponibilidad == "Disponible").ToList(), "CodigoEmpleado", "NombreEmpleado");
            return View();
        }

        // POST: Turnos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Turno turno, int clienteId, string placaVehiculo)
        {
            try
            {
                // Validar cliente existe
                var cliente = await _context.Clientes.FindAsync(clienteId);
                if (cliente == null)
                {
                    ModelState.AddModelError("", "Cliente no encontrado");
                    CargarViewBags();
                    return View(turno);
                }

                // Buscar o crear vehículo
                var vehiculo = await _context.Vehiculos.FirstOrDefaultAsync(v => v.Placa == placaVehiculo);
                if (vehiculo == null)
                {
                    ModelState.AddModelError("", "Debe registrar el vehículo primero");
                    CargarViewBags();
                    return View(turno);
                }

                turno.CodigoCliente = clienteId;
                turno.IdVehiculo = vehiculo.IdVehiculo;

                // Validar turno duplicado
                var turnoExistente = await _context.Turnos
                    .AnyAsync(t => t.FechaTurno.Date == turno.FechaTurno.Date
                                && t.HoraTurno == turno.HoraTurno
                                && t.IdVehiculo == turno.IdVehiculo
                                && t.EstadoTurno != "Cancelado");

                if (turnoExistente)
                {
                    ModelState.AddModelError("", "Ya existe un turno para este vehículo en la fecha y hora seleccionadas");
                    CargarViewBags();
                    return View(turno);
                }

                // Validar empleado disponible si está asignado
                if (turno.CodigoEmpleado.HasValue)
                {
                    var empleadoOcupado = await _context.Turnos
                        .AnyAsync(t => t.CodigoEmpleado == turno.CodigoEmpleado
                                    && t.FechaTurno.Date == turno.FechaTurno.Date
                                    && t.HoraTurno == turno.HoraTurno
                                    && t.EstadoTurno != "Cancelado"
                                    && t.EstadoTurno != "Finalizado");

                    if (empleadoOcupado)
                    {
                        ModelState.AddModelError("", "El empleado ya está asignado a otro turno en ese horario");
                        CargarViewBags();
                        return View(turno);
                    }
                }

                turno.EstadoTurno = "Pendiente";
                turno.FechaRegistro = DateTime.Now;

                _context.Add(turno);
                await _context.SaveChangesAsync();

                // Registrar en historial
                var historial = new HistorialServicio
                {
                    CodigoTurno = turno.CodigoTurno,
                    Accion = "Turno registrado",
                    Fecha = DateTime.Now,
                    UsuarioRegistro = "Administrador"
                };
                _context.HistorialServicios.Add(historial);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Turno registrado exitosamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al registrar el turno: {ex.Message}");
                CargarViewBags();
                return View(turno);
            }
        }

        // GET: Turnos/AsignarEmpleado/5 (Asignar Empleado - HU0102)
        public async Task<IActionResult> AsignarEmpleado(int? id)
        {
            if (id == null) return NotFound();

            var turno = await _context.Turnos
                .Include(t => t.Cliente)
                .Include(t => t.Vehiculo)
                .Include(t => t.Servicio)
                .FirstOrDefaultAsync(t => t.CodigoTurno == id);

            if (turno == null) return NotFound();

            ViewBag.Empleados = new SelectList(
                _context.Empleados.Where(e => e.Disponibilidad == "Disponible").ToList(),
                "CodigoEmpleado",
                "NombreEmpleado"
            );

            return View(turno);
        }

        // POST: Turnos/AsignarEmpleado/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsignarEmpleado(int id, int codigoEmpleado)
        {
            var turno = await _context.Turnos.FindAsync(id);
            if (turno == null) return NotFound();

            // Validar empleado disponible
            var empleadoOcupado = await _context.Turnos
                .AnyAsync(t => t.CodigoEmpleado == codigoEmpleado
                            && t.FechaTurno.Date == turno.FechaTurno.Date
                            && t.HoraTurno == turno.HoraTurno
                            && t.EstadoTurno != "Cancelado"
                            && t.EstadoTurno != "Finalizado"
                            && t.CodigoTurno != id);

            if (empleadoOcupado)
            {
                TempData["Error"] = "El empleado ya está asignado a otro turno en ese horario";
                return RedirectToAction(nameof(AsignarEmpleado), new { id });
            }

            turno.CodigoEmpleado = codigoEmpleado;
            turno.EstadoTurno = "En proceso";

            _context.Update(turno);
            await _context.SaveChangesAsync();

            // Registrar en historial
            var historial = new HistorialServicio
            {
                CodigoTurno = turno.CodigoTurno,
                Accion = $"Empleado asignado (ID: {codigoEmpleado})",
                Fecha = DateTime.Now,
                UsuarioRegistro = "Administrador"
            };
            _context.HistorialServicios.Add(historial);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Empleado asignado exitosamente";
            return RedirectToAction(nameof(Index));
        }

        // GET: Turnos/ActualizarEstado/5 (Actualizar Estado - HU0104)
        public async Task<IActionResult> ActualizarEstado(int? id)
        {
            if (id == null) return NotFound();

            var turno = await _context.Turnos
                .Include(t => t.Cliente)
                .Include(t => t.Vehiculo)
                .Include(t => t.Empleado)
                .Include(t => t.Servicio)
                .FirstOrDefaultAsync(t => t.CodigoTurno == id);

            if (turno == null) return NotFound();

            ViewBag.Estados = new SelectList(new[] { "Pendiente", "En proceso", "Finalizado", "Cancelado" });
            return View(turno);
        }

        // POST: Turnos/ActualizarEstado/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarEstado(int id, string nuevoEstado)
        {
            var turno = await _context.Turnos.FindAsync(id);
            if (turno == null) return NotFound();

            var estadoAnterior = turno.EstadoTurno;
            turno.EstadoTurno = nuevoEstado;

            _context.Update(turno);
            await _context.SaveChangesAsync();

            // Registrar en historial
            var historial = new HistorialServicio
            {
                CodigoTurno = turno.CodigoTurno,
                Accion = $"Estado cambiado de '{estadoAnterior}' a '{nuevoEstado}'",
                Fecha = DateTime.Now,
                UsuarioRegistro = "Administrador"
            };
            _context.HistorialServicios.Add(historial);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Estado actualizado exitosamente";
            return RedirectToAction(nameof(Index));
        }

        // POST: Turnos/Cancelar/5 (Cancelar Turno - HU0105)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            var turno = await _context.Turnos.FindAsync(id);
            if (turno == null) return NotFound();

            if (turno.EstadoTurno == "Finalizado")
            {
                TempData["Error"] = "No se puede cancelar un turno ya finalizado";
                return RedirectToAction(nameof(Index));
            }

            turno.EstadoTurno = "Cancelado";

            // Liberar empleado si estaba asignado
            if (turno.CodigoEmpleado.HasValue)
            {
                turno.CodigoEmpleado = null;
            }

            _context.Update(turno);
            await _context.SaveChangesAsync();

            // Registrar en historial
            var historial = new HistorialServicio
            {
                CodigoTurno = turno.CodigoTurno,
                Accion = "Turno cancelado",
                Fecha = DateTime.Now,
                UsuarioRegistro = "Administrador"
            };
            _context.HistorialServicios.Add(historial);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Turno cancelado exitosamente";
            return RedirectToAction(nameof(Index));
        }

        // GET: Turnos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var turno = await _context.Turnos
                .Include(t => t.Cliente)
                .Include(t => t.Empleado)
                .Include(t => t.Vehiculo)
                .Include(t => t.Servicio)
                    .ThenInclude(s => s.TipoServicio)
                .Include(t => t.HistorialServicios)
                .FirstOrDefaultAsync(t => t.CodigoTurno == id);

            if (turno == null) return NotFound();

            return View(turno);
        }

        private void CargarViewBags()
        {
            ViewBag.Clientes = new SelectList(_context.Clientes.ToList(), "IdCliente", "NombreCompleto");
            ViewBag.Servicios = new SelectList(_context.TiposServicio.ToList(), "IdTipoServicio", "Nombre");
            ViewBag.Empleados = new SelectList(_context.Empleados.Where(e => e.Disponibilidad == "Disponible").ToList(), "CodigoEmpleado", "NombreEmpleado");
        }
    }
}