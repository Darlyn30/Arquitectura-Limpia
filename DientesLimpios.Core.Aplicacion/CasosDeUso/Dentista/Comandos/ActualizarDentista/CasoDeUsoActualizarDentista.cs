using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using DientesLimpios.Core.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Comandos.ActualizarDentista
{
    public class CasoDeUsoActualizarDentista : IRequestHandler<ComandoActualizarDentista>
    {
        private readonly IRepositorioDentistas oRepositorioDentistas;
        private readonly IUnidadDeTrabajo oUnidadDeTrabajo;

        public CasoDeUsoActualizarDentista(IRepositorioDentistas oRepositorioDentistas, IUnidadDeTrabajo oUnidadDeTrabajo)
        {
            this.oRepositorioDentistas = oRepositorioDentistas;
            this.oUnidadDeTrabajo = oUnidadDeTrabajo;
        }

        public async Task Handle(ComandoActualizarDentista request)
        {
            var dentista = await oRepositorioDentistas.ObtenerPorId(request.Id);

            if (dentista is null)
                throw new ExcepcionNoEncontrada();

            dentista.ActualizarNombre(request.Nombre);
            var email = new Email(request.Email);
            dentista.ActualizarEmail(email);

            try
            {
                await oRepositorioDentistas.Editar(dentista);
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
