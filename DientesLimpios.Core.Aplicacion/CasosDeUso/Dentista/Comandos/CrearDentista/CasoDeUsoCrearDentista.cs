using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using DientesLimpios.Core.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Comandos.CrearDentista
{
    public class CasoDeUsoCrearDentista : IRequestHandler<ComandoCrearDentista, Guid>
    {
        private readonly IRepositorioDentistas oRepositorioDentistas;
        private readonly IUnidadDeTrabajo oUnidadDeTrabajo;

        public CasoDeUsoCrearDentista(IRepositorioDentistas oRepositorioDentistas, IUnidadDeTrabajo oUnidadDeTrabajo)
        {
            this.oRepositorioDentistas = oRepositorioDentistas;
            this.oUnidadDeTrabajo = oUnidadDeTrabajo;
        }

        public async Task<Guid> Handle(ComandoCrearDentista request)
        {
            var email = new Email(request.Email);
            var dentista = new Dominio.Entidades.Dentista(request.Nombre, email);

            try
            {
                var respuesta = await oRepositorioDentistas.Crear(dentista);
                await oUnidadDeTrabajo.Persistir();
                return respuesta.Id;
            }
            catch (Exception)
            {
                await oUnidadDeTrabajo.DescartarCambios();
                throw;
            }
        }
    }
}
