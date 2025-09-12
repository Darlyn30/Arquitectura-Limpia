using System.ComponentModel.DataAnnotations;

namespace DientesLimpios.API.WebApi.DTOs.Dentistas
{
    public class ActualizarDentistaDTO
    {
        [Required]
        [StringLength(100)]
        public required string Nombre { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public required string Email { get; set; }
    }
}
