using System.ComponentModel.DataAnnotations;

namespace DientesLimpios.API.WebApi.DTOs.Pacientes
{
    public class ActualizarPacienteDTO
    {
        [Required]
        [StringLength(100)]
        public required string Nombre { get; set; }

        [Required]
        [StringLength(250)]
        [EmailAddress]
        public required string Email { get; set; }
    }
}
