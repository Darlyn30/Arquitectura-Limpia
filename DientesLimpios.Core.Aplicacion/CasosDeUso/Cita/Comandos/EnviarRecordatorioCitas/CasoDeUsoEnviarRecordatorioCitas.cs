using DientesLimpios.Core.Aplicacion.Contratos.Notificaciones;
using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios.Modelos;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using DientesLimpios.Core.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Comandos.EnviarRecordatorioCitas
{
    public class CasoDeUsoEnviarRecordatorioCitas : IRequestHandler<ComandoEnviarRecordatorioCitas>
    {
        private readonly IRepositorioCitas oRepositorioCitas;
        private readonly IServicioNotificaciones oServicioNotificaciones;

        public CasoDeUsoEnviarRecordatorioCitas(IRepositorioCitas oRepositorioCitas, IServicioNotificaciones oServicioNotificaciones)
        {
            this.oRepositorioCitas = oRepositorioCitas;
            this.oServicioNotificaciones = oServicioNotificaciones;
        }

        public async Task Handle(ComandoEnviarRecordatorioCitas request)
        {
            var mañana = DateTime.UtcNow.Date.AddDays(1);
            var fechaInicio = mañana;
            var fechaFin = mañana.AddDays(1);
            var filtro = new FiltroCitasDTO
            {
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                EstadoCita = EstadoCita.Programada
            };

            var citas = await oRepositorioCitas.ObtenerFiltrado(filtro);
            foreach(var cita in citas)
            {
                var citaDTO = cita.ADto();
                await oServicioNotificaciones.EnviarRecordatorioCita(citaDTO);
            }
        }
    }
}
