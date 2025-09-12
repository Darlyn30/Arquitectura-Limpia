using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Comandos.ActualizarConsultorio
{
    public class CasoDeUsoActualizarConsultorio : IRequestHandler<ComandoActualizarConsultorio>
    {
        private readonly IRepositorioConsultorios oRepositorioConsultorios;
        private readonly IUnidadDeTrabajo oUnidadDeTrabajo;

        public CasoDeUsoActualizarConsultorio(IRepositorioConsultorios oRepositorioConsultorios, IUnidadDeTrabajo oUnidadDeTrabajo)
        {
            this.oRepositorioConsultorios = oRepositorioConsultorios;
            this.oUnidadDeTrabajo = oUnidadDeTrabajo;
        }

        public async Task Handle(ComandoActualizarConsultorio request)
        {
            var consultorio = await oRepositorioConsultorios.ObtenerPorId(request.Id);

            if (consultorio is null)
                throw new ExcepcionNoEncontrada();

            consultorio.ActualizarNombre(request.Nombre);

            try
            {
                await oRepositorioConsultorios.Editar(consultorio);
                await oUnidadDeTrabajo.Persistir();
            }
            catch (Exception ex)
            {
                await oUnidadDeTrabajo.DescartarCambios();
                throw;
            }
        }
    }
}
