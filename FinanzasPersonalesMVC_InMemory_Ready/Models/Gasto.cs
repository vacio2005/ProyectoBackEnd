using System.ComponentModel.DataAnnotations;

namespace FinanzasPersonalesMVC.Models
{
    public class Gasto
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(250)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Monto { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}
