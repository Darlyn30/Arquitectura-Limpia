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
    public class Dentista : EntidadAuditable
    {
        public Guid Id { get; private set; }
        public string? Nombre { get; private set; }
        public Email Email { get; private set; }

        private Dentista()
        {
        }
        public Dentista(string nombreDentista, Email emailDentista)
        {
            AplicarReglasDeNegocioNombre(nombreDentista);
            AplicarReglasDeNegocioEmail(emailDentista);

            Id = Guid.NewGuid();
            Nombre = nombreDentista;
            Email = emailDentista;
        }

        public void ActualizarNombre(string nombreDentista)
        {
            AplicarReglasDeNegocioNombre(nombreDentista);
            Nombre = nombreDentista;
        }

        private void AplicarReglasDeNegocioNombre(string nombrePaciente)
        {
            if (string.IsNullOrWhiteSpace(nombrePaciente))
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(nombrePaciente)} es obligatorio.");
        }

        public void ActualizarEmail(Email emailDentista)
        {
            AplicarReglasDeNegocioEmail(emailDentista);
            Email = emailDentista;
        }
        private void AplicarReglasDeNegocioEmail(Email emailDentista)
        {
            if (emailDentista is null)
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(emailDentista)} es obligatorio.");

        }
    }
}
