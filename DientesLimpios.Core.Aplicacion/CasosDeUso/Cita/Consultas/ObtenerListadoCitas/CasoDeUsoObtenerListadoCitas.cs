using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Consultas.ObtenerListadoCitas
{
    public class CasoDeUsoObtenerListadoCitas : IRequestHandler<ConsultaObtenerListadoCitas, List<CitaListadoDTO>>
    {
        private readonly IRepositorioCitas oRepositorioCitas;

        public CasoDeUsoObtenerListadoCitas(IRepositorioCitas oRepositorioCitas)
        {
            this.oRepositorioCitas = oRepositorioCitas;
        }

        public async Task<List<CitaListadoDTO>> Handle(ConsultaObtenerListadoCitas request)
        {
            var citas = await oRepositorioCitas.ObtenerFiltrado(request);
            var citasDTO = citas.Select(cita => cita.ADto()).ToList();
            return citasDTO;
        }
    }
}
