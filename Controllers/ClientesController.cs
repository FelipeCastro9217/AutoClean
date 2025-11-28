using AutoClean.Core.Models;
using AutoClean.Data;
using AutoClean.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoClean.Controllers
{
    public class ClientesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Clientes
        public async Task<IActionResult> Index()
        {
            var clientes = await _context.Clientes
                .Include(c => c.Clasificacion)
                .ToListAsync();
            return View(clientes);
        }

        // GET: Clientes/Create (Registrar Cliente - HU0301)
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Validar cliente duplicado por email
                    var existe = await _context.Clientes
                        .AnyAsync(c => c.Email == cliente.Email);

                    if (existe)
                    {
                        ModelState.AddModelError("Email", "Ya existe un cliente con este email");
                        return View(cliente);
                    }

                    cliente.FechaRegistro = DateTime.Now;
                    _context.Add(cliente);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Cliente registrado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error: {ex.Message}");
                }
            }
            return View(cliente);
        }

        // GET: Clientes/Edit/5 (Actualizar Datos - HU0304)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Cliente cliente)
        {
            if (id != cliente.IdCliente) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cliente);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Datos actualizados exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(cliente.IdCliente))
                        return NotFound();
                    else
                        throw;
                }
            }
            return View(cliente);
        }

        // GET: Clientes/Historial/5 (Consultar Historial - HU0302)
        public async Task<IActionResult> Historial(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes
                .Include(c => c.Turnos)
                    .ThenInclude(t => t.Servicio)
                .Include(c => c.Vehiculos)
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // GET: Clientes/EnviarAviso/5 (Enviar Aviso - HU0303)
        public async Task<IActionResult> EnviarAviso(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            ViewBag.Cliente = cliente;
            return View(new NotificacionCliente { IdCliente = cliente.IdCliente });
        }

        // POST: Clientes/EnviarAviso
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnviarAviso(NotificacionCliente notificacion)
        {
            if (ModelState.IsValid)
            {
                notificacion.FechaEnvio = DateTime.Now;
                notificacion.Estado = "Enviada";

                _context.NotificacionesClientes.Add(notificacion);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Aviso enviado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            var cliente = await _context.Clientes.FindAsync(notificacion.IdCliente);
            ViewBag.Cliente = cliente;
            return View(notificacion);
        }

        // GET: Clientes/Clasificar/5 (Clasificar Cliente - HU0305)
        public async Task<IActionResult> Clasificar(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes
                .Include(c => c.Clasificacion)
                .Include(c => c.Turnos)
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null) return NotFound();

            // Calcular clasificación sugerida
            var cantidadServicios = cliente.Turnos.Count;
            string sugerencia = cantidadServicios switch
            {
                0 => "Nuevo",
                >= 10 => "VIP",
                >= 5 => "Frecuente",
                _ => "Esporádico"
            };

            ViewBag.Cliente = cliente;
            ViewBag.Sugerencia = sugerencia;
            ViewBag.CantidadServicios = cantidadServicios;

            var clasificacion = cliente.Clasificacion ?? new ClasificacionCliente
            {
                IdCliente = cliente.IdCliente,
                Categoria = sugerencia
            };

            return View(clasificacion);
        }

        // POST: Clientes/Clasificar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clasificar(ClasificacionCliente clasificacion)
        {
            if (ModelState.IsValid)
            {
                clasificacion.FechaAsignacion = DateTime.Now;

                var existente = await _context.ClasificacionesClientes
                    .FirstOrDefaultAsync(c => c.IdCliente == clasificacion.IdCliente);

                if (existente != null)
                {
                    existente.Categoria = clasificacion.Categoria;
                    existente.Motivo = clasificacion.Motivo;
                    existente.FechaAsignacion = DateTime.Now;
                    _context.Update(existente);
                }
                else
                {
                    _context.ClasificacionesClientes.Add(clasificacion);
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Cliente clasificado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            var cliente = await _context.Clientes.FindAsync(clasificacion.IdCliente);
            ViewBag.Cliente = cliente;
            return View(clasificacion);
        }

        // GET: Clientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes
                .Include(c => c.Clasificacion)
                .Include(c => c.Vehiculos)
                .Include(c => c.Turnos)
                .Include(c => c.Notificaciones)
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // GET: Clientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cliente eliminado exitosamente";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.IdCliente == id);
        }
    }
}