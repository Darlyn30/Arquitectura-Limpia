using DientesLimpios.Core.Aplicacion.Contratos.Notificaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Comandos.CrearCita
{
    public static class MapeadorExtensions
    {
        public static ConfirmacionCitaDTO ADto(this Dominio.Entidades.Cita cita)
        {
            var dto = new ConfirmacionCitaDTO
            {
                Id = cita.Id,
                Fecha = cita.IntervaloDeTiempo.Inicio,
                Paciente = cita.Paciente.Nombre,
                Paciente_Email = cita.Paciente.Email.Valor,
                Consultorio = cita.Consultorio.Nombre,
                Dentista = cita.Dentista.Nombre
            };

            return dto;


        }
    }
}
