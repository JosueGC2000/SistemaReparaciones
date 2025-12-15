using SistemaReparaciones.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SistemaReparaciones.BLL
{
    public class UsuarioBLL
    {
        public void AgregarUsuario(Usuario usuario)
        {
            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarUsuario", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                cmd.Parameters.AddWithValue("@Correo", usuario.CorreoElectronico);
                cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Usuario> ListarUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();

            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_ListarUsuarios", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                conexion.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Usuario()
                    {
                        UsuarioID = Convert.ToInt32(reader["UsuarioID"]),
                        Nombre = reader["Nombre"].ToString(),
                        CorreoElectronico = reader["CorreoElectronico"].ToString(),
                        Telefono = reader["Telefono"].ToString()
                    });
                }
            }
            return lista;
        }

        public void ActualizarUsuario(Usuario usuario)
        {
            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                
                string query = "UPDATE Usuarios SET Nombre = @Nombre, CorreoElectronico = @Correo, Telefono = @Telefono WHERE UsuarioID = @ID";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                cmd.Parameters.AddWithValue("@Correo", usuario.CorreoElectronico);
                cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                cmd.Parameters.AddWithValue("@ID", usuario.UsuarioID);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarUsuario(int id)
        {
            using (SqlConnection conexion = DAL.ConexionBD.Conectar())
            {
                string query = "DELETE FROM Usuarios WHERE UsuarioID = @ID";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@ID", id);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}