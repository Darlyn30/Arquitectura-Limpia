using DientesLimpios.Core.Aplicacion.Contratos.Notificaciones;
using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using DientesLimpios.Core.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Comandos.CrearCita
{
    public class CasoDeUsoCrearCita : IRequestHandler<ComandoCrearCita, Guid>
    {
        private readonly IRepositorioCitas oRepositorioCitas;
        private readonly IUnidadDeTrabajo oUnidadDeTrabajo;
        private readonly IServicioNotificaciones oServicioNotificaciones;

        public CasoDeUsoCrearCita(IRepositorioCitas oRepositorioCitas, IUnidadDeTrabajo oUnidadDeTrabajo,
            IServicioNotificaciones oServicioNotificaciones)
        {
            this.oRepositorioCitas = oRepositorioCitas;
            this.oUnidadDeTrabajo = oUnidadDeTrabajo;
            this.oServicioNotificaciones = oServicioNotificaciones;
        }

        public async Task<Guid> Handle(ComandoCrearCita request)
        {
            var citaSeSolapa = await oRepositorioCitas
                .ExisteCitaSolapada(request.DentistaId, request.FechaInicio, request.FechaFin);

            if (citaSeSolapa)
                throw new ExcepcionDeValidacion("El dentista ya tiene una cita en ese horario");

            var intervaloDeTiempo = new IntervaloDeTiempo(request.FechaInicio, request.FechaFin);
            var cita = new Dominio.Entidades.Cita(request.PacienteId, request.DentistaId, request.ConsultorioId, intervaloDeTiempo);

            Guid? id = null;

            try
            {
                var respuesta = await oRepositorioCitas.Crear(cita);
                await oUnidadDeTrabajo.Persistir();
                id = respuesta.Id;
            }
            catch (Exception)
            {
                await oUnidadDeTrabajo.DescartarCambios();
                throw;
            }

            var citaDB = await oRepositorioCitas.ObtenerPorId(id.Value);
            var notificacionesDTO = citaDB!.ADto();
            await oServicioNotificaciones.EnviarConfirmacionCita(notificacionesDTO);
            return id.Value;
        }
    }
}
