namespace WEB_ANDAMOVA_TEC.Models
{
    public class ProductoViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }

    public class ClienteViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
    }

    public class VentaViewModel
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int ClienteId { get; set; }
    }

    public class VentaEstructuraInyeccion
    {
        public int ClienteId { get; set; }
        public List<DetalleInyeccion> Detalles { get; set; } = new List<DetalleInyeccion>();
    }

    public class DetalleInyeccion
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }
}