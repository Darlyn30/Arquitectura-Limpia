using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Infraestructura.Persistencia.Repositorios
{
    public class RepositorioGenerico<T> : IRepositorioGenerico<T> where T : class
    {
        private readonly DientesLimpiosDbContext context;

        public RepositorioGenerico(DientesLimpiosDbContext context)
        {
            this.context = context;
        }

        public Task<T> Crear(T entidad)
        {
            context.Add(entidad);
            return Task.FromResult(entidad);
        }

        public Task<T> Editar(T entidad)
        {
            context.Update(entidad);
            return Task.FromResult(entidad);
        }

        public Task<bool> Eliminar(T entidad)
        {
            context.Remove(entidad);
            return Task.FromResult(true);
        }

        public async Task<int> ObtenerCantidadTotalRegistros()
        {
            return await context.Set<T>().CountAsync();
        }

        public async Task<T> ObtenerPorId(Guid id)
        {
            return await context.Set<T>().FindAsync(id);
        }

        public async Task<IEnumerable<T>> ObtenerTodos()
        {
            return await context.Set<T>().ToListAsync();
        }
    }
}
