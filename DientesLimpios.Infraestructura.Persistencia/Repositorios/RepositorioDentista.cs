using DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Consultas.ObtenerListadoDentistas;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Dominio.Entidades;
using DientesLimpios.Infraestructura.Persistencia.Utilidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Infraestructura.Persistencia.Repositorios
{
    public class RepositorioDentista : RepositorioGenerico<Dentista>, IRepositorioDentistas
    {
        private readonly DientesLimpiosDbContext context;

        public RepositorioDentista(DientesLimpiosDbContext context) : base(context)
        {
            this.context = context;
        }
        public async Task<IEnumerable<Dentista>> ObtenerFiltrado(FiltroDentistaDTO filtro)
        {
            var queryable = context.Pacientes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro.Nombre))
                queryable = queryable
                    .Where(x => x.Nombre.Contains(filtro.Nombre));

            if (!string.IsNullOrWhiteSpace(filtro.Email))
                queryable = queryable
                    .Where(x => x.Email.Valor.Contains(filtro.Email));


            return await context.Dentistas
                .OrderBy(x => x.Nombre)
                .Paginar(filtro.Pagina, filtro.RegistrosPorPagina)
                .ToListAsync();
        }
    }
}
