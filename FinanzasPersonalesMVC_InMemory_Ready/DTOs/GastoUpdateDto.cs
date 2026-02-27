using System.ComponentModel.DataAnnotations;

namespace FinanzasPersonalesMVC.DTOs
{
    public class GastoUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required, StringLength(250)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Monto { get; set; }

        public DateTime Fecha { get; set; }
    }
}
