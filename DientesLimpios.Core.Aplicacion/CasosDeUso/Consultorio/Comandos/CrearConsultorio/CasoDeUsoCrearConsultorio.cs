using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using DientesLimpios.Core.Dominio.Entidades;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Comandos.CrearConsultorio
{
    public class CasoDeUsoCrearConsultorio : IRequestHandler<ComandoCrearConsultorio, Guid>
    {
        private readonly IRepositorioConsultorios oRepositorioConsultorio;
        private readonly IUnidadDeTrabajo oUnidadDeTrabajo;

        public CasoDeUsoCrearConsultorio(IRepositorioConsultorios oRepositorioConsultorio, IUnidadDeTrabajo oUnidadDeTrabajo)
        {
            this.oRepositorioConsultorio = oRepositorioConsultorio;
            this.oUnidadDeTrabajo = oUnidadDeTrabajo;
        }
        public async Task<Guid> Handle(ComandoCrearConsultorio comando)
        {
            //aqui al parecer tengo error de referencia a Dominio con consultorio
            // pero funcionan las demas entidades
            // thats weird bro!!!!!!
            var nuevoConsultorio = new Dominio.Entidades.Consultorio(comando.Nombre);
            try
            {
                var consultorioCreado = await oRepositorioConsultorio.Crear(nuevoConsultorio);
                await oUnidadDeTrabajo.Persistir();
                return consultorioCreado.Id;
            }
            catch (Exception)
            {
                await oUnidadDeTrabajo.DescartarCambios();
                throw;
            }
        }
    }
}
