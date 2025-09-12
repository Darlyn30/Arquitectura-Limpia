using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Utilidades.Comunes;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Consultas.ObtenerListadoDentistas
{
    public class CasoDeUsoObtenerListadoDentistas : IRequestHandler<ConsultaObtenerListadoDentistas, PaginadoDTO<DentistaListadoDTO>>
    {
        private readonly IRepositorioDentistas oRepositorioDentista;
        private readonly IUnidadDeTrabajo oUnidadDeTrabajo;

        public CasoDeUsoObtenerListadoDentistas(IRepositorioDentistas oRepositorioDentista, IUnidadDeTrabajo oUnidadDeTrabajo)
        {
            this.oRepositorioDentista = oRepositorioDentista;
            this.oUnidadDeTrabajo = oUnidadDeTrabajo;
        }
        public async Task<PaginadoDTO<DentistaListadoDTO>> Handle(ConsultaObtenerListadoDentistas request)
        {
            var dentistas = await oRepositorioDentista.ObtenerFiltrado(request);
            var totalesRegistros = await oRepositorioDentista.ObtenerCantidadTotalRegistros();
            var dentistasDTO = dentistas.Select(dentista => dentista.ADto()).ToList();

            var paginacionDTO = new PaginadoDTO<DentistaListadoDTO>
            {
                Elementos = dentistasDTO,
                Total = totalesRegistros,
            };

            return paginacionDTO;
        }
    }
}
