using DientesLimpios.API.WebApi.DTOs.Dentistas;
using DientesLimpios.API.WebApi.DTOs.Pacientes;
using DientesLimpios.API.WebApi.Utilidades;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Comandos.ActualizarDentista;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Comandos.BorrarDentista;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Comandos.CrearDentista;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Consultas.ObtenerDetallesDentista;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Consultas.ObtenerListadoDentistas;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Comandos.ActualizarPaciente;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Consultas.ObtenerListadoPaciente;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DientesLimpios.API.WebApi.Controllers
{
    [Route("api/dentistas")]
    [ApiController]
    public class DentistasController : ControllerBase
    {
        private readonly IMediator mediator;

        public DentistasController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<DentistaListadoDTO>>> Get([FromQuery] ConsultaObtenerListadoDentistas consulta)
        {
            var resultado = await mediator.Send(consulta);
            HttpContext.InsertarPaginacionEnCabecera(resultado.Total);
            return resultado.Elementos;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DentistaDetalleDTO>> Get(Guid id)
        {
            var consulta = new ConsultaObtenerDetalleDentista() { Id = id };
            var resultado = await mediator.Send(consulta);
            return resultado;
        }

        [HttpPost]
        public async Task<IActionResult> Post(CrearDentistaDTO crearDentistaDTO)
        {
            var comando = new ComandoCrearDentista { Nombre = crearDentistaDTO.Nombre, Email = crearDentistaDTO.Email };
            await mediator.Send(comando);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put (Guid id, ActualizarDentistaDTO actualizarDentistaDTO)
        {
            var comando = new ComandoActualizarDentista
            {
                Id = id,
                Nombre = actualizarDentistaDTO.Nombre,
                Email = actualizarDentistaDTO.Email
            };

            await mediator.Send(comando);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete (Guid id)
        {
            var comando = new ComandoBorrarDentista { Id = id };
            await mediator.Send(comando);
            return NoContent();
        }
    }
}
