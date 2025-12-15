using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SistemaReparaciones.BLL
{
    public class AsignacionBLL
    {
        public void AsignarTecnico(int reparacionID, int tecnicoID)
        {
            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                string query = @"INSERT INTO Asignaciones (ReparacionID, TecnicoID, FechaAsignacion) 
                               VALUES (@ReparacionID, @TecnicoID, @Fecha)";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@ReparacionID", reparacionID);
                cmd.Parameters.AddWithValue("@TecnicoID", tecnicoID);
                cmd.Parameters.AddWithValue("@Fecha", DateTime.Now);

                conexion.Open();
                cmd.ExecuteNonQuery();

                // Actualizar estado de la reparación
                string updateQuery = "UPDATE Reparaciones SET Estado = 'En Proceso' WHERE ReparacionID = @ID";
                SqlCommand updateCmd = new SqlCommand(updateQuery, conexion);
                updateCmd.Parameters.AddWithValue("@ID", reparacionID);
                updateCmd.ExecuteNonQuery();
            }
        }
    }
}