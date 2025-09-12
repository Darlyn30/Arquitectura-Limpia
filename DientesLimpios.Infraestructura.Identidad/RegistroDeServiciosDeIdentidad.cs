using DientesLimpios.Core.Aplicacion.Contratos.Identidad;
using DientesLimpios.Infraestructura.Identidad.Modelos;
using DientesLimpios.Infraestructura.Identidad.Servicios;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Infraestructura.Identidad
{
    public static class RegistroDeServiciosDeIdentidad
    {
        public static void AgregarServiciosDeIdentidad(this IServiceCollection services)
        {
            services.AddAuthentication(IdentityConstants.BearerScheme).AddBearerToken(IdentityConstants.BearerScheme);

            services.AddAuthorization(opciones =>
            {
                opciones.AddPolicy("esadmin", politica => politica.RequireClaim("esadmin"));
            });

            services.AddDbContext<DientesLimpiosIdentityDbContext>(options => 
            options.UseSqlServer("name=DientesLimpiosConnectionString"));

            services.AddIdentityCore<Usuario>()
                .AddEntityFrameworkStores<DientesLimpiosIdentityDbContext>()
                .AddApiEndpoints();

            services.AddTransient<IServicioUsuarios, ServicioUsuario>();
            services.AddHttpContextAccessor();
        }
    }
}
