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

namespace Pantallas_Sistema_facturacion.Categorias
{
    public partial class frmListaCategorias : Form
    {
        // Constructor: inicializa el formulario
        public frmListaCategorias() { InitializeComponent(); }

        // Evento Load: carga las categorías al abrir el formulario
        private void frmListaCategorias_Load(object sender, EventArgs e) => CargarCategorias();

        // Método para cargar las categorías desde la BD en el DataGridView
        private void CargarCategorias()
        {
            try
            {
                dgvCategorias.DataSource = ConexionDB.EjecutarConsulta("listar_Categorias");
                if (dgvCategorias.Columns["idCategoria"] != null) dgvCategorias.Columns["idCategoria"].HeaderText = "ID";
                if (dgvCategorias.Columns["StrDescripcion"] != null) dgvCategorias.Columns["StrDescripcion"].HeaderText = "Categoría";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón Nuevo: abre el formulario para crear una nueva categoría
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            new frmCategoriaProductos(0).ShowDialog();
            CargarCategorias();
        }

        // Botón Editar: abre el formulario con los datos de la categoría seleccionada
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una categoría para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["idCategoria"].Value);
            new frmCategoriaProductos(id).ShowDialog();
            CargarCategorias();
        }

        // Botón Eliminar: elimina la categoría seleccionada previa confirmación
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una categoría para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string nombre = dgvCategorias.CurrentRow.Cells["StrDescripcion"].Value.ToString();
            if (MessageBox.Show($"¿Eliminar la categoría '{nombre}'?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["idCategoria"].Value);
                    ConexionDB.EjecutarComando("eliminar_Categoria",
                        new SqlParameter[] { new SqlParameter("@idCategoria", id) });
                    MessageBox.Show("Categoría eliminada.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarCategorias();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error:\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Botón Salir: cierra el formulario
        private void btnSalir_Click(object sender, EventArgs e) => this.Close();
    }
}