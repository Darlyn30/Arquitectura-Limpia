using DientesLimpios.Core.Aplicacion.Contratos.Identidad;
using DientesLimpios.Core.Dominio.Comunes;
using DientesLimpios.Core.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Infraestructura.Persistencia
{
    public class DientesLimpiosDbContext : DbContext
    {
        private readonly IServicioUsuarios? oServicioUsuarios;

        public DientesLimpiosDbContext(DbContextOptions<DientesLimpiosDbContext> options, IServicioUsuarios oServicioUsuarios) : base(options)
        {
            this.oServicioUsuarios = oServicioUsuarios;
        }

        protected DientesLimpiosDbContext()
        {
        }


        //cada vez que se ingrese un registro se van a registrar en las tablas que hereden de EntidadAuditable
        // se guarda si se agrega un registro y se guarda si se modifica un registro
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            if (oServicioUsuarios is not null)
            {
                foreach(var entry in ChangeTracker.Entries<EntidadAuditable>())
                {
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            entry.Entity.FechaCreacion = DateTime.UtcNow;
                            entry.Entity.CreadoPor = oServicioUsuarios.ObtenerUsuarioId();
                            break;
                        case EntityState.Modified:
                            entry.Entity.UltimaFechaModificacion = DateTime.UtcNow;
                            entry.Entity.UltimaModificacionPor = oServicioUsuarios.ObtenerUsuarioId();
                            break;
                    }
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configuraciones adicionales del modelo pueden ir aquí
            //con esto aplicamos las configuraciones de la otra clase
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DientesLimpiosDbContext).Assembly);
        }

        public DbSet<Consultorio> Consultorios { get; set; }
        public DbSet<Dentista> Dentistas { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Cita> Citas { get; set; }
    }
}
