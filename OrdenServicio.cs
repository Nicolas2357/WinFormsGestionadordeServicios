WinFormsGestionadordeServicios\OrdenServicio.cs
using System;
using System.Collections.Generic;

namespace GestionadorDeServicios
{
    public class OrdenServicio
    {
        private int _id;
        private Cliente _cliente;
        private Empleado _empleadoAsignado;
        private DateTime _fecha;
        private string _descripcion;
        private string _estado;
        private double _costoEstimado;
        private List<DetalleServicio> _detalles;

        public int Id => _id;

        public Cliente Cliente => _cliente;

        public Empleado EmpleadoAsignado => _empleadoAsignado;

        public DateTime Fecha => _fecha;

        public string Descripcion => _descripcion;

        public IReadOnlyList<DetalleServicio> Detalles => _detalles.AsReadOnly();

        public string Estado
        {
            get => _estado;
            set
            {
                if (value == "Pendiente" || value == "En proceso" ||
                    value == "Finalizado" || value == "Cancelado")
                    _estado = value;
                else
                    throw new ArgumentException("Estado no válido", nameof(value));
            }
        }

        public OrdenServicio(int id, Cliente cliente, Empleado empleado, string descripcion, double costoEstimado)
        {
            _id = id;
            _cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));
            _empleadoAsignado = empleado ?? throw new ArgumentNullException(nameof(empleado));
            _descripcion = descripcion;
            _costoEstimado = costoEstimado;
            _estado = "Pendiente";
            _fecha = DateTime.Now;
            _detalles = new List<DetalleServicio>();
        }

        public void AgregarDetalle(Producto producto, int cantidad)
        {
            if (producto == null) throw new ArgumentNullException(nameof(producto));
            _detalles.Add(new DetalleServicio(producto, cantidad));
        }

        public double CalcularCostoTotal()
        {
            double total = _costoEstimado;
            foreach (DetalleServicio d in _detalles)
            {
                total += d.CalcularSubtotal();
            }
            return total;
        }

        public override string ToString()
        {
            return $"Orden #{Id} | Cliente: {Cliente.Nombre} {Cliente.Apellido} | Estado: {Estado} | Total: ${CalcularCostoTotal():0.00}";
        }
    }
}