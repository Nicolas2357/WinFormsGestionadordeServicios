WinFormsGestionadordeServicios\SistemaPrincipal.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace GestionadorDeServicios
{
    public class SistemaPrincipal
    {
        private readonly List<Cliente> _clientes;
        private readonly List<Empleado> _empleados;
        private readonly List<Producto> _productos;
        private readonly List<OrdenServicio> _ordenes;

        public SistemaPrincipal()
        {
            _clientes = new List<Cliente>();
            _empleados = new List<Empleado>();
            _productos = new List<Producto>();
            _ordenes = new List<OrdenServicio>();
        }

        // Exponer colecciones como lectura para binding en UI
        public IReadOnlyList<Cliente> Clientes => _clientes.AsReadOnly();
        public IReadOnlyList<Empleado> Empleados => _empleados.AsReadOnly();
        public IReadOnlyList<Producto> Productos => _productos.AsReadOnly();
        public IReadOnlyList<OrdenServicio> Ordenes => _ordenes.AsReadOnly();

        public Cliente AgregarCliente(string nombre, string telefono, string direccion)
        {
            var cliente = new Cliente(_clientes.Count + 1, nombre, "", telefono, direccion);
            cliente.Apellido = ""; // si necesita apellido separado, adaptarlo desde UI
            cliente.Nombre = nombre;
            _clientes.Add(cliente);
            return cliente;
        }

        public bool EliminarCliente(int id)
        {
            var cliente = _clientes.Find(c => c.Id == id);
            if (cliente != null)
            {
                _clientes.Remove(cliente);
                return true;
            }
            return false;
        }

        public IEnumerable<OrdenServicio> ObtenerOrdenesPorCliente(int idCliente)
        {
            return _ordenes.Where(o => o.Cliente.Id == idCliente).ToList();
        }

        public Empleado AgregarEmpleado(string nombre, string telefono, string apellido, string especialidad, string ciudad)
        {
            var empleado = new Empleado(_empleados.Count + 1, nombre, apellido, telefono, especialidad, ciudad);
            _empleados.Add(empleado);
            return empleado;
        }

        public bool EliminarEmpleado(int id)
        {
            var empleado = _empleados.Find(e => e.Id == id);
            if (empleado != null)
            {
                _empleados.Remove(empleado);
                return true;
            }
            return false;
        }

        public Producto AgregarProducto(string nombre, double precio)
        {
            var producto = new Producto(_productos.Count + 1, nombre, precio);
            _productos.Add(producto);
            return producto;
        }

        public OrdenServicio CrearOrden(int idCliente, int idEmpleado, string descripcion, double costoEstimado, out string mensaje)
        {
            var cliente = _clientes.Find(c => c.Id == idCliente);
            var empleado = _empleados.Find(e => e.Id == idEmpleado);

            if (cliente == null || empleado == null)
            {
                mensaje = "Cliente o empleado no válido.";
                return null;
            }

            var orden = new OrdenServicio(_ordenes.Count + 1, cliente, empleado, descripcion, costoEstimado);
            _ordenes.Add(orden);
            mensaje = "Orden creada correctamente.";
            return orden;
        }

        public bool AgregarProductoAOrden(int idOrden, int idProducto, int cantidad, out string mensaje)
        {
            var orden = _ordenes.Find(o => o.Id == idOrden);
            var producto = _productos.Find(p => p.Id == idProducto);

            if (orden == null)
            {
                mensaje = "Orden no encontrada.";
                return false;
            }
            if (producto == null)
            {
                mensaje = "Producto no encontrado.";
                return false;
            }

            orden.AgregarDetalle(producto, cantidad);
            mensaje = "Producto agregado a la orden.";
            return true;
        }

        public bool CambiarEstadoOrden(int idOrden, string nuevoEstado, out string mensaje)
        {
            var orden = _ordenes.Find(o => o.Id == idOrden);
            if (orden != null)
            {
                try
                {
                    orden.Estado = nuevoEstado;
                    mensaje = "Estado actualizado.";
                    return true;
                }
                catch (ArgumentException ex)
                {
                    mensaje = ex.Message;
                    return false;
                }
            }
            mensaje = "Orden no encontrada.";
            return false;
        }

        public IEnumerable<OrdenServicio> ObtenerOrdenesPorEstado(string estado)
        {
            return _ordenes.Where(o => o.Estado == estado).ToList();
        }

        public double CalcularIngresoTotal()
        {
            return _ordenes.Where(o => o.Estado == "Finalizado").Sum(o => o.CalcularCostoTotal());
        }
    }
}