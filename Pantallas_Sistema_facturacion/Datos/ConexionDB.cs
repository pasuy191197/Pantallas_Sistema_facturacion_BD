using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pantallas_Sistema_facturacion.Datos
{
    public class ConexionDB
    {
        // Cadena de conexión pública para usarla directamente con SqlConnection
        public static string Cadena => @"Server=DESKTOP-U7T36NB\SQLEXPRESS;Database=DBFACTURAS;Integrated Security=True;";

        private static string cadena = Cadena;
        // Método para ejecutar consultas que devuelven resultados (SELECT) usando procedimientos almacenados.
        public static DataTable EjecutarConsulta(string procedimiento, SqlParameter[] parametros = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand(procedimiento, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parametros != null) cmd.Parameters.AddRange(parametros);
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        // Método para ejecutar comandos que no devuelven resultados (INSERT, UPDATE, DELETE) usando procedimientos almacenados.
        public static int EjecutarComando(string procedimiento, SqlParameter[] parametros = null)
        {
            using (SqlConnection con = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand(procedimiento, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parametros != null) cmd.Parameters.AddRange(parametros);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}