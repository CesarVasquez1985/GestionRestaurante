using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionRestaurante.Models
{
    public class Orden
    {
        [Key]
        public int OrdenId { get; set; }

        [Required]
        public int ClienteId { get; set; }
        [ForeignKey("ClienteId")]
    public Cliente? Cliente { get; set; }

        public DateTime Fecha { get; set; }

    public ICollection<OrdenMenu>? OrdenesMenus { get; set; }
    }

    public class OrdenMenu
    {
        [Key]
        public int OrdenMenuId { get; set; }

        [Required]
        public int OrdenId { get; set; }
        [ForeignKey("OrdenId")]
    public Orden? Orden { get; set; }

        [Required]
        public int MenuId { get; set; }
        [ForeignKey("MenuId")]
    public Menu? Menu { get; set; }

        public int Cantidad { get; set; }
    }
}
