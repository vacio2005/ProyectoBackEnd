using System.ComponentModel.DataAnnotations;

namespace FinanzasPersonalesMVC.DTOs
{
    public class GastoCreateDto
    {
        [Required, StringLength(250)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor que 0")]
        public decimal Monto { get; set; }

        public DateTime? Fecha { get; set; }
    }
}
