using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SistemaReparaciones.DAL
{
    public class ConexionBD
    {
        private static string cadena = ConfigurationManager.ConnectionStrings["ConexionReparaciones"].ConnectionString;

        public static SqlConnection Conectar()
        {
            SqlConnection conexion = new SqlConnection(cadena);
            return conexion;
        }
    }
}