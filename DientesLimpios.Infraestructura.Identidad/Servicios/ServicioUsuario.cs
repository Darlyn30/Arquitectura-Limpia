using DientesLimpios.Core.Aplicacion.Contratos.Identidad;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Infraestructura.Identidad.Servicios
{
    public class ServicioUsuario : IServicioUsuarios
    {
        private readonly IHttpContextAccessor httpContextAccessor;

        public ServicioUsuario(IHttpContextAccessor httpContextAccessor)
        {
            this.httpContextAccessor = httpContextAccessor;
        }

        public string ObtenerUsuarioId()
        {
            return httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }
    }
}
