using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios.Modelos;
using DientesLimpios.Core.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Infraestructura.Persistencia.Repositorios
{
    public class RepositorioCitas : RepositorioGenerico<Cita>, IRepositorioCitas
    {
        private readonly DientesLimpiosDbContext context;

        public RepositorioCitas(DientesLimpiosDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<bool> ExisteCitaSolapada(Guid dentistaId, DateTime inicio, DateTime fin)
        {
            return await context.Citas
                .Where(x => x.DentistaId == dentistaId && x.Estado == Core.Dominio.Enums.EstadoCita.Programada &&
                inicio < x.IntervaloDeTiempo.Fin && fin > x.IntervaloDeTiempo.Inicio
                ).AnyAsync();
        }

        public async Task<IEnumerable<Cita>> ObtenerFiltrado(FiltroCitasDTO filtroCitasDTO)
        {
            var queryable = context.Citas
                .Include(c => c.Paciente)
                .Include(c => c.Dentista)
                .Include(c => c.Consultorio)
                .AsQueryable();

            if (filtroCitasDTO.ConsultorioId != null)
                queryable = queryable
                    .Where(x => x.ConsultorioId == filtroCitasDTO.ConsultorioId);

            if (filtroCitasDTO.DentistaId != null)
                queryable = queryable
                    .Where(x => x.DentistaId == filtroCitasDTO.DentistaId);

            if (filtroCitasDTO.PacienteId != null)
                queryable = queryable
                    .Where(x => x.PacienteId == filtroCitasDTO.PacienteId);

            return await queryable.Where(x => x.IntervaloDeTiempo.Inicio >= filtroCitasDTO.FechaInicio
            && x.IntervaloDeTiempo.Fin < filtroCitasDTO.FechaFin)
                .OrderBy(x => x.IntervaloDeTiempo.Inicio)
                .ToListAsync();
        }

        new public async Task<Cita?> ObtenerPorId(Guid id)
        {
            return await context.Citas
                .Include(c => c.Paciente)
                .Include(c => c.Dentista)
                .Include(c => c.Consultorio)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
