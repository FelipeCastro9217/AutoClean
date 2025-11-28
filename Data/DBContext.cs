using AutoClean.Core.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace AutoClean.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets - Todas las entidades del sistema
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Vehiculo> Vehiculos { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Turno> Turnos { get; set; }
        public DbSet<TipoServicio> TiposServicio { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<Observacion> Observaciones { get; set; }
        public DbSet<Resultado> Resultados { get; set; }
        public DbSet<HistorialServicio> HistorialServicios { get; set; }
        public DbSet<NotificacionCliente> NotificacionesClientes { get; set; }
        public DbSet<ClasificacionCliente> ClasificacionesClientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de relaciones y restricciones

            // Cliente 1..* Vehiculos
            modelBuilder.Entity<Vehiculo>()
                .HasOne(v => v.Cliente)
                .WithMany(c => c.Vehiculos)
                .HasForeignKey(v => v.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            // Cliente 1..* Turnos
            modelBuilder.Entity<Turno>()
                .HasOne(t => t.Cliente)
                .WithMany(c => c.Turnos)
                .HasForeignKey(t => t.CodigoCliente)
                .OnDelete(DeleteBehavior.Restrict);

            // Cliente 1..* Notificaciones
            modelBuilder.Entity<NotificacionCliente>()
                .HasOne(n => n.Cliente)
                .WithMany(c => c.Notificaciones)
                .HasForeignKey(n => n.IdCliente)
                .OnDelete(DeleteBehavior.Cascade);

            // Cliente 1..1 Clasificacion
            modelBuilder.Entity<ClasificacionCliente>()
                .HasOne(cl => cl.Cliente)
                .WithOne(c => c.Clasificacion)
                .HasForeignKey<ClasificacionCliente>(cl => cl.IdCliente)
                .OnDelete(DeleteBehavior.Cascade);

            // Empleado 1..* Turnos
            modelBuilder.Entity<Turno>()
                .HasOne(t => t.Empleado)
                .WithMany(e => e.TurnosAsignados)
                .HasForeignKey(t => t.CodigoEmpleado)
                .OnDelete(DeleteBehavior.SetNull);

            // Turno 1..1 Vehiculo
            modelBuilder.Entity<Turno>()
                .HasOne(t => t.Vehiculo)
                .WithMany(v => v.Turnos)
                .HasForeignKey(t => t.IdVehiculo)
                .OnDelete(DeleteBehavior.Restrict);

            // Turno 1..1 Servicio (referencia a tipo de servicio solicitado)
            modelBuilder.Entity<Turno>()
                .HasOne(t => t.Servicio)
                .WithMany()
                .HasForeignKey(t => t.CodigoServicio)
                .OnDelete(DeleteBehavior.Restrict);

            // TipoServicio 1..* Servicios
            modelBuilder.Entity<Servicio>()
                .HasOne(s => s.TipoServicio)
                .WithMany(ts => ts.Servicios)
                .HasForeignKey(s => s.IdTipoServicio)
                .OnDelete(DeleteBehavior.Restrict);

            // Servicio 1..* Observaciones
            modelBuilder.Entity<Observacion>()
                .HasOne(o => o.Servicio)
                .WithMany(s => s.Observaciones)
                .HasForeignKey(o => o.IdServicio)
                .OnDelete(DeleteBehavior.Cascade);

            // Servicio 1..* Resultados
            modelBuilder.Entity<Resultado>()
                .HasOne(r => r.Servicio)
                .WithMany(s => s.Resultados)
                .HasForeignKey(r => r.IdServicio)
                .OnDelete(DeleteBehavior.Cascade);

            // Servicio/Turno 1..* HistorialServicio
            modelBuilder.Entity<HistorialServicio>()
                .HasOne(h => h.Servicio)
                .WithMany()
                .HasForeignKey(h => h.IdServicio)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<HistorialServicio>()
                .HasOne(h => h.Turno)
                .WithMany(t => t.HistorialServicios)
                .HasForeignKey(h => h.CodigoTurno)
                .OnDelete(DeleteBehavior.SetNull);

            // Índices para mejorar búsquedas
            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Telefono);

            modelBuilder.Entity<Vehiculo>()
                .HasIndex(v => v.Placa)
                .IsUnique();

            modelBuilder.Entity<Turno>()
                .HasIndex(t => new { t.FechaTurno, t.HoraTurno });

            modelBuilder.Entity<Turno>()
                .HasIndex(t => t.EstadoTurno);
        }
    }
}
