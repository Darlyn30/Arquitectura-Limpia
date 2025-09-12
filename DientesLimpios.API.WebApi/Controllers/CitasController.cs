using DientesLimpios.API.WebApi.DTOs.Citas;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Comandos.CancelarCita;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Comandos.CompletarCita;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Comandos.CrearCita;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Consultas.ObtenerDetalleCita;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Consultas.ObtenerListadoCitas;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DientesLimpios.API.WebApi.Controllers
{
    [Route("api/citas")]
    [ApiController]
    public class CitasController : ControllerBase
    {
        private readonly IMediator mediator;

        public CitasController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<CitaListadoDTO>>> Get([FromBody] ConsultaObtenerListadoCitas consulta)
        {
            var resultado = await mediator.Send(consulta);
            return resultado;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CitaDetalleDTO>> Get(Guid id)
        {
            var consulta = new ConsultaObtenerDetalleCita { Id = id };
            var resultado = await mediator.Send(consulta);
            return resultado;
        }

        [HttpPost]
        public async Task<IActionResult> Post (CrearCitaDTO crearCitaDTO)
        {
            var comando = new ComandoCrearCita
            {
                ConsultorioId = crearCitaDTO.ConsultorioId,
                DentistaId = crearCitaDTO.DentistaId,
                PacienteId = crearCitaDTO.PacienteId,
                FechaInicio = crearCitaDTO.FechaInicio,
                FechaFin = crearCitaDTO.FechaFin,
            };

            var resultado = await mediator.Send(comando);
            return NoContent();
        }

        [HttpPost("completar-cita/{id}")]
        public async Task<IActionResult> Completar(Guid id)
        {
            var comando = new ComandoCompletarCita { Id = id };
            await mediator.Send(comando);
            return NoContent();
        }

        [HttpPost("cancelar-cita/{id}")]
        public async Task<IActionResult> Cancelar(Guid id)
        {
            var comando = new ComandoCancelarCita { Id = id };
            await mediator.Send(comando);
            return NoContent();
        }
    }
}
