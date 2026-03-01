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
using Pantallas_Sistema_facturacion.Datos;

namespace Pantallas_Sistema_facturacion.Seguridad
{
    public partial class frmAdminSeguridad : Form
    {
        // Constructor del formulario: inicializa los componentes.
        public frmAdminSeguridad() { InitializeComponent(); }

        // Evento Load del formulario: carga la lista de empleados al abrir el formulario.
        private void frmAdminSeguridad_Load(object sender, EventArgs e)
        {
            CargarEmpleados();
            this.Load += new System.EventHandler(this.frmAdminSeguridad_Load);
        }

        // Carga la lista de empleados en el combo box para seleccionar a quién asignar un usuario del sistema
        private void CargarEmpleados()
        {
            try
            {
                DataTable dt = ConexionDB.EjecutarConsulta("listar_Empleados");
                cboEmpleado.DataSource = dt;
                cboEmpleado.DisplayMember = "strNombre";
                cboEmpleado.ValueMember = "IdEmpleado";
                cboEmpleado.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Valida los campos y actualiza el usuario del sistema para el empleado seleccionado
        private void btnValidar_Click(object sender, EventArgs e)
        {
            bool ok = true;

            if (cboEmpleado.SelectedIndex < 0)
            { errValidacion.SetError(cboEmpleado, "Seleccione un empleado"); ok = false; }
            else { errValidacion.SetError(cboEmpleado, ""); }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            { errValidacion.SetError(textBox1, "El usuario es obligatorio"); ok = false; }
            else { errValidacion.SetError(textBox1, ""); }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            { errValidacion.SetError(textBox2, "La clave es obligatoria"); ok = false; }
            else { errValidacion.SetError(textBox2, ""); }

            if (!ok) return;

            // Si todo es válido, se procede a actualizar el usuario del sistema para el empleado seleccionado
            try
            {
                SqlParameter[] p = {
                    new SqlParameter("@IdEmpleado",         Convert.ToInt32(cboEmpleado.SelectedValue)),
                    new SqlParameter("@StrUsuario",         textBox1.Text.Trim()),
                    new SqlParameter("@StrClave",           textBox2.Text.Trim()),
                    new SqlParameter("@DtmFechaModifica",   DateTime.Now),
                    new SqlParameter("@StrUsuarioModifico", Sesion.UsuarioActual)
                };
                ConexionDB.EjecutarComando("actualizar_Seguridad", p);
                MessageBox.Show("Usuario del sistema actualizado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento del botón "Salir": cierra el formulario.
        private void btnSalir_Click(object sender, EventArgs e) => this.Close();
    }
}