using System.ComponentModel.DataAnnotations;

namespace Sistema_de_ventas.Models
{
    public class Venta
    {
        [Key]
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public decimal Total { get; set; }

        public List<DetalleVenta> Detalles { get; set; } = new();
    }
}