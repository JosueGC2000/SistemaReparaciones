using SistemaReparaciones.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SistemaReparaciones.BLL
{
    public class EquipoBLL
    {
        public void AgregarEquipo(Equipo equipo)
        {
            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                // Procedimiento almacenado para insertar equipo
                string query = @"INSERT INTO Equipos (TipoEquipo, Modelo, UsuarioID) 
                               VALUES (@Tipo, @Modelo, @UsuarioID)";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@Tipo", equipo.TipoEquipo);
                cmd.Parameters.AddWithValue("@Modelo", equipo.Modelo);
                cmd.Parameters.AddWithValue("@UsuarioID", equipo.UsuarioID);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Equipo> ListarEquipos()
        {
            List<Equipo> lista = new List<Equipo>();

            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                string query = @"SELECT e.*, u.Nombre as NombreUsuario 
                               FROM Equipos e 
                               INNER JOIN Usuarios u ON e.UsuarioID = u.UsuarioID";

                SqlCommand cmd = new SqlCommand(query, conexion);

                conexion.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Equipo()
                    {
                        EquipoID = Convert.ToInt32(reader["EquipoID"]),
                        TipoEquipo = reader["TipoEquipo"].ToString(),
                        Modelo = reader["Modelo"].ToString(),
                        UsuarioID = Convert.ToInt32(reader["UsuarioID"]),
                        NombreUsuario = reader["NombreUsuario"].ToString()
                    });
                }
            }
            return lista;
        }

        public Equipo ObtenerEquipoPorID(int id)
        {
            Equipo equipo = null;

            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                string query = @"SELECT e.*, u.Nombre as NombreUsuario 
                               FROM Equipos e 
                               INNER JOIN Usuarios u ON e.UsuarioID = u.UsuarioID 
                               WHERE e.EquipoID = @ID";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@ID", id);

                conexion.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    equipo = new Equipo()
                    {
                        EquipoID = Convert.ToInt32(reader["EquipoID"]),
                        TipoEquipo = reader["TipoEquipo"].ToString(),
                        Modelo = reader["Modelo"].ToString(),
                        UsuarioID = Convert.ToInt32(reader["UsuarioID"]),
                        NombreUsuario = reader["NombreUsuario"].ToString()
                    };
                }
            }
            return equipo;
        }

        public void ActualizarEquipo(Equipo equipo)
        {
            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                string query = @"UPDATE Equipos 
                               SET TipoEquipo = @Tipo, 
                                   Modelo = @Modelo, 
                                   UsuarioID = @UsuarioID 
                               WHERE EquipoID = @ID";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@Tipo", equipo.TipoEquipo);
                cmd.Parameters.AddWithValue("@Modelo", equipo.Modelo);
                cmd.Parameters.AddWithValue("@UsuarioID", equipo.UsuarioID);
                cmd.Parameters.AddWithValue("@ID", equipo.EquipoID);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarEquipo(int id)
        {
            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                string query = "DELETE FROM Equipos WHERE EquipoID = @ID";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@ID", id);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

        
        public List<Usuario> ListarUsuariosParaEquipos()
        {
            List<Usuario> lista = new List<Usuario>();

            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand("SELECT UsuarioID, Nombre FROM Usuarios", conexion);

                conexion.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Usuario()
                    {
                        UsuarioID = Convert.ToInt32(reader["UsuarioID"]),
                        Nombre = reader["Nombre"].ToString()
                    });
                }
            }
            return lista;
        }
    }
}