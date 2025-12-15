using SistemaReparaciones.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SistemaReparaciones.BLL
{
    public class TecnicoBLL
    {
        public void AgregarTecnico(Tecnico tecnico)
        {
            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarTecnico", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", tecnico.Nombre);
                cmd.Parameters.AddWithValue("@Especialidad", tecnico.Especialidad);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Tecnico> ListarTecnicos()
        {
            List<Tecnico> lista = new List<Tecnico>();

            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_ListarTecnicos", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                conexion.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Tecnico()
                    {
                        TecnicoID = Convert.ToInt32(reader["TecnicoID"]),
                        Nombre = reader["Nombre"].ToString(),
                        Especialidad = reader["Especialidad"].ToString()
                    });
                }
            }
            return lista;
        }

        public Tecnico ObtenerTecnicoPorID(int id)
        {
            Tecnico tecnico = null;

            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Tecnicos WHERE TecnicoID = @ID", conexion);
                cmd.Parameters.AddWithValue("@ID", id);

                conexion.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    tecnico = new Tecnico()
                    {
                        TecnicoID = Convert.ToInt32(reader["TecnicoID"]),
                        Nombre = reader["Nombre"].ToString(),
                        Especialidad = reader["Especialidad"].ToString()
                    };
                }
            }
            return tecnico;
        }

        public void ActualizarTecnico(Tecnico tecnico)
        {
            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                
                SqlCommand cmd = new SqlCommand("sp_ActualizarTecnico", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TecnicoID", tecnico.TecnicoID);
                cmd.Parameters.AddWithValue("@Nombre", tecnico.Nombre);
                cmd.Parameters.AddWithValue("@Especialidad", tecnico.Especialidad);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarTecnico(int id)
        {
            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                
                SqlCommand cmd = new SqlCommand("sp_EliminarTecnico", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TecnicoID", id);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
