using Pantallas_Sistema_facturacion.Datos;
using Pantallas_Sistema_facturacion.Principal;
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

namespace Pantallas_Sistema_facturacion.Login
{
    public partial class frmLogin : Form
    {
        public frmLogin() { InitializeComponent(); }

        private void txtClave_TextChanged(object sender, EventArgs e)
        {
            errValidacion.SetError(txtClave, "");
        }

        private void btnValidar_Click(object sender, EventArgs e)
        {
            bool valido = true;

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            { errValidacion.SetError(txtUsuario, "Ingrese el usuario"); valido = false; }
            else { errValidacion.SetError(txtUsuario, ""); }

            if (string.IsNullOrWhiteSpace(txtClave.Text))
            { errValidacion.SetError(txtClave, "Ingrese la contraseña"); valido = false; }
            else { errValidacion.SetError(txtClave, ""); }

            if (!valido) return;

            try
            {
                SqlParameter[] p = {
                    new SqlParameter("@StrUsuario", txtUsuario.Text.Trim()),
                    new SqlParameter("@StrClave",   txtClave.Text.Trim())
                };

                DataTable resultado = ConexionDB.EjecutarConsulta("validar_Login", p);

                if (resultado.Rows.Count > 0)
                {
                    Sesion.UsuarioActual = resultado.Rows[0]["StrUsuario"].ToString();
                    Sesion.NombreEmpleado = resultado.Rows[0]["strNombre"].ToString();
                    Sesion.RolActual = resultado.Rows[0]["Rol"].ToString();

                    new frmPrincipal().Show();
                    this.Hide();
                }
                else
                {
                    errValidacion.SetError(txtClave, "Usuario o contraseña incorrectos");
                    MessageBox.Show("Credenciales incorrectas.", "Error de acceso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e) => Application.Exit();

        private void btnOmitir_Click(object sender, EventArgs e)
        {
            Sesion.UsuarioActual = "admin";
            new frmPrincipal().Show();
            this.Hide();
        }
    }
}
