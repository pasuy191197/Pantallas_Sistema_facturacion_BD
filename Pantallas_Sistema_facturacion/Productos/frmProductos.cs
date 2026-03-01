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
    public partial class frmProductos : Form
    {

        // Variable para almacenar el ID del producto (0 = nuevo, >0 = editar)
        private int _idProducto;

        // Constructor: recibe el ID del producto a editar o 0 para nuevo
        public frmProductos(int idProducto)
        {
            InitializeComponent();
            _idProducto = idProducto;
        }

        // Evento Load del formulario: carga las categorías y los datos del producto si es edición
        private void frmProductos_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            if (_idProducto > 0) CargarDatos();
            this.Load += new System.EventHandler(this.frmProductos_Load);
        }

        // Método para cargar las categorías en el combo box
        private void CargarCategorias()
        {
            try
            {
                DataTable dt = ConexionDB.EjecutarConsulta("listar_Categorias");
                cboCategoria.DataSource = dt;
                cboCategoria.DisplayMember = "StrDescripcion";
                cboCategoria.ValueMember = "idCategoria";
                cboCategoria.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método para cargar los datos del producto en el formulario
        private void CargarDatos()
        {
            try
            {
                DataTable dt = ConexionDB.EjecutarConsulta("listar_Productos");
                DataRow[] rows = dt.Select($"IdProducto = {_idProducto}");
                if (rows.Length > 0)
                {
                    txtNombreProducto.Text = rows[0]["StrNombre"].ToString();
                    txtCodigoRef.Text = rows[0]["StrCodigo"].ToString();
                    txtPrecioCompra.Text = rows[0]["NumPrecioCompra"].ToString();
                    txtPrecioVenta.Text = rows[0]["NumPrecioVenta"].ToString();
                    textBox1.Text = rows[0]["NumStock"].ToString();
                    textBox2.Text = rows[0]["StrDetalle"].ToString();
                    cboCategoria.SelectedValue = rows[0]["idCategoria"];
                    chkActivo.Checked = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para validar y guardar los cambios
        private void btnValidar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;
            try
            {
                SqlParameter[] p = {
                    new SqlParameter("@IdProducto",         _idProducto),
                    new SqlParameter("@StrNombre",          txtNombreProducto.Text.Trim()),
                    new SqlParameter("@StrCodigo",          txtCodigoRef.Text.Trim()),
                    new SqlParameter("@NumPrecioCompra",    Convert.ToDouble(txtPrecioCompra.Text)),
                    new SqlParameter("@NumPrecioVenta",     Convert.ToDouble(txtPrecioVenta.Text)),
                    new SqlParameter("@idCategoria",        Convert.ToInt32(cboCategoria.SelectedValue)),
                    new SqlParameter("@StrDetalle",         textBox2.Text.Trim()),
                    new SqlParameter("@NumStock",           Convert.ToInt32(string.IsNullOrWhiteSpace(textBox1.Text) ? "0" : textBox1.Text)),
                    new SqlParameter("@DtmFechaModifica",   DateTime.Now),
                    new SqlParameter("@StrUsuarioModifico", Sesion.UsuarioActual)
                };
                ConexionDB.EjecutarComando("actualizar_Producto", p);
                MessageBox.Show("Producto guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método para validar los campos del formulario antes de guardar
        private bool Validar()
        {
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtNombreProducto.Text))
            { errValidacion.SetError(txtNombreProducto, "El nombre es obligatorio"); ok = false; }
            else { errValidacion.SetError(txtNombreProducto, ""); }

            if (cboCategoria.SelectedIndex < 0)
            { errValidacion.SetError(cboCategoria, "Seleccione una categoría"); ok = false; }
            else { errValidacion.SetError(cboCategoria, ""); }

            if (string.IsNullOrWhiteSpace(txtCodigoRef.Text))
            { errValidacion.SetError(txtCodigoRef, "El código es obligatorio"); ok = false; }
            else { errValidacion.SetError(txtCodigoRef, ""); }

            if (!double.TryParse(txtPrecioCompra.Text, out _))
            { errValidacion.SetError(txtPrecioCompra, "Ingrese un precio válido"); ok = false; }
            else { errValidacion.SetError(txtPrecioCompra, ""); }

            if (!double.TryParse(txtPrecioVenta.Text, out _))
            { errValidacion.SetError(txtPrecioVenta, "Ingrese un precio válido"); ok = false; }
            else { errValidacion.SetError(txtPrecioVenta, ""); }

            return ok;
        }

        // Evento para cerrar el formulario sin guardar cambios
        private void button1_Click(object sender, EventArgs e) => this.Close();
    }
}