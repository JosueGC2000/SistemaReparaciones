using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SistemaReparaciones.BLL
{
    public class DetalleReparacionBLL
    {
        public void AgregarDetalle(int reparacionID, string descripcion)
        {
            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                string query = @"INSERT INTO DetallesReparacion (ReparacionID, Descripcion, FechaInicio) 
                               VALUES (@ReparacionID, @Descripcion, @Fecha)";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@ReparacionID", reparacionID);
                cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                cmd.Parameters.AddWithValue("@Fecha", DateTime.Now);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void FinalizarDetalle(int detalleID)
        {
            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                string query = @"UPDATE DetallesReparacion 
                               SET FechaFin = @Fecha 
                               WHERE DetalleID = @ID";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@ID", detalleID);
                cmd.Parameters.AddWithValue("@Fecha", DateTime.Now);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}