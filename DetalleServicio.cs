WinFormsGestionadordeServicios\DetalleServicio.cs
using System;

namespace GestionadorDeServicios
{
    public class DetalleServicio
    {
        private Producto _producto;
        private int _cantidad;

        public Producto Producto => _producto;

        public int Cantidad
        {
            get => _cantidad;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Cantidad inválida. Debe ser mayor que cero.");
                _cantidad = value;
            }
        }

        public DetalleServicio(Producto producto, int cantidad)
        {
            _producto = producto ?? throw new ArgumentNullException(nameof(producto));
            Cantidad = cantidad;
        }

        public double CalcularSubtotal()
        {
            return _producto.Precio * _cantidad;
        }

        public override string ToString() => $"{Producto.Nombre} x{Cantidad} = ${CalcularSubtotal():0.00}";
    }
}