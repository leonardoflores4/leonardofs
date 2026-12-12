
using System.ComponentModel.DataAnnotations;

namespace Sistema_de_ventas.Models
{
    public class Producto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = "";

        public string Descripcion { get; set; } = "";

        [Range(0, double.MaxValue, ErrorMessage = "El precio no puede ser negativo.")]
        public decimal Precio { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El costo unitario no puede ser negativo.")]
        public decimal CostoUnitario { get; set; } = 0;

        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
        public int Stock { get; set; } = 0;

        public string Categoria { get; set; } = "";

        public string Imagen { get; set; } = "";

        public bool Activo { get; set; } = true;
    }
}

