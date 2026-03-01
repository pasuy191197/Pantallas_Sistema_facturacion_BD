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
    public partial class frmCategoriaProductos : Form
    {
        // Variable para almacenar el ID (0 = nueva, >0 = editar)
        private int _idCategoria;

        // Constructor vacío requerido por el diseñador
        public frmCategoriaProductos() : this(0) { }

        // Constructor: recibe el ID de la categoría a editar o 0 para nueva
        public frmCategoriaProductos(int idCategoria)
        {
            InitializeComponent();
            _idCategoria = idCategoria;
        }

        // Evento Load: si es edición carga los datos de la categoría
        private void frmCategoriaProductos_Load(object sender, EventArgs e)
        {
            if (_idCategoria > 0) CargarDatos();
        }

        // Método para cargar los datos de la categoría en el campo del formulario
        private void CargarDatos()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConexionDB.Cadena))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT StrDescripcion FROM TBLCATEGORIA_PROD WHERE idCategoria = @idCategoria", con))
                {
                    cmd.Parameters.Add(new SqlParameter("@idCategoria", _idCategoria));
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                        txtNombreCategoria.Text = dr["StrDescripcion"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón Actualizar: valida y guarda la categoría en la BD
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            // Validar campo obligatorio
            if (string.IsNullOrWhiteSpace(txtNombreCategoria.Text))
            {
                errValidacion.SetError(txtNombreCategoria, "El nombre de la categoría es obligatorio");
                return;
            }
            errValidacion.SetError(txtNombreCategoria, "");

            try
            {
                // Parámetros para el procedimiento almacenado (inserta o actualiza)
                SqlParameter[] p = {
                    new SqlParameter("@idCategoria",        _idCategoria),
                    new SqlParameter("@StrDescripcion",     txtNombreCategoria.Text.Trim()),
                    new SqlParameter("@DtmFechaModifica",   DateTime.Now),
                    new SqlParameter("@StrUsuarioModifico", Sesion.UsuarioActual)
                };
                ConexionDB.EjecutarComando("actualizar_Categoria", p);
                MessageBox.Show("Categoría guardada correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Cierra y regresa a la lista (que se recarga automáticamente)
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón Salir: cierra el formulario sin guardar
        private void btnSalir_Click(object sender, EventArgs e) => this.Close();
    }
}