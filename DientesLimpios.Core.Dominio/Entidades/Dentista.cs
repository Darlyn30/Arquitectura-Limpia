using DientesLimpios.Core.Dominio.Excepciones;
using DientesLimpios.Core.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Dominio.Entidades
{
    public class Dentista
    {
        public Guid Id { get; private set; }
        public string? Nombre { get; private set; }
        public Email Email { get; private set; }

        public Dentista(string nombreDentista, Email emailDentista)
        {
            if(string.IsNullOrWhiteSpace(nombreDentista))
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(nombreDentista)} es obligatorio.");

            if(emailDentista is null)
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(emailDentista)} es obligatorio.");

            Id = Guid.NewGuid();
            Nombre = nombreDentista;
            Email = emailDentista;
        }
    }
}
