WinFormsGestionadordeServicios\Producto.cs
namespace GestionadorDeServicios
{
    public class Producto
    {
        private int _id;
        private string _nombre;
        private double _precio;

        public int Id => _id;
        public string Nombre => _nombre;
        public double Precio => _precio;

        public Producto(int id, string nombre, double precio)
        {
            _id = id;
            _nombre = nombre;
            _precio = precio;
        }

        public override string ToString() => $"{Nombre} (${Precio:0.00})";
    }
}