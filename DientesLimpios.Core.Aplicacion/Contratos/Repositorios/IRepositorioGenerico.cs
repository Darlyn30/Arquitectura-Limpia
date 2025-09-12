using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.Contratos.Repositorios
{
    public interface IRepositorioGenerico<T> where T : class
    {
        Task<int> ObtenerCantidadTotalRegistros();
        Task<T> Crear(T entidad);
        Task<T> Editar(T entidad);
        Task<bool> Eliminar(T entidad);
        Task<T> ObtenerPorId(Guid id);
        Task<IEnumerable<T>> ObtenerTodos();
    }
}
