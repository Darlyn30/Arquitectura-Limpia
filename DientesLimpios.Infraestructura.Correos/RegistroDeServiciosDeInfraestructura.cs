using DientesLimpios.Core.Aplicacion.Contratos.Notificaciones;
using DientesLimpios.Infraestructura.Correos.Notificaciones;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Infraestructura.Correos
{
    public static class RegistroDeServiciosDeInfraestructura
    {
        public static IServiceCollection AgregarServiciosDeCorreos(this IServiceCollection services)
        {
            services.AddScoped<IServicioNotificaciones, ServicioCorreos>();
            return services;
        }
    }
}
