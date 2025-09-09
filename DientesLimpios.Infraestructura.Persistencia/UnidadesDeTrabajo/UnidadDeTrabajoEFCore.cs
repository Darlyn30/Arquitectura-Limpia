using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Infraestructura.Persistencia.UnidadesDeTrabajo
{
    public class UnidadDeTrabajoEFCore : IUnidadDeTrabajo
    {
        private readonly DientesLimpiosDbContext context;

        public UnidadDeTrabajoEFCore(DientesLimpiosDbContext context)
        {
            this.context = context;
        }
        public Task DescartarCambios()
        {
            return Task.CompletedTask;
        }

        public async Task Persistir()
        {
            await context.SaveChangesAsync();
        }
    }
}
