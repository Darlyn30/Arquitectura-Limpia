using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Consultas.ObtenerDetallesDentista
{
    public class CasoDeUsoObtenerDetalleDentista : IRequestHandler<ConsultaObtenerDetalleDentista, DentistaDetalleDTO>
    {
        private readonly IRepositorioDentistas oRepositorioDentistas;

        public CasoDeUsoObtenerDetalleDentista(IRepositorioDentistas oRepositorioDentistas)
        {
            this.oRepositorioDentistas = oRepositorioDentistas;
        }

        public async Task<DentistaDetalleDTO> Handle(ConsultaObtenerDetalleDentista request)
        {
            var dentista = await oRepositorioDentistas.ObtenerPorId(request.Id);

            if (dentista is null)
                throw new ExcepcionNoEncontrada();

            return dentista.ADto();
        }
    }
}
