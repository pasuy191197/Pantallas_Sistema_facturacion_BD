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

namespace Pantallas_Sistema_facturacion.Clientes
{
    public partial class frmListaClientes : Form
    {
        // Método constructor: inicializa el formulario.
        public frmListaClientes() { InitializeComponent(); }

        // Método Load del formulario: carga los clientes al abrir el formulario.
        private void frmListaClientes_Load(object sender, EventArgs e) => CargarClientes();

        // Método para cargar los clientes en el DataGridView.
        private void CargarClientes()
        {
            try
            {
                dgvClientes.DataSource = ConexionDB.EjecutarConsulta("listar_Clientes");
                if (dgvClientes.Columns["IdCliente"] != null) dgvClientes.Columns["IdCliente"].HeaderText = "ID";
                if (dgvClientes.Columns["StrNombre"] != null) dgvClientes.Columns["StrNombre"].HeaderText = "Nombre";
                if (dgvClientes.Columns["NumDocumento"] != null) dgvClientes.Columns["NumDocumento"].HeaderText = "Documento";
                if (dgvClientes.Columns["StrDireccion"] != null) dgvClientes.Columns["StrDireccion"].HeaderText = "Dirección";
                if (dgvClientes.Columns["StrTelefono"] != null) dgvClientes.Columns["StrTelefono"].HeaderText = "Teléfono";
                if (dgvClientes.Columns["StrEmail"] != null) dgvClientes.Columns["StrEmail"].HeaderText = "Email";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método para agregar nuevos clientes.
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            new frmClientes(0).ShowDialog();
            CargarClientes();
        }

        // Método par editar los clientes.
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un cliente para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(dgvClientes.CurrentRow.Cells["IdCliente"].Value);
            new frmClientes(id).ShowDialog();
            CargarClientes();
        }

        // Método para eliminar los clientes.
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un cliente para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string nombre = dgvClientes.CurrentRow.Cells["StrNombre"].Value.ToString();
            if (MessageBox.Show($"¿Eliminar al cliente '{nombre}'?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(dgvClientes.CurrentRow.Cells["IdCliente"].Value);
                    ConexionDB.EjecutarComando("eliminar_Cliente",
                        new SqlParameter[] { new SqlParameter("@IdCliente", id) });
                    MessageBox.Show("Cliente eliminado.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarClientes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error:\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Método para buscar clientes por nombre.
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (dgvClientes.DataSource is DataTable dt)
                dt.DefaultView.RowFilter = $"StrNombre LIKE '%{txtBuscar.Text}%'";
        }

        // Método para cerrar el formulario.
        private void btnSalir_Click(object sender, EventArgs e) => this.Close();
    }
}