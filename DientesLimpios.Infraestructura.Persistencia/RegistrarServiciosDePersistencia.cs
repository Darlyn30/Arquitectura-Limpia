
using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Infraestructura.Persistencia.Repositorios;
using DientesLimpios.Infraestructura.Persistencia.UnidadesDeTrabajo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Infraestructura.Persistencia
{
    public static class RegistrarServiciosDePersistencia
    {
        public static IServiceCollection AgregarServiciosDePersistencia(this IServiceCollection services)
        {
            // Aquí puedes registrar tus servicios de persistencia, por ejemplo:
            // services.AddTransient<IMiRepositorio, MiRepositorio>();
            services.AddScoped<IRepositorioConsultorios, RepositorioConsultorios>();
            services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajoEFCore>();
            services.AddScoped<IRepositorioPacientes, RepositorioPacientes>();
            services.AddScoped<IRepositorioDentistas, RepositorioDentista>();
            services.AddScoped<IRepositorioCitas, RepositorioCitas>();

            services.AddDbContext<DientesLimpiosDbContext>(options =>
                options.UseSqlServer("name=DientesLimpiosConnectionString"));

            return services;
        }
    }
}
