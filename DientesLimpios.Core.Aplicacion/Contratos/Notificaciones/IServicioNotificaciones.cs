using DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Comandos.EnviarRecordatorioCitas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.Contratos.Notificaciones
{
    public interface IServicioNotificaciones
    {
        Task EnviarConfirmacionCita(ConfirmacionCitaDTO cita);
        Task EnviarRecordatorioCita(RecordatorioCitaDTO cita);
    }
}
