using SistemaReparaciones.BLL;
using SistemaReparaciones.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaReparaciones
{
    public partial class GestionUsuarios : System.Web.UI.Page
    {
        private UsuarioBLL usuarioBLL = new UsuarioBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Verificar sesión
                if (Session["Usuario"] == null)
                {
                    Response.Redirect("Login.aspx");
                }

                CargarUsuarios();
            }
        }

        private void CargarUsuarios()
        {
            var usuarios = usuarioBLL.ListarUsuarios();
            gvUsuarios.DataSource = usuarios;
            gvUsuarios.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var usuario = new Usuario
                {
                    Nombre = txtNombre.Text,
                    CorreoElectronico = txtCorreo.Text,
                    Telefono = txtTelefono.Text
                };

                
                if (!string.IsNullOrEmpty(hdnUsuarioID.Value))
                {
                    usuario.UsuarioID = Convert.ToInt32(hdnUsuarioID.Value);
                    usuarioBLL.ActualizarUsuario(usuario);
                    lblMensaje.Text = "Usuario actualizado correctamente";
                }
                else
                {
                    usuarioBLL.AgregarUsuario(usuario);
                    lblMensaje.Text = "Usuario agregado correctamente";
                }

                LimpiarFormulario();
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void gvUsuarios_RowEditing(object sender, GridViewEditEventArgs e)
        {
            
            int usuarioID = Convert.ToInt32(gvUsuarios.DataKeys[e.NewEditIndex].Value);
            var usuario = usuarioBLL.ListarUsuarios().Find(u => u.UsuarioID == usuarioID);

            if (usuario != null)
            {
                hdnUsuarioID.Value = usuario.UsuarioID.ToString();
                txtNombre.Text = usuario.Nombre;
                txtCorreo.Text = usuario.CorreoElectronico;
                txtTelefono.Text = usuario.Telefono;
                lblMensaje.Text = "Editando usuario: " + usuario.Nombre;
            }
        }

        protected void gvUsuarios_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int usuarioID = Convert.ToInt32(gvUsuarios.DataKeys[e.RowIndex].Value);
                usuarioBLL.EliminarUsuario(usuarioID);
                lblMensaje.Text = "Usuario eliminado correctamente";
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = "";
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

        protected void gvUsuarios_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            
        }

        private void LimpiarFormulario()
        {
            hdnUsuarioID.Value = "";
            txtNombre.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
        }
    }
}