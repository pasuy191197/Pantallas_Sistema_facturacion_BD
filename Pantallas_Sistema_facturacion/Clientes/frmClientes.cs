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
    public partial class frmClientes : Form
    {
        // Variable para almacenar el ID del cliente (0 = nuevo, >0 = editar)
        private int _idCliente;

        // Constructor: recibe el ID del cliente a editar o 0 para nuevo
        public frmClientes(int idCliente)
        {
            InitializeComponent();
            _idCliente = idCliente;
        }

        // Evento Load: si es edición carga los datos del cliente seleccionado
        private void frmClientes_Load(object sender, EventArgs e)
        {
            if (_idCliente > 0) CargarDatos();
        }

        // Método para cargar los datos del cliente en los campos del formulario
        private void CargarDatos()
        {
            try
            {
                // Consulta directa a la BD filtrando por el ID del cliente
                using (SqlConnection con = new SqlConnection(@"Server=.\SQLEXPRESS;Database=DBFACTURAS;Integrated Security=True;"))
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM TBLCLIENTES WHERE IdCliente = @IdCliente", con))
                {
                    cmd.Parameters.Add(new SqlParameter("@IdCliente", _idCliente));
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        // Llena los campos del formulario con los datos del cliente
                        txtNombreCliente.Text = dr["StrNombre"].ToString();
                        txtDocumento.Text = dr["NumDocumento"].ToString();
                        txtDireccion.Text = dr["StrDireccion"].ToString();
                        txtTelefono.Text = dr["StrTelefono"].ToString();
                        txtEmail.Text = dr["StrEmail"].ToString();
                        chkActivo.Checked = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método para el botón de ACTUALIZAR: validamos y guardamos el cliente en la BD...
        private void btnValidar_Click(object sender, EventArgs e)
        {
            // Primero validamos...
            if (!Validar()) return;

            try
            {
                // Configuramos los parámetros para el procedimiento almacenado
                SqlParameter[] p = {
                    new SqlParameter("@IdCliente",          _idCliente),
                    new SqlParameter("@StrNombre",          txtNombreCliente.Text.Trim()),
                    new SqlParameter("@NumDocumento",       Convert.ToInt64(txtDocumento.Text.Trim())),
                    new SqlParameter("@StrDireccion",       txtDireccion.Text.Trim()),
                    new SqlParameter("@StrTelefono",        txtTelefono.Text.Trim()),
                    new SqlParameter("@StrEmail",           txtEmail.Text.Trim()),
                    new SqlParameter("@DtmFechaModifica",   DateTime.Now),
                    new SqlParameter("@StrUsuarioModifico", Sesion.UsuarioActual)
                };

                // Ejecutamos el procedimiento almacenado (inserta y/o actualiza)
                ConexionDB.EjecutarComando("actualizar_Cliente", p);

                MessageBox.Show("Cliente guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Cerramos el formulario y regresamos a la lista
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método de validación: verifica que los campos obligatorios estén completos
        private bool Validar()
        {
            bool ok = true;

            // Valida que el nombre no esté vacío
            if (string.IsNullOrWhiteSpace(txtNombreCliente.Text))
            { errValidacion.SetError(txtNombreCliente, "El nombre es obligatorio"); ok = false; }
            else { errValidacion.SetError(txtNombreCliente, ""); }

            // Valida que el documento sea un número válido
            if (!long.TryParse(txtDocumento.Text, out _))
            { errValidacion.SetError(txtDocumento, "Documento numérico inválido"); ok = false; }
            else { errValidacion.SetError(txtDocumento, ""); }

            // Valida que la dirección no esté vacía
            if (string.IsNullOrWhiteSpace(txtDireccion.Text))
            { errValidacion.SetError(txtDireccion, "La dirección es obligatoria"); ok = false; }
            else { errValidacion.SetError(txtDireccion, ""); }

            // Valida que el teléfono no esté vacío
            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            { errValidacion.SetError(txtTelefono, "El teléfono es obligatorio"); ok = false; }
            else { errValidacion.SetError(txtTelefono, ""); }

            // Valida que el email no esté vacío
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            { errValidacion.SetError(txtEmail, "El email es obligatorio"); ok = false; }
            else { errValidacion.SetError(txtEmail, ""); }

            return ok;
        }

        // Evento del botón SALIR: cierra el formulario sin guardar
        private void btnSalir_Click(object sender, EventArgs e) => this.Close();
    }
}