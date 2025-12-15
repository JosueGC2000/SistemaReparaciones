using SistemaReparaciones.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SistemaReparaciones.BLL
{
    public class ReparacionBLL
    {
        public void AgregarReparacion(Reparacion reparacion)
        {
            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                string query = @"INSERT INTO Reparaciones (EquipoID, FechaSolicitud, Estado) 
                               VALUES (@EquipoID, @Fecha, @Estado)";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@EquipoID", reparacion.EquipoID);
                cmd.Parameters.AddWithValue("@Fecha", reparacion.FechaSolicitud);
                cmd.Parameters.AddWithValue("@Estado", reparacion.Estado);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Reparacion> ListarReparaciones()
        {
            List<Reparacion> lista = new List<Reparacion>();

            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                string query = @"SELECT r.*, e.Modelo as ModeloEquipo 
                               FROM Reparaciones r 
                               INNER JOIN Equipos e ON r.EquipoID = e.EquipoID";

                SqlCommand cmd = new SqlCommand(query, conexion);

                conexion.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Reparacion()
                    {
                        ReparacionID = Convert.ToInt32(reader["ReparacionID"]),
                        EquipoID = Convert.ToInt32(reader["EquipoID"]),
                        FechaSolicitud = Convert.ToDateTime(reader["FechaSolicitud"]),
                        Estado = reader["Estado"].ToString(),
                        ModeloEquipo = reader["ModeloEquipo"].ToString()
                    });
                }
            }
            return lista;
        }

        public List<string> ObtenerEstados()
        {
            return new List<string> { "Pendiente", "En Proceso", "Completada", "Cancelada" };
        }
    }
}