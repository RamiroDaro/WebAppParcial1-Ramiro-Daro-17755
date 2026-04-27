using System.ComponentModel.DataAnnotations;

namespace WebAppParcial1.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int CategoriaID { get; set; }
        [Range(1, 100000, ErrorMessage = "El precio debe ser mayor a 0")]
        public int Precio { get; set; }
        public string Marca { get; set; }
        public bool Favorito { get; set; }

        public Categoria? categoria { get; set; }
    }
}
