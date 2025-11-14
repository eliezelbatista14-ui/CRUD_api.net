namespace GestorAlquiler.API.Models
{
    public class Equipo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public bool Disponible { get; set; }
        public decimal Precio { get; set; }
    }
}
