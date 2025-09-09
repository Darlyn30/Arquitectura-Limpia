using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Infraestructura.Persistencia.Repositorios
{
    public class RepositorioConsultorios : RepositorioGenerico<Consultorio>, IRepositorioConsultorios
    {
        private readonly DientesLimpiosDbContext context;

        public RepositorioConsultorios(DientesLimpiosDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
