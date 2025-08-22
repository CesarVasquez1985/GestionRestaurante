using System.ComponentModel.DataAnnotations;

namespace GestionRestaurante.Models
{
    public class Menu
    {
        [Key]
        public int MenuId { get; set; }
        [Required]
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        [Required]
        public decimal Precio { get; set; }
        public bool Disponible { get; set; }
    }
}
