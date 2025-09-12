using DientesLimpios.API.WebApi.DTOs.Pacientes;
using DientesLimpios.API.WebApi.Utilidades;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Comandos.ActualizarPaciente;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Comandos.BorrarPaciente;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Comandos.CrearPaciente;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Consultas.ObtenerDetallePaciente;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Consultas.ObtenerListadoPaciente;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DientesLimpios.API.WebApi.Controllers
{
    [Route("api/pacientes")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly IMediator mediator;

        public PacientesController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<PacienteListadoDTO>>> Get([FromQuery] ConsultaObtenerListadoPacientes consulta)
        {
            var resultado = await mediator.Send(consulta);
            HttpContext.InsertarPaginacionEnCabecera(resultado.Total);
            return resultado.Elementos;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PacienteDetalleDTO>> Get(Guid id)
        {
            var consulta = new ConsultaObtenerDetallePaciente() { Id = id };
            var resultado = await mediator.Send(consulta);
            return resultado;

        }

        [HttpPost]
        public async Task<IActionResult> Post(CrearPacienteDTO crearPacienteDTO)
        {
            var comando = new ComandoCrearPaciente { Nombre = crearPacienteDTO.Nombre, Email = crearPacienteDTO.Email };
            await mediator.Send(comando);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, ActualizarPacienteDTO actualizarPacienteDTO)
        {
            var comando = new ComandoActualizarPaciente
            {
                Id = id,
                Nombre = actualizarPacienteDTO.Nombre,
                Email = actualizarPacienteDTO.Email
            };

            await mediator.Send(comando);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var comando = new ComandoBorrarPaciente { Id = id };
            await mediator.Send(comando);
            return NoContent();
        }
    }
}
