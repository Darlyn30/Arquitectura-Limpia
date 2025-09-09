using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Consultas.ObtenerDetalleConsultorio.DTO;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Consultas.ObtenerDetalleConsultorio
{
    public class CasoDeUsoObtenerDetalleConsultorio : IRequestHandler<ConsultaObtenerDetalleConsultorio, ConsultorioDetalleDTO>
    {
        private readonly IRepositorioConsultorios oRepositorioConsultorios;

        public CasoDeUsoObtenerDetalleConsultorio(IRepositorioConsultorios oRepositorioConsultorios)
        {
            this.oRepositorioConsultorios = oRepositorioConsultorios;
        }
        public async Task<ConsultorioDetalleDTO> Handle(ConsultaObtenerDetalleConsultorio request)
        {
            var consultorio = await oRepositorioConsultorios.ObtenerPorId(request.Id);

            if (consultorio is null)
                throw new ExcepcionNoEncontrada();

            return consultorio.ADTO();
        }
    }
}
