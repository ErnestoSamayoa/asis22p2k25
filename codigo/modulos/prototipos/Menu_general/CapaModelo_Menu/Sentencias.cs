using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Data;
using System.Data.Odbc;

namespace CapaModelo_Menu

{
    public class Conexion
    {
        private OdbcConnection conexion;

        public Conexion()
        {
            // Ajusta la cadena de conexión según tu configuración
            string connectionString = "Driver={MySQL ODBC 8.0 Unicode Driver};Server=localhost;Database=tu_base_de_datos;User=tu_usuario;Password=tu_contraseña;";
            conexion = new OdbcConnection(connectionString);
        }

        public DataTable EjecutarConsulta(string query)
        {
            DataTable dt = new DataTable();
            try
            {
                conexion.Open();
                OdbcCommand cmd = new OdbcCommand(query, conexion);
                OdbcDataAdapter da = new OdbcDataAdapter(cmd);
                da.Fill(dt);
            }
            finally
            {
                conexion.Close();
            }
            return dt;
        }

        public void EjecutarComando(string query)
        {
            try
            {
                conexion.Open();
                OdbcCommand cmd = new OdbcCommand(query, conexion);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conexion.Close();
            }
        }
    }
}