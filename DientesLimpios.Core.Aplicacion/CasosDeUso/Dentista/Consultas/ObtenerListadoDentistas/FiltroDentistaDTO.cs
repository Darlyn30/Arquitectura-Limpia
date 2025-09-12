using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Consultas.ObtenerListadoDentistas
{
    public class FiltroDentistaDTO
    {
        public int Pagina { get; set; } = 1;
        public int RegistrosPorPagina { get; set; } = 10;
        public string? Nombre { get; set; }
        public string? Email { get; set; }
    }
}
