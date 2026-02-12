using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsGestionadordeServicios
{
    partial class FrmGestionador
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

        // Botones del menú principal
        private Button BtnAltaCliente;
        private Button BtnAltaEmpleado;
        private Button BtnAltaProducto;
        private Button BtnCrearOrden;
        private Button BtnAgregarProductoAOrden;
        private Button BtnCambiarEstadoOrden;
        private Button BtnListarOrdenesPorEstado;
        private Button BtnCalcularIngresoTotal;
        private Button BtnListarClientes;
        private Button BtnListarEmpleados;
        private Button BtnListarProductos;
        private Button BtnEliminarCliente;
        private Button BtnEliminarEmpleado;
        private Button BtnListarOrdenesPorCliente;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.BtnAltaCliente = new System.Windows.Forms.Button();
            this.BtnAltaEmpleado = new System.Windows.Forms.Button();
            this.BtnAltaProducto = new System.Windows.Forms.Button();
            this.BtnCrearOrden = new System.Windows.Forms.Button();
            this.BtnAgregarProductoAOrden = new System.Windows.Forms.Button();
            this.BtnCambiarEstadoOrden = new System.Windows.Forms.Button();
            this.BtnListarOrdenesPorEstado = new System.Windows.Forms.Button();
            this.BtnCalcularIngresoTotal = new System.Windows.Forms.Button();
            this.BtnListarClientes = new System.Windows.Forms.Button();
            this.BtnListarEmpleados = new System.Windows.Forms.Button();
            this.BtnListarProductos = new System.Windows.Forms.Button();
            this.BtnEliminarCliente = new System.Windows.Forms.Button();
            this.BtnEliminarEmpleado = new System.Windows.Forms.Button();
            this.BtnListarOrdenesPorCliente = new System.Windows.Forms.Button();

            SuspendLayout();
            // 
            // FrmGestionador
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Name = "FrmGestionador";
            Text = "FrmGestionador";

            // Layout: dos columnas de botones
            int leftX = 12;
            int rightX = 210;
            int startY = 12;
            Size btnSize = new Size(180, 32);
            int vGap = 40;

            // BtnAltaCliente
            this.BtnAltaCliente.Location = new Point(leftX, startY + vGap * 0);
            this.BtnAltaCliente.Name = "BtnAltaCliente";
            this.BtnAltaCliente.Size = btnSize;
            this.BtnAltaCliente.Text = "1. Alta Cliente";
            this.BtnAltaCliente.UseVisualStyleBackColor = true;
            this.BtnAltaCliente.Click += new EventHandler(this.BtnAltaCliente_Click);

            // BtnAltaEmpleado
            this.BtnAltaEmpleado.Location = new Point(rightX, startY + vGap * 0);
            this.BtnAltaEmpleado.Name = "BtnAltaEmpleado";
            this.BtnAltaEmpleado.Size = btnSize;
            this.BtnAltaEmpleado.Text = "2. Alta Empleado";
            this.BtnAltaEmpleado.UseVisualStyleBackColor = true;
            this.BtnAltaEmpleado.Click += new EventHandler(this.BtnAltaEmpleado_Click);

            // BtnAltaProducto
            this.BtnAltaProducto.Location = new Point(leftX, startY + vGap * 1);
            this.BtnAltaProducto.Name = "BtnAltaProducto";
            this.BtnAltaProducto.Size = btnSize;
            this.BtnAltaProducto.Text = "3. Alta Producto";
            this.BtnAltaProducto.UseVisualStyleBackColor = true;
            this.BtnAltaProducto.Click += new EventHandler(this.BtnAltaProducto_Click);

            // BtnCrearOrden
            this.BtnCrearOrden.Location = new Point(rightX, startY + vGap * 1);
            this.BtnCrearOrden.Name = "BtnCrearOrden";
            this.BtnCrearOrden.Size = btnSize;
            this.BtnCrearOrden.Text = "4. Crear Orden";
            this.BtnCrearOrden.UseVisualStyleBackColor = true;
            this.BtnCrearOrden.Click += new EventHandler(this.BtnCrearOrden_Click);

            // BtnAgregarProductoAOrden
            this.BtnAgregarProductoAOrden.Location = new Point(leftX, startY + vGap * 2);
            this.BtnAgregarProductoAOrden.Name = "BtnAgregarProductoAOrden";
            this.BtnAgregarProductoAOrden.Size = btnSize;
            this.BtnAgregarProductoAOrden.Text = "5. Agregar Producto a Orden";
            this.BtnAgregarProductoAOrden.UseVisualStyleBackColor = true;
            this.BtnAgregarProductoAOrden.Click += new EventHandler(this.BtnAgregarProductoAOrden_Click);

            // BtnCambiarEstadoOrden
            this.BtnCambiarEstadoOrden.Location = new Point(rightX, startY + vGap * 2);
            this.BtnCambiarEstadoOrden.Name = "BtnCambiarEstadoOrden";
            this.BtnCambiarEstadoOrden.Size = btnSize;
            this.BtnCambiarEstadoOrden.Text = "6. Cambiar Estado Orden";
            this.BtnCambiarEstadoOrden.UseVisualStyleBackColor = true;
            this.BtnCambiarEstadoOrden.Click += new EventHandler(this.BtnCambiarEstadoOrden_Click);

            // BtnListarOrdenesPorEstado
            this.BtnListarOrdenesPorEstado.Location = new Point(leftX, startY + vGap * 3);
            this.BtnListarOrdenesPorEstado.Name = "BtnListarOrdenesPorEstado";
            this.BtnListarOrdenesPorEstado.Size = btnSize;
            this.BtnListarOrdenesPorEstado.Text = "7. Listar Órdenes por Estado";
            this.BtnListarOrdenesPorEstado.UseVisualStyleBackColor = true;
            this.BtnListarOrdenesPorEstado.Click += new EventHandler(this.BtnListarOrdenesPorEstado_Click);

            // BtnCalcularIngresoTotal
            this.BtnCalcularIngresoTotal.Location = new Point(rightX, startY + vGap * 3);
            this.BtnCalcularIngresoTotal.Name = "BtnCalcularIngresoTotal";
            this.BtnCalcularIngresoTotal.Size = btnSize;
            this.BtnCalcularIngresoTotal.Text = "8. Calcular Ingreso Total";
            this.BtnCalcularIngresoTotal.UseVisualStyleBackColor = true;
            this.BtnCalcularIngresoTotal.Click += new EventHandler(this.BtnCalcularIngresoTotal_Click);

            // BtnListarClientes
            this.BtnListarClientes.Location = new Point(leftX, startY + vGap * 4);
            this.BtnListarClientes.Name = "BtnListarClientes";
            this.BtnListarClientes.Size = btnSize;
            this.BtnListarClientes.Text = "9. Listar Clientes";
            this.BtnListarClientes.UseVisualStyleBackColor = true;
            this.BtnListarClientes.Click += new EventHandler(this.BtnListarClientes_Click);

            // BtnListarEmpleados
            this.BtnListarEmpleados.Location = new Point(rightX, startY + vGap * 4);
            this.BtnListarEmpleados.Name = "BtnListarEmpleados";
            this.BtnListarEmpleados.Size = btnSize;
            this.BtnListarEmpleados.Text = "10. Listar Empleados";
            this.BtnListarEmpleados.UseVisualStyleBackColor = true;
            this.BtnListarEmpleados.Click += new EventHandler(this.BtnListarEmpleados_Click);

            // BtnListarProductos
            this.BtnListarProductos.Location = new Point(leftX, startY + vGap * 5);
            this.BtnListarProductos.Name = "BtnListarProductos";
            this.BtnListarProductos.Size = btnSize;
            this.BtnListarProductos.Text = "11. Listar Productos";
            this.BtnListarProductos.UseVisualStyleBackColor = true;
            this.BtnListarProductos.Click += new EventHandler(this.BtnListarProductos_Click);

            // BtnEliminarCliente
            this.BtnEliminarCliente.Location = new Point(rightX, startY + vGap * 5);
            this.BtnEliminarCliente.Name = "BtnEliminarCliente";
            this.BtnEliminarCliente.Size = btnSize;
            this.BtnEliminarCliente.Text = "12. Eliminar Cliente";
            this.BtnEliminarCliente.UseVisualStyleBackColor = true;
            this.BtnEliminarCliente.Click += new EventHandler(this.BtnBajaCliente_Click);

            // BtnEliminarEmpleado
            this.BtnEliminarEmpleado.Location = new Point(leftX, startY + vGap * 6);
            this.BtnEliminarEmpleado.Name = "BtnEliminarEmpleado";
            this.BtnEliminarEmpleado.Size = btnSize;
            this.BtnEliminarEmpleado.Text = "13. Eliminar Empleado";
            this.BtnEliminarEmpleado.UseVisualStyleBackColor = true;
            this.BtnEliminarEmpleado.Click += new EventHandler(this.BtnBajaEmpleado_Click);

            // BtnListarOrdenesPorCliente
            this.BtnListarOrdenesPorCliente.Location = new Point(rightX, startY + vGap * 6);
            this.BtnListarOrdenesPorCliente.Name = "BtnListarOrdenesPorCliente";
            this.BtnListarOrdenesPorCliente.Size = btnSize;
            this.BtnListarOrdenesPorCliente.Text = "14. Listar Órdenes por Cliente";
            this.BtnListarOrdenesPorCliente.UseVisualStyleBackColor = true;
            this.BtnListarOrdenesPorCliente.Click += new EventHandler(this.BtnListarOrdenesPorCliente_Click);

            // Añadir controles al formulario
            Controls.Add(this.BtnAltaCliente);
            Controls.Add(this.BtnAltaEmpleado);
            Controls.Add(this.BtnAltaProducto);
            Controls.Add(this.BtnCrearOrden);
            Controls.Add(this.BtnAgregarProductoAOrden);
            Controls.Add(this.BtnCambiarEstadoOrden);
            Controls.Add(this.BtnListarOrdenesPorEstado);
            Controls.Add(this.BtnCalcularIngresoTotal);
            Controls.Add(this.BtnListarClientes);
            Controls.Add(this.BtnListarEmpleados);
            Controls.Add(this.BtnListarProductos);
            Controls.Add(this.BtnEliminarCliente);
            Controls.Add(this.BtnEliminarEmpleado);
            Controls.Add(this.BtnListarOrdenesPorCliente);

            Load += FrmGestionador_Load;
            ResumeLayout(false);
        }

        #endregion

        // Añadir este método al final del archivo (o en el archivo de código principal del formulario)
        private void FrmGestionador_Load(object sender, EventArgs e)
        {
            // Aquí puede inicializar lo que necesite al cargar el formulario
        }
    }
}