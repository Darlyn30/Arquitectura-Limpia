using DientesLimpios.API.WebApi.DTOs.Consultorios;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Comandos.ActualizarConsultorio;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Comandos.BorrarConsultorio;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Comandos.CrearConsultorio;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Consultas.ObtenerDetalleConsultorio;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Consultas.ObtenerDetalleConsultorio.DTO;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Consultas.ObtenerListadoConsultorios;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DientesLimpios.API.WebApi.Controllers
{
    [Route("api/consultorios")]
    [ApiController]
    [Authorize]
    public class ConsultoriosController : ControllerBase
    {
        private readonly IMediator mediator;

        public ConsultoriosController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<ConsultorioListadoDTO>>> Get()
        {
            var consulta = new ConsultaObtenerListadoConsultorios();
            var resultado = await mediator.Send(consulta);
            return resultado;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ConsultorioDetalleDTO>> Get(Guid id)
        {
            var consulta = new ConsultaObtenerDetalleConsultorio { Id = id };
            //recordando que si la consulta falla, sucede un rollback que regresa todo, por ende nunca llega a esta variable
            var resultado = await mediator.Send(consulta);
            return resultado;
        }

        [HttpPost]
        public async Task<IActionResult> Post(CrearConsultorioDTO crearConsultorioDTO)
        {
            var comando = new ComandoCrearConsultorio { Nombre = crearConsultorioDTO.Nombre};
            await mediator.Send(comando);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, ActualizarConsultorioDTO actualizarConsultorioDTO)
        {
            var comando = new ComandoActualizarConsultorio
            {
                Id = id,
                Nombre = actualizarConsultorioDTO.Nombre
            };

            await mediator.Send(comando);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var comando = new ComandoBorrarConsultorio { Id = id };
            await mediator.Send(comando);
            return NoContent();
        }
    }
}
