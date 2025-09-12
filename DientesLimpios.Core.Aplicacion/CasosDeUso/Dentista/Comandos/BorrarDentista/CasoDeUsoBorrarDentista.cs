using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Comandos.BorrarDentista
{
    public class CasoDeUsoBorrarDentista : IRequestHandler<ComandoBorrarDentista>
    {
        private readonly IRepositorioDentistas oRepositorioDentistas;
        private readonly IUnidadDeTrabajo oUnidadDeTrabajo;

        public CasoDeUsoBorrarDentista(IRepositorioDentistas oRepositorioDentistas, IUnidadDeTrabajo oUnidadDeTrabajo)
        {
            this.oRepositorioDentistas = oRepositorioDentistas;
            this.oUnidadDeTrabajo = oUnidadDeTrabajo;
        }

        public async Task Handle(ComandoBorrarDentista request)
        {
            var dentista = await oRepositorioDentistas.ObtenerPorId(request.Id);

            if (dentista is null)
                throw new ExcepcionNoEncontrada();

            try
            {
                await oRepositorioDentistas.Eliminar(dentista);
                await oUnidadDeTrabajo.Persistir();
            }
            catch (Exception)
            {
                await oUnidadDeTrabajo.DescartarCambios();
                throw;
            }
        }
    }
}
