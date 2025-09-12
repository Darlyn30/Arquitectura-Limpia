using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Consultas.ObtenerDetalleCita
{
    public class CasoDeUsoObtenerDetalleCita : IRequestHandler<ConsultaObtenerDetalleCita, CitaDetalleDTO>
    {
        private readonly IRepositorioCitas oRepositorioCitas;

        public CasoDeUsoObtenerDetalleCita(IRepositorioCitas oRepositorioCitas)
        {
            this.oRepositorioCitas = oRepositorioCitas;
        }

        public async Task<CitaDetalleDTO> Handle(ConsultaObtenerDetalleCita request)
        {
            var cita = await oRepositorioCitas.ObtenerPorId(request.Id);

            if (cita is null)
                throw new ExcepcionNoEncontrada();

            return cita.ADto();
        }
    }
}
