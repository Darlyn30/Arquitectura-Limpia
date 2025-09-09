using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Comandos.CrearConsultorio;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Consultas.ObtenerDetalleConsultorio;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Consultas.ObtenerDetalleConsultorio.DTO;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion
{
    public static class RegistroDeServiciosDeAplicacion
    {
        public static IServiceCollection AgregarServiciosDeAplicacion(this IServiceCollection services)
        {
            // Aquí puedes registrar tus servicios de aplicación, por ejemplo:
            // services.AddTransient<IMiServicio, MiServicio>();
            services.AddTransient<IMediator, MediadorSimple>();
            services.AddScoped<IRequestHandler<ComandoCrearConsultorio, Guid>, CasoDeUsoCrearConsultorio>();
            services.AddScoped<IRequestHandler<ConsultaObtenerDetalleConsultorio, ConsultorioDetalleDTO>, CasoDeUsoObtenerDetalleConsultorio>();

            return services;
        }
    }
}
