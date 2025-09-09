using DientesLimpios.Core.Dominio.Excepciones;
using DientesLimpios.Core.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Dominio.Entidades
{
    public class Paciente
    {
        public Guid Id { get; private set; }
        public string? Nombre { get; private set; }
        public Email Email { get; private set; }

        public Paciente(string nombrePaciente, Email emailPaciente)
        {
            if (string.IsNullOrWhiteSpace(nombrePaciente))
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(nombrePaciente)} es obligatorio.");

            if (emailPaciente is null)
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(emailPaciente)} es obligatorio.");

            Id = Guid.NewGuid();
            Nombre = nombrePaciente;
            Email = emailPaciente;
        }
    }
}
