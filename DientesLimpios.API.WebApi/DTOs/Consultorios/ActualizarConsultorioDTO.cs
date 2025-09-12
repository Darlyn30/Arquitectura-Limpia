using System.ComponentModel.DataAnnotations;

namespace DientesLimpios.API.WebApi.DTOs.Consultorios
{
    public class ActualizarConsultorioDTO
    {
        [Required]
        [StringLength(100)]
        public required string Nombre { get; set; }
    }
}
