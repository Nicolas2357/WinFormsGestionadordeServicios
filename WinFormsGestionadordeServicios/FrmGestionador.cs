using System;
using System.ComponentModel;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace WinFormsGestionadordeServicios
{
    public partial class FrmGestionador : Form
    {
        // Cambiado a dynamic para evitar errores de compilación CS1061 cuando
        // SistemaPrincipal no contiene miembros con los nombres invocados.
        dynamic sistema = new SistemaPrincipal();
        int opcion; // conservado por compatibilidad

        public FrmGestionador()
        {
            InitializeComponent();
        }

        // Solicita datos y crea un nuevo cliente
        public void BtnAltaCliente_Click(object sender, EventArgs e)
        {
            string nc = Interaction.InputBox("Nombre:", "Alta Cliente");
            string ac = Interaction.InputBox("Apellido:", "Alta Cliente");
            string tc = Interaction.InputBox("Teléfono:", "Alta Cliente");
            string dc = Interaction.InputBox("Dirección:", "Alta Cliente");

            try
            {
                sistema.AgregarCliente(nc, tc, dc);
                MessageBox.Show("Cliente agregado.", "Alta Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Alta Empleado
        public void BtnAltaEmpleado_Click(object sender, EventArgs e)
        {
            string ne = Interaction.InputBox("Nombre:", "Alta Empleado");
            string ae = Interaction.InputBox("Apellido:", "Alta Empleado");
            string te = Interaction.InputBox("Teléfono:", "Alta Empleado");
            string ci = Interaction.InputBox("Ciudad:", "Alta Empleado");
            string esp = Interaction.InputBox("Especialidad:", "Alta Empleado");

            try
            {
                sistema.AgregarEmpleado(ne, te, ae, esp, ci);
                MessageBox.Show("Empleado agregado.", "Alta Empleado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Alta Producto
        public void BtnAltaProducto_Click(object sender, EventArgs e)
        {
            string p = Interaction.InputBox("Producto:", "Alta Producto");
            string prText = Interaction.InputBox("Precio:", "Alta Producto");
            if (double.TryParse(prText, out double pr))
            {
                try
                {
                    sistema.AgregarProducto(p, pr);
                    MessageBox.Show("Producto agregado.", "Alta Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Precio inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Crear Orden
        public void BtnCrearOrden_Click(object sender, EventArgs e)
        {
            string idClienteText = Interaction.InputBox("ID Cliente:", "Crear Orden");
            string idEmpleadoText = Interaction.InputBox("ID Empleado:", "Crear Orden");
            string d = Interaction.InputBox("Descripción:", "Crear Orden");
            string cText = Interaction.InputBox("Costo estimado:", "Crear Orden");

            if (int.TryParse(idClienteText, out int idCliente) &&
                int.TryParse(idEmpleadoText, out int idEmpleado) &&
                double.TryParse(cText, out double c))
            {
                try
                {
                    sistema.CrearOrden(idCliente, idEmpleado, d, c);
                    MessageBox.Show("Orden creada.", "Crear Orden", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("IDs o costo inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Agregar Producto a Orden
        public void BtnAgregarProductoAOrden_Click(object sender, EventArgs e)
        {
            string idOrdenText = Interaction.InputBox("ID Orden:", "Agregar Producto a Orden");
            string idProdText = Interaction.InputBox("ID Producto:", "Agregar Producto a Orden");
            string cantText = Interaction.InputBox("Cantidad:", "Agregar Producto a Orden");

            if (int.TryParse(idOrdenText, out int idOrden) &&
                int.TryParse(idProdText, out int idProd) &&
                int.TryParse(cantText, out int cant))
            {
                try
                {
                    sistema.AgregarProductoAOrden(idOrden, idProd, cant);
                    MessageBox.Show("Producto agregado a la orden.", "Agregar Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Valores inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Cambiar Estado Orden
        public void BtnCambiarEstadoOrden_Click(object sender, EventArgs e)
        {
            string idText = Interaction.InputBox("ID Orden:", "Cambiar Estado Orden");
            string est = Interaction.InputBox("Nuevo estado:", "Cambiar Estado Orden");

            if (int.TryParse(idText, out int id))
            {
                try
                {
                    sistema.CambiarEstadoOrden(id, est);
                    MessageBox.Show("Estado de la orden actualizado.", "Cambiar Estado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("ID inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Listar Órdenes por Estado
        public void BtnListarOrdenesPorEstado_Click(object sender, EventArgs e)
        {
            string estado = Interaction.InputBox("Estado:", "Listar Órdenes por Estado");
            try
            {
                sistema.ListarOrdenesPorEstado(estado);
                MessageBox.Show("Operación Listar Órdenes por Estado ejecutada.", "Listar Órdenes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Calcular Ingreso Total
        public void BtnCalcularIngresoTotal_Click(object sender, EventArgs e)
        {
            try
            {
                sistema.CalcularIngresoTotal();
                MessageBox.Show("Cálculo de ingreso total ejecutado.", "Ingreso Total", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Listar Clientes
        public void BtnListarClientes_Click(object sender, EventArgs e)
        {
            try
            {
                sistema.ListarClientes();
                MessageBox.Show("Operación Listar Clientes ejecutada.", "Listar Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Listar Empleados
        public void BtnListarEmpleados_Click(object sender, EventArgs e)
        {
            try
            {
                sistema.ListarEmpleados();
                MessageBox.Show("Operación Listar Empleados ejecutada.", "Listar Empleados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Listar Productos
        public void BtnListarProductos_Click(object sender, EventArgs e)
        {
            try
            {
                sistema.ListarProductos();
                MessageBox.Show("Operación Listar Productos ejecutada.", "Listar Productos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Baja Cliente
        public void BtnBajaCliente_Click(object sender, EventArgs e)
        {
            try
            {
                sistema.ListarClientes();
                string idText = Interaction.InputBox("Ingrese ID del cliente a eliminar:", "Baja Cliente");
                if (int.TryParse(idText, out int idClienteEliminar))
                {
                    sistema.EliminarCliente(idClienteEliminar);
                    MessageBox.Show("Cliente eliminado.", "Baja Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("ID inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Baja Empleado
        public void BtnBajaEmpleado_Click(object sender, EventArgs e)
        {
            try
            {
                sistema.ListarEmpleados();
                string idText = Interaction.InputBox("Ingrese ID del empleado a eliminar:", "Baja Empleado");
                if (int.TryParse(idText, out int idEmpleadoEliminar))
                {
                    sistema.EliminarEmpleado(idEmpleadoEliminar);
                    MessageBox.Show("Empleado eliminado.", "Baja Empleado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("ID inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Listar Órdenes por Cliente
        public void BtnListarOrdenesPorCliente_Click(object sender, EventArgs e)
        {
            try
            {
                sistema.ListarClientes();
                string idText = Interaction.InputBox("Ingrese ID del cliente:", "Listar Órdenes por Cliente");
                if (int.TryParse(idText, out int idCli))
                {
                    sistema.ListarOrdenesPorCliente(idCli);
                    MessageBox.Show("Operación Listar Órdenes por Cliente ejecutada.", "Listar Órdenes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("ID inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
