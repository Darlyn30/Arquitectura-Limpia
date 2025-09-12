using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Comandos.CompletarCita
{
    public class CasoDeUsoCompletarCita : IRequestHandler<ComandoCompletarCita>
    {
        private readonly IRepositorioCitas oRepositorioCitas;
        private readonly IUnidadDeTrabajo oUnidadDeTrabajo;

        public CasoDeUsoCompletarCita(IRepositorioCitas oRepositorioCitas, IUnidadDeTrabajo oUnidadDeTrabajo)
        {
            this.oRepositorioCitas = oRepositorioCitas;
            this.oUnidadDeTrabajo = oUnidadDeTrabajo;
        }

        async Task IRequestHandler<ComandoCompletarCita>.Handle(ComandoCompletarCita request)
        {
            var cita = await oRepositorioCitas.ObtenerPorId(request.Id);

            if (cita is null)
                throw new ExcepcionNoEncontrada();

            cita.Completar();

            try
            {
                await oRepositorioCitas.Editar(cita);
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
