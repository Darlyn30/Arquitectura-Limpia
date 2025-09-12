using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Comandos.BorrarConsultorio
{
    public class CasoDeUsoBorrarConsultorio : IRequestHandler<ComandoBorrarConsultorio>
    {
        private readonly IRepositorioConsultorios oRepositorioConsultorios;
        private readonly IUnidadDeTrabajo oUnidadDeTrabajo;

        public CasoDeUsoBorrarConsultorio(IRepositorioConsultorios oRepositorioConsultorios, IUnidadDeTrabajo oUnidadDeTrabajo)
        {
            this.oRepositorioConsultorios = oRepositorioConsultorios;
            this.oUnidadDeTrabajo = oUnidadDeTrabajo;
        }
        public async Task Handle(ComandoBorrarConsultorio request)
        {
            var consultorio = await oRepositorioConsultorios.ObtenerPorId(request.Id);

            if (consultorio is null)
                throw new ExcepcionNoEncontrada();

            try
            {
                await oRepositorioConsultorios.Eliminar(consultorio);
                await oUnidadDeTrabajo.Persistir();
            }
            catch (Exception)
            {
                await oUnidadDeTrabajo.DescartarCambios();
                throw;
            }
        }
    }
}
