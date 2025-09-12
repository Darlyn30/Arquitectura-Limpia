using DientesLimpios.Core.Dominio.Comunes;
using DientesLimpios.Core.Dominio.Enums;
using DientesLimpios.Core.Dominio.Excepciones;
using DientesLimpios.Core.Dominio.ObjetosDeValor;

namespace DientesLimpios.Core.Dominio.Entidades
{
    public class Cita : EntidadAuditable
    {
        public Guid Id { get; private set; }
        public Guid PacienteId { get; private set; }
        public Paciente? Paciente { get; private set; }
        public Guid DentistaId { get; private set; }
        public Dentista? Dentista { get; private set; }
        public Guid ConsultorioId { get; private set; }
        public Consultorio? Consultorio { get; private set; }
        public EstadoCita Estado { get; private set; }
        public IntervaloDeTiempo IntervaloDeTiempo { get; private set; }

        private Cita()
        {
        }
        public Cita(Guid pacienteId, Guid dentistaId, Guid consultorioId, IntervaloDeTiempo intervaloDeTiempo)
        {

            if(intervaloDeTiempo.Inicio < DateTime.UtcNow)
                throw new ExcepcionDeReglaDeNegocio("La fecha de inicio no puede ser anterior a la fecha actual");

            PacienteId = pacienteId;
            DentistaId = dentistaId;
            ConsultorioId = consultorioId;
            IntervaloDeTiempo = intervaloDeTiempo;
            Estado = EstadoCita.Programada;
            Id = Guid.NewGuid();

        }

        public void Cancelar()
        {
            if(Estado != EstadoCita.Programada)
                throw new ExcepcionDeReglaDeNegocio("Solo se pueden cancelar Citas programadas.");

            Estado = EstadoCita.Cancelada;
        }

        public void Completar()
        {
            if (Estado != EstadoCita.Programada)
                throw new ExcepcionDeReglaDeNegocio("Solo se pueden completar Citas programadas.");

            Estado = EstadoCita.Completada;
        }
    }
}
