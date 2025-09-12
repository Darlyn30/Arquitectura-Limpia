using DientesLimpios.Core.Dominio.Comunes;
using DientesLimpios.Core.Dominio.Excepciones;
using DientesLimpios.Core.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Dominio.Entidades
{
    public class Paciente : EntidadAuditable
    {
        public Guid Id { get; private set; }
        public string? Nombre { get; private set; }
        public Email Email { get; private set; }

        private Paciente()
        {
        }
        public Paciente(string nombrePaciente, Email emailPaciente)
        {
            AplicarReglasDeNegocioNombre(nombrePaciente);
            AplicarReglasDeNegocioEmail(emailPaciente);

            Id = Guid.NewGuid();
            Nombre = nombrePaciente;
            Email = emailPaciente;
        }

        public void ActualizarNombre(string nombrePaciente)
        {
            AplicarReglasDeNegocioNombre(nombrePaciente);
            Nombre = nombrePaciente;
        }

        private void AplicarReglasDeNegocioNombre(string nombrePaciente)
        {
            if (string.IsNullOrWhiteSpace(nombrePaciente))
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(nombrePaciente)} es obligatorio.");
        }

        public void ActualizarEmail(Email emailPaciente)
        {
            AplicarReglasDeNegocioEmail(emailPaciente);
            Email = emailPaciente;
        }
        private void AplicarReglasDeNegocioEmail(Email emailPaciente)
        {
            if (emailPaciente is null)
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(emailPaciente)} es obligatorio.");

        }
    }
}
