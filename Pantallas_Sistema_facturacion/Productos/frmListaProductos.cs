using Pantallas_Sistema_facturacion.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion.Productos
{
    public partial class frmListaProductos : Form
    {
        // Método constructor: inicializa el formulario.
        public frmListaProductos() { InitializeComponent(); }

        // Método Load del formulario: carga los productos al abrir el formulario.
        private void frmListaProductos_Load(object sender, EventArgs e) => CargarProductos();

        // Método para cargar los productos desde la base de datos y mostrar en el DataGridView.
        private void CargarProductos()
        {
            try
            {
                dgvProductos.DataSource = ConexionDB.EjecutarConsulta("listar_Productos");
                if (dgvProductos.Columns["IdProducto"] != null) dgvProductos.Columns["IdProducto"].HeaderText = "ID";
                if (dgvProductos.Columns["StrNombre"] != null) dgvProductos.Columns["StrNombre"].HeaderText = "Nombre";
                if (dgvProductos.Columns["StrCodigo"] != null) dgvProductos.Columns["StrCodigo"].HeaderText = "Código";
                if (dgvProductos.Columns["NumPrecioCompra"] != null) dgvProductos.Columns["NumPrecioCompra"].HeaderText = "P. Compra";
                if (dgvProductos.Columns["NumPrecioVenta"] != null) dgvProductos.Columns["NumPrecioVenta"].HeaderText = "P. Venta";
                if (dgvProductos.Columns["Categoria"] != null) dgvProductos.Columns["Categoria"].HeaderText = "Categoría";
                if (dgvProductos.Columns["NumStock"] != null) dgvProductos.Columns["NumStock"].HeaderText = "Stock";
                if (dgvProductos.Columns["idCategoria"] != null) dgvProductos.Columns["idCategoria"].Visible = false;
                if (dgvProductos.Columns["StrDetalle"] != null) dgvProductos.Columns["StrDetalle"].Visible = false;
            }
            // Manejo de errores al cargar productos.
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método del botón "Nuevo": abre el formulario de productos para crear uno nuevo.
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            new frmProductos(0).ShowDialog();
            CargarProductos();
        }

        // Método del botón "Editar": abre el formulario de productos para editar el producto seleccionado.
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["IdProducto"].Value);
            new frmProductos(id).ShowDialog();
            CargarProductos();
        }

        // Método del botón "Eliminar": elimina el producto seleccionado después de confirmar.
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string nombre = dgvProductos.CurrentRow.Cells["StrNombre"].Value.ToString();
            if (MessageBox.Show($"¿Eliminar el producto '{nombre}'?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["IdProducto"].Value);
                    ConexionDB.EjecutarComando("eliminar_Producto",
                        new SqlParameter[] { new SqlParameter("@IdProducto", id) });
                    MessageBox.Show("Producto eliminado.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarProductos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error:\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Método del TextBox de búsqueda: filtra los productos en el DataGridView según el texto ingresado.
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (dgvProductos.DataSource is DataTable dt)
                dt.DefaultView.RowFilter = $"StrNombre LIKE '%{txtBuscar.Text}%'";
        }

        // Método del botón "Salir": cierra el formulario.
        private void btnSalir_Click(object sender, EventArgs e) => this.Close();
    }
}