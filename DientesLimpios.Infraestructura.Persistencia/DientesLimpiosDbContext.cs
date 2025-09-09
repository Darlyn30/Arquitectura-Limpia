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
        public DientesLimpiosDbContext(DbContextOptions<DientesLimpiosDbContext> options) : base(options)
        {
        }

        protected DientesLimpiosDbContext()
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configuraciones adicionales del modelo pueden ir aquí
            //con esto aplicamos las configuraciones de la otra clase
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DientesLimpiosDbContext).Assembly);
        }

        public DbSet<Consultorio> Consultorios { get; set; }
        //public DbSet<Dentista> Dentistas { get; set; }
        //public DbSet<Paciente> Pacientes { get; set; }
        //public DbSet<Cita> Citas { get; set; }
    }
}
